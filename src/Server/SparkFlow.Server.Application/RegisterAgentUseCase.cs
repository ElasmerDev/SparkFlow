// -----------------------------------------------------------------------------
// File: RegisterAgentUseCase.cs
// Path: ./src/Server/SparkFlow.Server.Application/RegisterAgentUseCase.cs
// Summary:
//   Implements the RegisterAgentUseCase component.
//
// Responsibilities:
//   - Provide the implementation for RegisterAgentUseCase
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Threading;
using System.Threading.Tasks;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Contracts.Agents.Requests;
using SparkFlow.Server.Domain.Agents;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.Application;

public sealed class RegisterAgentUseCase
{
	private readonly IAgentRepository _agentRepository;

	private readonly IServerClock _serverClock;

	public RegisterAgentUseCase(IAgentRepository agentRepository, IServerClock serverClock)
	{
		_agentRepository = agentRepository;
		_serverClock = serverClock;
	}

	public async Task<ServiceResult<string>> ExecuteAsync(RegisterAgentRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ArgumentNullException.ThrowIfNull(request, "request");
		if (string.IsNullOrWhiteSpace(request.InstallationId))
		{
			return ServiceResult<string>.Failure(new ServiceError("installation_id_required", "InstallationId is required."));
		}
		if (string.IsNullOrWhiteSpace(request.MachineFingerprint))
		{
			return ServiceResult<string>.Failure(new ServiceError("machine_fingerprint_required", "MachineFingerprint is required."));
		}
		if (string.IsNullOrWhiteSpace(request.ProtocolVersion))
		{
			return ServiceResult<string>.Failure(new ServiceError("protocol_version_required", "ProtocolVersion is required."));
		}
		DateTimeOffset utcNow = _serverClock.UtcNow;
		AgentEntity? existingAgent = await _agentRepository.GetByInstallationAndFingerprintAsync(request.InstallationId, request.MachineFingerprint, cancellationToken);
		if (existingAgent != null)
		{
			existingAgent.RefreshRegistration(request.MachineFingerprint, request.ProtocolVersion, request.DisplayName, request.HostName, utcNow);
			await _agentRepository.SaveChangesAsync(cancellationToken);
			return ServiceResult.Success("Agent '" + request.InstallationId + "' refreshed.");
		}
		AgentEntity agent = new AgentEntity(request.InstallationId, request.MachineFingerprint, request.ProtocolVersion, request.DisplayName, request.HostName, utcNow, utcNow);
		await _agentRepository.AddAsync(agent, cancellationToken);
		await _agentRepository.SaveChangesAsync(cancellationToken);
		return ServiceResult.Success("Agent '" + request.InstallationId + "' registered.");
	}
}
