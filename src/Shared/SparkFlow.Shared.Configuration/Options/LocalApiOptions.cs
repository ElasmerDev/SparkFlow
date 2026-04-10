// -----------------------------------------------------------------------------
// File: LocalApiOptions.cs
// Path: ./src/Shared/SparkFlow.Shared.Configuration/Options/LocalApiOptions.cs
// Summary:
//   Implements the LocalApiOptions component.
//
// Responsibilities:
//   - Provide the implementation for LocalApiOptions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.ComponentModel.DataAnnotations;

namespace SparkFlow.Shared.Configuration.Options;

public sealed class LocalApiOptions
{
	public const string SectionName = "LocalApi";

	[Required]
	public string Host { get; set; } = "127.0.0.1";

	[Range(1, 65535)]
	public int Port { get; set; } = 5271;

	public bool UseHttps { get; set; }

	[Range(1, 600)]
	public int RequestTimeoutSeconds { get; set; } = 15;

	public string GetBaseAddress()
	{
		string value = (UseHttps ? "https" : "http");
		return $"{value}://{Host}:{Port}";
	}
}
