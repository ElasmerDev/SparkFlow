// -----------------------------------------------------------------------------
// File: AgentSelectionService.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Services/AgentSelectionService.cs
// Summary:
//   Implements the AgentSelectionService component.
//
// Responsibilities:
//   - Provide the implementation for AgentSelectionService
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
using SparkFlow.Server.Domain.Interfaces;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.Application.Agents.Services;

public sealed class AgentSelectionService
{
	private readonly IAgentRepository _repository;

	private readonly IServerClock _clock;

	private readonly AgentMonitoringOptions _monitoringOptions;

	public AgentSelectionService(IAgentRepository repository, IServerClock clock, IOptions<AgentMonitoringOptions> monitoringOptions)
	{
		ArgumentNullException.ThrowIfNull(repository, "repository");
		ArgumentNullException.ThrowIfNull(clock, "clock");
		ArgumentNullException.ThrowIfNull(monitoringOptions, "monitoringOptions");
		_repository = repository;
		_clock = clock;
		_monitoringOptions = monitoringOptions.Value;
	}

	public async Task<List<AgentEntity>> GetAvailableAgentsAsync(CancellationToken cancellationToken)
	{
		IReadOnlyList<AgentEntity> agents = await _repository.GetAllAsync(cancellationToken);
		DateTime utcNow = _clock.UtcNow.UtcDateTime;
		TimeSpan timeout = TimeSpan.FromSeconds(_monitoringOptions.HeartbeatTimeoutSeconds);
		return (from agent in agents
			where agent.IsAvailableAt(utcNow, timeout)
			orderby agent.DisplayName, agent.AgentId
			select agent).ToList();
	}
}
