// -----------------------------------------------------------------------------
// File: AgentExecutionOptions.cs
// Path: ./src/Shared/SparkFlow.Shared.Configuration/Options/AgentExecutionOptions.cs
// Summary:
//   Implements the AgentExecutionOptions component.
//
// Responsibilities:
//   - Provide the implementation for AgentExecutionOptions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.ComponentModel.DataAnnotations;

namespace SparkFlow.Shared.Configuration.Options;

public sealed class AgentExecutionOptions
{
	public const string SectionName = "AgentExecution";

	[Range(1, 3600)]
	public int HeartbeatIntervalSeconds { get; set; } = 10;

	[Range(1, 3600)]
	public int MaxTransientBackoffSeconds { get; set; } = 60;

	[Range(1, 3600)]
	public int FatalFailureDelaySeconds { get; set; } = 30;

	[Range(1, 300)]
	public int RecoveryDelaySeconds { get; set; } = 2;
}
