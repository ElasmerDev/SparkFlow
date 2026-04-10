// -----------------------------------------------------------------------------
// File: RegisterAgentHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Commands/RegisterAgent/RegisterAgentHandler.cs
// Summary:
//   Implements the RegisterAgentHandler component.
//
// Responsibilities:
//   - Provide the implementation for RegisterAgentHandler
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using SparkFlow.Server.Application.Agents.Security;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Server.Domain.Jobs;
using SparkFlow.Shared.Core.Results;
using SparkFlow.Shared.Core.Time;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.Application.Agents.Commands.RegisterAgent;

public sealed class RegisterAgentHandler : IRequestHandler<RegisterAgentCommand, ServiceResult<RegisterAgentResponse>>
{
	private readonly IAgentRepository _repository;

	private readonly IJobRepository _jobRepository;

	private readonly IClock _clock;

	private readonly ILogger<RegisterAgentHandler> _logger;

	public RegisterAgentHandler(IAgentRepository repository, IJobRepository jobRepository, IClock clock, ILogger<RegisterAgentHandler> logger)
	{
		_repository = repository;
		_jobRepository = jobRepository;
		_clock = clock;
		_logger = logger;
	}

	public async Task<ServiceResult<RegisterAgentResponse>> Handle(RegisterAgentCommand request, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(request, "request");
		if (string.IsNullOrWhiteSpace(request.InstallationId))
		{
			return ServiceResult<RegisterAgentResponse>.Failure(new ServiceError("installation_id_required", "InstallationId is required."));
		}
		if (string.IsNullOrWhiteSpace(request.MachineFingerprint))
		{
			return ServiceResult<RegisterAgentResponse>.Failure(new ServiceError("machine_fingerprint_required", "MachineFingerprint is required."));
		}
		_logger.LogInformation("Agent registration request received. InstallationId: {InstallationId}, MachineFingerprintSuffix: {MachineFingerprintSuffix}, HostName: {HostName}", request.InstallationId, MaskSuffix(request.MachineFingerprint), request.HostName);
		(string RawToken, string TokenHash) issuedToken = AgentAuthTokenProtector.Create();
		AgentEntity? existingWorker = await _repository.GetByInstallationAndFingerprintAsync(request.InstallationId, request.MachineFingerprint, cancellationToken);
		if (await _repository.GetByInstallationIdAsync(request.InstallationId, cancellationToken) != null && existingWorker == null)
		{
			_logger.LogWarning("InstallationId conflict detected. InstallationId: {InstallationId}, IncomingFingerprintSuffix: {FingerprintSuffix}", request.InstallationId, MaskSuffix(request.MachineFingerprint));
			return ServiceResult<RegisterAgentResponse>.Failure(new ServiceError("installation_conflict", "InstallationId conflict detected."));
		}
		if (existingWorker != null)
		{
			existingWorker.RefreshRegistration(request.MachineFingerprint, request.ProtocolVersion, request.DisplayName, request.HostName, _clock.UtcNowOffset);
			existingWorker.SetAgentAuthTokenHash(issuedToken.TokenHash);
			await _repository.SaveChangesAsync(cancellationToken);
			_logger.LogInformation("Existing Agent registration reused and runtime credential rotated. AgentId: {AgentId}, InstallationId: {InstallationId}", existingWorker.AgentId, existingWorker.InstallationId);
			return ServiceResult.Success(CreateResponse(existingWorker, issuedToken.RawToken, _clock.UtcNowOffset));
		}
		AgentEntity agent = new AgentEntity(request.InstallationId, request.MachineFingerprint, request.ProtocolVersion, request.DisplayName, request.HostName, _clock.UtcNowOffset, _clock.UtcNowOffset);
		agent.SetAgentAuthTokenHash(issuedToken.TokenHash);
		await _repository.AddAsync(agent, cancellationToken);
		await _jobRepository.AddAsync(CreateBootstrapJob(agent), cancellationToken);
		await _repository.SaveChangesAsync(cancellationToken);
		_logger.LogInformation("Agent registered successfully. AgentId: {AgentId}, InstallationId: {InstallationId}, AdminState: {AdminState}, TrustState: {TrustState}", agent.AgentId, agent.InstallationId, agent.AdminState, agent.TrustState);
		return ServiceResult.Success(CreateResponse(agent, issuedToken.RawToken, _clock.UtcNowOffset));
	}

	private static RegisterAgentResponse CreateResponse(AgentEntity agent, string rawWorkerAuthToken, DateTimeOffset registeredAtUtc)
	{
		return new RegisterAgentResponse
		{
			AgentId = agent.AgentId,
			WorkerAuthToken = rawWorkerAuthToken,
			RegisteredAtUtc = registeredAtUtc,
			AdminState = agent.AdminState.ToString(),
			TrustState = agent.TrustState.ToString()
		};
	}

	private static string MaskSuffix(string? value, int visibleCharacters = 6)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "***";
		}
		if (value.Length <= visibleCharacters)
		{
			return value;
		}
		int length = value.Length;
		int num = length - visibleCharacters;
		return value.Substring(num, length - num);
	}

	private AutomationJob CreateBootstrapJob(AgentEntity agent)
	{
		string payloadJson = JsonSerializer.Serialize(new Dictionary<string, string>
		{
			["message"] = "SparkFlow bootstrap self-test for " + agent.DisplayName,
			["installationId"] = agent.InstallationId,
			["hostName"] = agent.HostName
		});
		return new AutomationJob("SparkFlow", "self-test", payloadJson, _clock.UtcNowOffset, agent.AgentId);
	}
}
