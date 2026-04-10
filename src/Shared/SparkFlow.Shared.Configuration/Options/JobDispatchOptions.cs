// -----------------------------------------------------------------------------
// File: JobDispatchOptions.cs
// Path: ./src/Shared/SparkFlow.Shared.Configuration/Options/JobDispatchOptions.cs
// Summary:
//   Implements the JobDispatchOptions component.
//
// Responsibilities:
//   - Provide the implementation for JobDispatchOptions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.ComponentModel.DataAnnotations;

namespace SparkFlow.Shared.Configuration.Options;

public sealed class JobDispatchOptions
{
    public const string SectionName = "JobDispatch";

    [Range(1, 86400)]
    public int AssignmentLeaseSeconds { get; set; } = 60;

    [Range(1, 3600)]
    public int NoJobRetryAfterSeconds { get; set; } = 5;
}
