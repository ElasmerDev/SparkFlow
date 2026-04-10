// -----------------------------------------------------------------------------
// File: GetNextJobResponse.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Jobs/Responses/GetNextJobResponse.cs
// Summary:
//   Implements the GetNextJobResponse component.
//
// Responsibilities:
//   - Provide the implementation for GetNextJobResponse
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Server.Contracts.Jobs.Responses;

public sealed class GetNextJobResponse
{
	public bool HasJob { get; set; }

	public Guid? JobId { get; set; }

	public string? ModuleName { get; set; }

	public string? TaskName { get; set; }

	public string? PayloadJson { get; set; }

	public DateTime? AssignedAtUtc { get; set; }

	public int? RetryAfterSeconds { get; set; }
}
