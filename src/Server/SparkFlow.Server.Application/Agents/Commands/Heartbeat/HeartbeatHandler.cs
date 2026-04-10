// -----------------------------------------------------------------------------
// File: HeartbeatHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Commands/Heartbeat/HeartbeatHandler.cs
// Summary:
//   Implements the HeartbeatHandler component.
//
// Responsibilities:
//   - Provide the implementation for HeartbeatHandler
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using SparkFlow.Server.Application.Agents.Security;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Server.Domain.Agents;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;
using SparkFlow.Shared.Core.Time;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.Application.Agents.Commands.Heartbeat;

public sealed class HeartbeatHandler : IRequestHandler<HeartbeatCommand, ServiceResult<HeartbeatResponse>>
{
	private readonly IAgentRepository _repository;

	private readonly IClock _clock;

	private readonly ILogger<HeartbeatHandler> _logger;

	public HeartbeatHandler(IAgentRepository repository, IClock clock, ILogger<HeartbeatHandler> logger)
	{
		_repository = repository;
		_clock = clock;
		_logger = logger;
	}

	public async Task<ServiceResult<HeartbeatResponse>> Handle(HeartbeatCommand request, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(request, "request");
		if (string.IsNullOrWhiteSpace(request.WorkerAuthToken))
		{
			_logger.LogWarning("Heartbeat rejected. WorkerAuthToken is missing.");
			return ServiceResult.Success(new HeartbeatResponse
			{
				Accepted = false,
				ReasonCode = "worker_auth_token_required",
				RuntimeState = "Unknown",
				ServerTimeUtc = _clock.UtcNowOffset
			});
		}
		_logger.LogInformation("Heartbeat request received. WorkerAuthTokenSuffix: {WorkerAuthTokenSuffix}", MaskSuffix(request.WorkerAuthToken));
		string tokenHash = AgentAuthTokenProtector.ComputeHash(request.WorkerAuthToken);
		AgentEntity? agent = await _repository.GetByAuthTokenHashAsync(tokenHash, cancellationToken);
		if (agent == null)
		{
			_logger.LogWarning("Heartbeat rejected. Agent not found for runtime token. TokenSuffix: {WorkerAuthTokenSuffix}. Possible cause: token rotation, stale registration, or invalid credential.", MaskSuffix(request.WorkerAuthToken));
			return ServiceResult.Success(new HeartbeatResponse
			{
				Accepted = false,
				ReasonCode = "worker_not_found",
				RuntimeState = "Unknown",
				ServerTimeUtc = _clock.UtcNowOffset
			});
		}
		if (!agent.CanAcceptHeartbeat(out string? reasonCode))
		{
			_logger.LogWarning("Heartbeat rejected due to Agent lifecycle state. AgentId: {AgentId}, AdminState: {AdminState}, TrustState: {TrustState}, ReasonCode: {ReasonCode}", agent.AgentId, agent.AdminState, agent.TrustState, reasonCode);
			return ServiceResult.Success(new HeartbeatResponse
			{
				Accepted = false,
				ReasonCode = reasonCode,
				RuntimeState = agent.RuntimeState.ToString(),
				ServerTimeUtc = _clock.UtcNowOffset
			});
		}
		agent.MarkAlive(_clock.UtcNowOffset);
		await _repository.SaveChangesAsync(cancellationToken);
		_logger.LogInformation("Heartbeat accepted. AgentId: {AgentId}", agent.AgentId);
		return ServiceResult.Success(new HeartbeatResponse
		{
			Accepted = true,
			ReasonCode = null,
			RuntimeState = agent.RuntimeState.ToString(),
			ServerTimeUtc = _clock.UtcNowOffset
		});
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
}
