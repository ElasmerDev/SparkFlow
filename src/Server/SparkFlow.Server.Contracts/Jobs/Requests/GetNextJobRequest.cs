// -----------------------------------------------------------------------------
// File: GetNextJobRequest.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Jobs/Requests/GetNextJobRequest.cs
// Summary:
//   Implements the GetNextJobRequest component.
//
// Responsibilities:
//   - Provide the implementation for GetNextJobRequest
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Server.Contracts.Jobs.Requests;

public sealed class GetNextJobRequest
{
	public Guid AgentId { get; set; }

	public DateTime RequestedAtUtc { get; set; }

	public string? AgentVersion { get; set; }

	public string? HostName { get; set; }
}
