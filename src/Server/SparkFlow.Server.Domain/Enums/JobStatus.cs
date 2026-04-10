// -----------------------------------------------------------------------------
// File: JobStatus.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Enums/JobStatus.cs
// Summary:
//   Defines the JobStatus enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by JobStatus
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Domain.Enums;

public enum JobStatus
{
    Pending = 0,
    Assigned = 1,
    Succeeded = 2,
    Failed = 3,
    Cancelled = 4
}
