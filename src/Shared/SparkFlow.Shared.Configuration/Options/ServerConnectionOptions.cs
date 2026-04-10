// -----------------------------------------------------------------------------
// File: ServerConnectionOptions.cs
// Path: ./src/Shared/SparkFlow.Shared.Configuration/Options/ServerConnectionOptions.cs
// Summary:
//   Implements the ServerConnectionOptions component.
//
// Responsibilities:
//   - Provide the implementation for ServerConnectionOptions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.ComponentModel.DataAnnotations;

namespace SparkFlow.Shared.Configuration.Options;

public sealed class ServerConnectionOptions
{
	public const string SectionName = "Server";

	[Required]
	public string BaseUrl { get; set; } = string.Empty;

	[Range(1, 600)]
	public int RequestTimeoutSeconds { get; set; } = 30;

	public string? ApiKey { get; set; }
}
