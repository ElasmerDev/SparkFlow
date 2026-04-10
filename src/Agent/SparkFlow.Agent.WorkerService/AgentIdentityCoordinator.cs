// -----------------------------------------------------------------------------
// File: AgentIdentityCoordinator.cs
// Path: ./src/Agent/SparkFlow.Agent.WorkerService/AgentIdentityCoordinator.cs
// Summary:
//   Coordinates loading, registering, and resetting the local agent identity.
// -----------------------------------------------------------------------------
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SparkFlow.Agent.Infrastructure;
using SparkFlow.Agent.ServerClient;
using SparkFlow.Server.Contracts.Agents.Requests;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Agent.WorkerService;

public sealed class AgentIdentityCoordinator
{
	private const string ProtocolVersion = "1.0.0";

	private readonly ServerApiClient _serverApiClient;

	private readonly LocalIdentityStore _identityStore;

	private readonly ILogger<AgentIdentityCoordinator> _logger;

	public AgentIdentityCoordinator(ServerApiClient serverApiClient, LocalIdentityStore identityStore, ILogger<AgentIdentityCoordinator> logger)
	{
		_serverApiClient = serverApiClient;
		_identityStore = identityStore;
		_logger = logger;
	}

	public string IdentityPath => _identityStore.Path;

	public async Task<AgentIdentityState> LoadOrCreateIdentityAsync(CancellationToken cancellationToken)
	{
		AgentIdentityState? state = await _identityStore.LoadAsync(cancellationToken);
		if (IsValidIdentityState(state))
		{
			return state;
		}

		AgentIdentityState createdState = CreateDefaultIdentityState();
		await _identityStore.SaveAsync(createdState, cancellationToken);
		_logger.LogInformation("Created a new local agent identity. InstallationId: {InstallationId}", createdState.InstallationId);
		return createdState;
	}

	public async Task<AgentIdentityState?> RegisterAsync(AgentIdentityState identityState, CancellationToken cancellationToken)
	{
		ServiceResult<RegisterAgentResponse> result = await _serverApiClient.RegisterAsync(new RegisterAgentRequest
		{
			InstallationId = identityState.InstallationId,
			MachineFingerprint = identityState.MachineFingerprint,
			ProtocolVersion = identityState.ProtocolVersion,
			DisplayName = identityState.DisplayName,
			HostName = identityState.HostName
		}, cancellationToken);

		if (!result.IsSuccess || result.Value == null)
		{
			_logger.LogError("Agent registration failed. ErrorCode: {ErrorCode}, ErrorMessage: {ErrorMessage}", result.Error?.Code, result.Error?.Message);
			return null;
		}

		if (string.IsNullOrWhiteSpace(result.Value.WorkerAuthToken))
		{
			_logger.LogError("Server returned empty runtime token.");
			return null;
		}

		AgentIdentityState updatedIdentity = identityState.WithRegistration(result.Value.AgentId, result.Value.WorkerAuthToken);
		await _identityStore.SaveAsync(updatedIdentity, cancellationToken);
		_logger.LogInformation("Agent registered. AgentId: {AgentId}, AdminState: {AdminState}, TrustState: {TrustState}", result.Value.AgentId, result.Value.AdminState, result.Value.TrustState);
		return updatedIdentity;
	}

	public async Task<AgentIdentityState> ResetRuntimeRegistrationAsync(AgentIdentityState identityState, CancellationToken cancellationToken)
	{
		AgentIdentityState resetState = identityState.WithoutRegistration();
		await _identityStore.SaveAsync(resetState, cancellationToken);
		return resetState;
	}

	public static bool TryGetWorkerAuthToken(AgentIdentityState identityState, [NotNullWhen(true)] out string? workerAuthToken)
	{
		ArgumentNullException.ThrowIfNull(identityState);
		workerAuthToken = identityState.WorkerAuthToken;
		return !string.IsNullOrWhiteSpace(workerAuthToken);
	}

	private static bool IsValidIdentityState([NotNullWhen(true)] AgentIdentityState? state)
	{
		return state != null && !string.IsNullOrWhiteSpace(state.InstallationId) && !string.IsNullOrWhiteSpace(state.MachineFingerprint) && !string.IsNullOrWhiteSpace(state.ProtocolVersion) && !string.IsNullOrWhiteSpace(state.DisplayName) && !string.IsNullOrWhiteSpace(state.HostName);
	}

	private static AgentIdentityState CreateDefaultIdentityState()
	{
		string machineName = Environment.MachineName;
		string suffix = Guid.NewGuid().ToString("N").Substring(0, 8);
		string installationId = ("agent-" + machineName + "-" + suffix).ToLowerInvariant();
		return new AgentIdentityState
		{
			InstallationId = installationId,
			MachineFingerprint = machineName,
			ProtocolVersion = ProtocolVersion,
			DisplayName = installationId,
			HostName = machineName
		};
	}
}
