// -----------------------------------------------------------------------------
// File: GetAgentsHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Queries/GetAgents/GetAgentsHandler.cs
// Summary:
//   Implements the GetAgentsHandler component.
//
// Responsibilities:
//   - Provide the implementation for GetAgentsHandler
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
using MediatR;
using Microsoft.Extensions.Options;
using SparkFlow.Server.Application.Agents.Options;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.Application.Agents.Queries.GetAgents;

public sealed class GetAgentsHandler : IRequestHandler<GetAgentsQuery, ServiceResult<List<AgentDto>>>
{
	private readonly IAgentRepository _repository;

	private readonly IServerClock _clock;

	private readonly AgentMonitoringOptions _monitoringOptions;

	public GetAgentsHandler(IAgentRepository repository, IServerClock clock, IOptions<AgentMonitoringOptions> monitoringOptions)
	{
		ArgumentNullException.ThrowIfNull(repository, "repository");
		ArgumentNullException.ThrowIfNull(clock, "clock");
		ArgumentNullException.ThrowIfNull(monitoringOptions, "monitoringOptions");
		_repository = repository;
		_clock = clock;
		_monitoringOptions = monitoringOptions.Value;
	}

	public async Task<ServiceResult<List<AgentDto>>> Handle(GetAgentsQuery request, CancellationToken cancellationToken)
	{
		IReadOnlyList<AgentEntity> agents = await _repository.GetAllAsync(cancellationToken);
		DateTimeOffset utcNow = _clock.UtcNow;
		TimeSpan timeout = TimeSpan.FromSeconds(_monitoringOptions.HeartbeatTimeoutSeconds);
		List<AgentDto> result = agents.Select(agent => MapToDto(agent, utcNow, timeout)).ToList();
		return ServiceResult.Success(result);
	}

	private static AgentDto MapToDto(AgentEntity agent, DateTimeOffset utcNow, TimeSpan timeout)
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
	}
}
