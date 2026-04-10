// -----------------------------------------------------------------------------
// File: GetAgentsUseCase.cs
// Path: ./src/Server/SparkFlow.Server.Application/GetAgentsUseCase.cs
// Summary:
//   Implements the GetAgentsUseCase component.
//
// Responsibilities:
//   - Provide the implementation for GetAgentsUseCase
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using SparkFlow.Server.Application.Agents.Options;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Server.Domain.Agents;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.Application;

public sealed class GetAgentsUseCase
{
	private readonly IAgentRepository _agentRepository;

	private readonly IServerClock _serverClock;

	private readonly AgentMonitoringOptions _options;

	public GetAgentsUseCase(IAgentRepository agentRepository, IServerClock serverClock, IOptions<AgentMonitoringOptions> options)
	{
		_agentRepository = agentRepository;
		_serverClock = serverClock;
		_options = options.Value;
	}

	public async Task<ServiceResult<IReadOnlyList<AgentDto>>> ExecuteAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		IReadOnlyList<AgentEntity> agents = await _agentRepository.GetAllAsync(cancellationToken);
		DateTimeOffset utcNow = _serverClock.UtcNow;
		TimeSpan timeout = TimeSpan.FromSeconds(_options.HeartbeatTimeoutSeconds);
		List<AgentDto> result = agents.Select(delegate(AgentEntity agent)
		{
			bool flag = agent.IsAvailableAt(utcNow, timeout);
			return new AgentDto
			{
				AgentId = agent.AgentId,
				InstallationId = agent.InstallationId,
				DisplayName = agent.DisplayName,
				HostName = agent.HostName,
				ProtocolVersion = agent.ProtocolVersion,
				LastSeen = agent.LastSeen.UtcDateTime,
				CreatedAtUtc = agent.CreatedAt,
				IsOnline = flag,
				HasRuntimeCredential = agent.HasRuntimeCredential(),
				AdminState = agent.AdminState.ToString(),
				TrustState = agent.TrustState.ToString(),
				RuntimeState = (flag ? "Online" : agent.RuntimeState.ToString())
			};
		}).ToList();
		return ServiceResult.Success((IReadOnlyList<AgentDto>)result);
	}
}
