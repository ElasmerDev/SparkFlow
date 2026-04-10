// -----------------------------------------------------------------------------
// File: HeartbeatResponse.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Agents/Responses/HeartbeatResponse.cs
// Summary:
//   Implements the HeartbeatResponse component.
//
// Responsibilities:
//   - Provide the implementation for HeartbeatResponse
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Server.Contracts.Agents.Responses;

public sealed class HeartbeatResponse
{
	public bool Accepted { get; set; }

	public string? ReasonCode { get; set; }

	public string RuntimeState { get; set; } = string.Empty;

	public DateTimeOffset ServerTimeUtc { get; set; }
}
