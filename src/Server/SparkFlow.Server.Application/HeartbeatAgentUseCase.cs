// -----------------------------------------------------------------------------
// File: HeartbeatAgentUseCase.cs
// Path: ./src/Server/SparkFlow.Server.Application/HeartbeatAgentUseCase.cs
// Summary:
//   Implements the HeartbeatAgentUseCase component.
//
// Responsibilities:
//   - Provide the implementation for HeartbeatAgentUseCase
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Threading;
using System.Threading.Tasks;
using SparkFlow.Server.Application.Agents.Security;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Contracts.Agents.Requests;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Server.Domain.Agents;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.Application;

public sealed class HeartbeatAgentUseCase
{
	private readonly IAgentRepository _agentRepository;

	private readonly IServerClock _serverClock;

	public HeartbeatAgentUseCase(IAgentRepository agentRepository, IServerClock serverClock)
	{
		_agentRepository = agentRepository;
		_serverClock = serverClock;
	}

	public async Task<ServiceResult<HeartbeatResponse>> ExecuteAsync(HeartbeatRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ArgumentNullException.ThrowIfNull(request, "request");
		if (string.IsNullOrWhiteSpace(request.WorkerAuthToken))
		{
			return ServiceResult<HeartbeatResponse>.Failure(new ServiceError("worker_auth_token_required", "WorkerAuthToken is required."));
		}
		string tokenHash = AgentAuthTokenProtector.ComputeHash(request.WorkerAuthToken);
		AgentEntity? agent = await _agentRepository.GetByAuthTokenHashAsync(tokenHash, cancellationToken);
		if (agent == null)
		{
			return ServiceResult.Success(new HeartbeatResponse
			{
				Accepted = false,
				ReasonCode = "worker_not_found",
				RuntimeState = "Unknown",
				ServerTimeUtc = _serverClock.UtcNow
			});
		}
		if (!agent.CanAcceptHeartbeat(out string? reasonCode))
		{
			return ServiceResult.Success(new HeartbeatResponse
			{
				Accepted = false,
				ReasonCode = reasonCode,
				RuntimeState = agent.RuntimeState.ToString(),
				ServerTimeUtc = _serverClock.UtcNow
			});
		}
		agent.MarkAlive(_serverClock.UtcNow);
		await _agentRepository.SaveChangesAsync(cancellationToken);
		return ServiceResult.Success(new HeartbeatResponse
		{
			Accepted = true,
			ReasonCode = null,
			RuntimeState = agent.RuntimeState.ToString(),
			ServerTimeUtc = _serverClock.UtcNow
		});
	}
}
