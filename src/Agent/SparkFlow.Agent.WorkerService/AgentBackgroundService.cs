// -----------------------------------------------------------------------------
// File: AgentBackgroundService.cs
// Path: ./src/Agent/SparkFlow.Agent.WorkerService/AgentBackgroundService.cs
// Summary:
//   Implements the AgentBackgroundService component.
//
// Responsibilities:
//   - Provide the implementation for AgentBackgroundService
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SparkFlow.Agent.Infrastructure;
using SparkFlow.Agent.ServerClient;
using SparkFlow.Server.Contracts.Agents.Requests;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Server.Contracts.Jobs.Requests;
using SparkFlow.Server.Contracts.Jobs.Responses;
using SparkFlow.Shared.Configuration.Options;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Agent.WorkerService;

public sealed class AgentBackgroundService : BackgroundService
{
	private readonly ServerApiClient _serverApiClient;

	private readonly AgentIdentityCoordinator _identityCoordinator;

	private readonly AgentJobProcessor _jobProcessor;

	private readonly AgentExecutionOptions _executionOptions;

	private readonly ILogger<AgentBackgroundService> _logger;

	public AgentBackgroundService(ServerApiClient serverApiClient, AgentIdentityCoordinator identityCoordinator, AgentJobProcessor jobProcessor, IOptions<AgentExecutionOptions> executionOptions, ILogger<AgentBackgroundService> logger)
	{
		_serverApiClient = serverApiClient;
		_identityCoordinator = identityCoordinator;
		_jobProcessor = jobProcessor;
		_executionOptions = executionOptions.Value;
		_logger = logger;
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		TimeSpan heartbeatDelay = TimeSpan.FromSeconds(_executionOptions.HeartbeatIntervalSeconds);
		TimeSpan transientDelay = TimeSpan.FromSeconds(_executionOptions.MaxTransientBackoffSeconds);
		TimeSpan fatalDelay = TimeSpan.FromSeconds(_executionOptions.FatalFailureDelaySeconds);
		TimeSpan recoveryDelay = TimeSpan.FromSeconds(_executionOptions.RecoveryDelaySeconds);
		AgentIdentityState identityState = await _identityCoordinator.LoadOrCreateIdentityAsync(stoppingToken);
		_logger.LogInformation("Agent runtime starting. InstallationId: {InstallationId}, HostName: {HostName}, IdentityPath: {IdentityPath}", identityState.InstallationId, identityState.HostName, _identityCoordinator.IdentityPath);
		while (!stoppingToken.IsCancellationRequested)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(identityState.WorkerAuthToken))
				{
					AgentIdentityState? registeredIdentity = await _identityCoordinator.RegisterAsync(identityState, stoppingToken);
					if (registeredIdentity == null)
					{
						_logger.LogInformation("Registration did not complete successfully. Retrying in {DelaySeconds} seconds.", transientDelay.TotalSeconds);
						await Task.Delay(transientDelay, stoppingToken);
						continue;
					}

					identityState = registeredIdentity;
				}

				if (!AgentIdentityCoordinator.TryGetWorkerAuthToken(identityState, out string? workerAuthToken))
				{
					_logger.LogWarning("Agent identity is missing a runtime token after registration. Resetting local registration state.");
					identityState = await _identityCoordinator.ResetRuntimeRegistrationAsync(identityState, stoppingToken);
					await Task.Delay(transientDelay, stoppingToken);
					continue;
				}

				ServiceResult<HeartbeatResponse> result = await _serverApiClient.SendHeartbeatAsync(new HeartbeatRequest
				{
					WorkerAuthToken = workerAuthToken
				}, stoppingToken);
				if (!result.IsSuccess || result.Value == null)
				{
					_logger.LogWarning("Heartbeat failed. ErrorCode: {ErrorCode}, ErrorMessage: {ErrorMessage}", result.Error?.Code, result.Error?.Message);
					if (IsCredentialFailure(result.Error))
					{
						identityState = await _identityCoordinator.ResetRuntimeRegistrationAsync(identityState, stoppingToken);
					}
					await Task.Delay(heartbeatDelay, stoppingToken);
					continue;
				}
				HeartbeatResponse heartbeat = result.Value;
				if (!heartbeat.Accepted)
				{
					switch (heartbeat.ReasonCode)
					{
					case "worker_not_found":
						_logger.LogInformation("Runtime token is no longer valid. Re-registering.");
						identityState = await _identityCoordinator.ResetRuntimeRegistrationAsync(identityState, stoppingToken);
						break;
					case "agent_disabled":
					case "agent_revoked":
						_logger.LogError("Agent disabled or revoked. Stopping.");
						return;
					case "protocol_mismatch":
						_logger.LogWarning("Protocol mismatch. Waiting before retry.");
						await Task.Delay(transientDelay, stoppingToken);
						break;
					case "agent_pending_approval":
						_logger.LogInformation("Agent pending approval. Retrying later.");
						await Task.Delay(transientDelay, stoppingToken);
						break;
					default:
						_logger.LogWarning("Heartbeat rejected. ReasonCode: {ReasonCode}", heartbeat.ReasonCode);
						await Task.Delay(heartbeatDelay, stoppingToken);
						break;
					}
					continue;
				}
				_logger.LogInformation("Heartbeat accepted. RuntimeState: {RuntimeState}, ServerTimeUtc: {ServerTimeUtc}", heartbeat.RuntimeState, heartbeat.ServerTimeUtc);
				ServiceResult<GetNextJobResponse> nextJobResult = await _serverApiClient.GetNextJobAsync(new GetNextJobRequest
				{
					AgentId = (identityState.AgentId ?? Guid.Empty),
					RequestedAtUtc = DateTime.UtcNow,
					AgentVersion = identityState.ProtocolVersion,
					HostName = identityState.HostName
				}, workerAuthToken, stoppingToken);
				if (!nextJobResult.IsSuccess || nextJobResult.Value == null)
				{
					_logger.LogWarning("Job polling failed. ErrorCode: {ErrorCode}, ErrorMessage: {ErrorMessage}", nextJobResult.Error?.Code, nextJobResult.Error?.Message);
					if (IsCredentialFailure(nextJobResult.Error))
					{
						identityState = await _identityCoordinator.ResetRuntimeRegistrationAsync(identityState, stoppingToken);
					}
					await Task.Delay(heartbeatDelay, stoppingToken);
				}
				else if (nextJobResult.Value.HasJob)
				{
					await _jobProcessor.ExecuteAndReportJobAsync(identityState, workerAuthToken, nextJobResult.Value, stoppingToken);
					await Task.Delay(recoveryDelay, stoppingToken);
				}
				else
				{
					TimeSpan idleDelay = GetIdleDelay(nextJobResult.Value.RetryAfterSeconds, heartbeatDelay);
					await Task.Delay(idleDelay, stoppingToken);
				}
			}
			catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
			{
				break;
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "Agent background loop failed unexpectedly. Retrying after a short delay.");
				identityState = await _identityCoordinator.ResetRuntimeRegistrationAsync(identityState, stoppingToken);
				await Task.Delay(fatalDelay, stoppingToken);
			}
		}
	}

	private static bool IsCredentialFailure(ServiceError? error)
	{
		return string.Equals(error?.Code, "http_401", StringComparison.OrdinalIgnoreCase) || string.Equals(error?.Code, "http_403", StringComparison.OrdinalIgnoreCase) || string.Equals(error?.Code, "unauthorized", StringComparison.OrdinalIgnoreCase);
	}

	private static TimeSpan GetIdleDelay(int? retryAfterSeconds, TimeSpan heartbeatDelay)
	{
		if (!retryAfterSeconds.HasValue || retryAfterSeconds <= 0)
		{
			return heartbeatDelay;
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(retryAfterSeconds.Value);
		return (timeSpan <= heartbeatDelay) ? timeSpan : heartbeatDelay;
	}

}
