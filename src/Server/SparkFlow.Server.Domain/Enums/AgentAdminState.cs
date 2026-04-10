// -----------------------------------------------------------------------------
// File: AgentAdminState.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Enums/AgentAdminState.cs
// Summary:
//   Implements the AgentAdminState component.
//
// Responsibilities:
//   - Provide the implementation for AgentAdminState
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Domain.Enums;

public enum AgentAdminState
{
	PendingApproval,
	Active,
	Disabled,
	Revoked
}
