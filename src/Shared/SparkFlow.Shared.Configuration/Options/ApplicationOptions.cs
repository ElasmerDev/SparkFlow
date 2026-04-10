// -----------------------------------------------------------------------------
// File: ApplicationOptions.cs
// Path: ./src/Shared/SparkFlow.Shared.Configuration/Options/ApplicationOptions.cs
// Summary:
//   Implements the ApplicationOptions component.
//
// Responsibilities:
//   - Provide the implementation for ApplicationOptions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.ComponentModel.DataAnnotations;

namespace SparkFlow.Shared.Configuration.Options;

public sealed class ApplicationOptions
{
	public const string SectionName = "Application";

	[Required]
	public string ApplicationName { get; set; } = "SparkFlow";

	[Required]
	public string EnvironmentName { get; set; } = "Development";

	public string? InstanceName { get; set; }
}
