// -----------------------------------------------------------------------------
// File: ReportJobResultRequest.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Jobs/Requests/ReportJobResultRequest.cs
// Summary:
//   Implements the ReportJobResultRequest component.
//
// Responsibilities:
//   - Provide the implementation for ReportJobResultRequest
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Server.Contracts.Jobs.Requests;

public sealed class ReportJobResultRequest
{
	public Guid JobId { get; set; }

	public Guid AgentId { get; set; }

	public string Status { get; set; } = string.Empty;

	public DateTime StartedAtUtc { get; set; }

	public DateTime CompletedAtUtc { get; set; }

	public string? ErrorMessage { get; set; }

	public string? OutputJson { get; set; }
}
