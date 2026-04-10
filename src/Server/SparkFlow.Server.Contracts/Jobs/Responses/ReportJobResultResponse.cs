// -----------------------------------------------------------------------------
// File: ReportJobResultResponse.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Jobs/Responses/ReportJobResultResponse.cs
// Summary:
//   Implements the ReportJobResultResponse component.
//
// Responsibilities:
//   - Provide the implementation for ReportJobResultResponse
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Contracts.Jobs.Responses;

public sealed class ReportJobResultResponse
{
	public bool Accepted { get; set; }

	public string? ReasonCode { get; set; }

	public string? Message { get; set; }
}
