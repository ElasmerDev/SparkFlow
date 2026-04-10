// -----------------------------------------------------------------------------
// File: LoggingOptions.cs
// Path: ./src/Shared/SparkFlow.Shared.Configuration/Options/LoggingOptions.cs
// Summary:
//   Implements the LoggingOptions component.
//
// Responsibilities:
//   - Provide the implementation for LoggingOptions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.ComponentModel.DataAnnotations;

namespace SparkFlow.Shared.Configuration.Options;

public sealed class LoggingOptions
{
	public const string SectionName = "Logging";

	[Required]
	public string MinimumLevel { get; set; } = "Information";

	[Required]
	public string LogDirectory { get; set; } = "logs";

	[Required]
	public string RollingInterval { get; set; } = "Day";

	[Range(1, 365)]
	public int RetainedFileCountLimit { get; set; } = 30;

	public bool WriteToConsole { get; set; } = true;

	public bool WriteToDebug { get; set; } = true;

	public bool WriteToFile { get; set; } = true;
}
