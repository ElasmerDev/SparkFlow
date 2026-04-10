// -----------------------------------------------------------------------------
// File: AgentMonitoringOptions.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Options/AgentMonitoringOptions.cs
// Summary:
//   Implements the AgentMonitoringOptions component.
//
// Responsibilities:
//   - Provide the implementation for AgentMonitoringOptions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.ComponentModel.DataAnnotations;

namespace SparkFlow.Server.Application.Agents.Options;

public sealed class AgentMonitoringOptions
{
	public const string SectionName = "AgentMonitoring";

	[Range(5, 86400)]
	public int HeartbeatTimeoutSeconds { get; set; } = 60;
}
