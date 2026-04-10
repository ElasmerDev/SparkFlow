// -----------------------------------------------------------------------------
// File: AgentRuntimeState.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Enums/AgentRuntimeState.cs
// Summary:
//   Implements the AgentRuntimeState component.
//
// Responsibilities:
//   - Provide the implementation for AgentRuntimeState
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Domain.Enums;

public enum AgentRuntimeState
{
	Offline,
	Online,
	Idle,
	Busy,
	Unhealthy
}
