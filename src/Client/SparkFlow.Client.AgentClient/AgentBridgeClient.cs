// -----------------------------------------------------------------------------
// File: AgentBridgeClient.cs
// Path: ./src/Client/SparkFlow.Client.AgentClient/AgentBridgeClient.cs
// Summary:
//   Implements the AgentBridgeClient component.
//
// Responsibilities:
//   - Provide the implementation for AgentBridgeClient
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SparkFlow.Client.AgentClient;

public sealed class AgentBridgeClient
{
	public Task<IReadOnlyList<string>> GetAvailableTasksAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return Task.FromResult((IReadOnlyList<string>)new string[3] { "TrainTroops", "HealTroops", "GatherResources" });
	}
}
