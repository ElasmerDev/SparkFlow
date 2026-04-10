// -----------------------------------------------------------------------------
// File: RegisterAgentResponse.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Agents/Responses/RegisterAgentResponse.cs
// Summary:
//   Implements the RegisterAgentResponse component.
//
// Responsibilities:
//   - Provide the implementation for RegisterAgentResponse
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Server.Contracts.Agents.Responses;

public sealed class RegisterAgentResponse
{
	public Guid AgentId { get; set; }

	public string WorkerAuthToken { get; set; } = string.Empty;

	public DateTimeOffset RegisteredAtUtc { get; set; }

	public string AdminState { get; set; } = string.Empty;

	public string TrustState { get; set; } = string.Empty;
}
