// -----------------------------------------------------------------------------
// File: AgentTrustState.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Enums/AgentTrustState.cs
// Summary:
//   Implements the AgentTrustState component.
//
// Responsibilities:
//   - Provide the implementation for AgentTrustState
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Domain.Enums;

public enum AgentTrustState
{
	Unverified,
	Trusted,
	SuspiciousClone,
	ProtocolMismatch,
	Revoked
}
