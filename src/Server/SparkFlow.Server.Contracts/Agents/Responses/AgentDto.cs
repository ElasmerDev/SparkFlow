// -----------------------------------------------------------------------------
// File: AgentDto.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Agents/Responses/AgentDto.cs
// Summary:
//   Implements the AgentDto component.
//
// Responsibilities:
//   - Provide the implementation for AgentDto
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Server.Contracts.Agents.Responses;

public sealed class AgentDto
{
	public Guid AgentId { get; set; }

	public string InstallationId { get; set; } = string.Empty;

	public string DisplayName { get; set; } = string.Empty;

	public string HostName { get; set; } = string.Empty;

	public string ProtocolVersion { get; set; } = string.Empty;

	public bool IsOnline { get; set; }

	public bool HasRuntimeCredential { get; set; }

	public DateTime LastSeen { get; set; }

	public DateTimeOffset CreatedAtUtc { get; set; }

	public string AdminState { get; set; } = string.Empty;

	public string TrustState { get; set; } = string.Empty;

	public string RuntimeState { get; set; } = string.Empty;
}
