// -----------------------------------------------------------------------------
// File: AgentRecord.cs
// Path: ./src/Server/SparkFlow.Server.Domain/AgentRecord.cs
// Summary:
//   Implements the AgentRecord component.
//
// Responsibilities:
//   - Provide the implementation for AgentRecord
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Domain;

public sealed class AgentRecord
{
	public string AgentId { get; }

	public string MachineName { get; }

	public AgentRecord(string agentId, string machineName)
	{
		AgentId = agentId;
		MachineName = machineName;
	}
}
