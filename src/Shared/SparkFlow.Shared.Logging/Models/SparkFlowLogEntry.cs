// -----------------------------------------------------------------------------
// File: SparkFlowLogEntry.cs
// Path: ./src/Shared/SparkFlow.Shared.Logging/Models/SparkFlowLogEntry.cs
// Summary:
//   Represents a normalized log entry captured by the shared SparkFlow logger.
//
// Responsibilities:
//   - Carry the rendered log message for UI and diagnostics consumers
//   - Preserve shared metadata such as channel, correlation, and profile context
//   - Decouple log viewers from Serilog-specific event objects
//
// Notes:
//   - Used by the shared in-memory log store and client log pages
// -----------------------------------------------------------------------------
namespace SparkFlow.Shared.Logging.Models;

public sealed class SparkFlowLogEntry
{
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;

    public string Application { get; init; } = string.Empty;

    public string Environment { get; init; } = string.Empty;

    public string Instance { get; init; } = string.Empty;

    public string Component { get; init; } = string.Empty;

    public string Channel { get; init; } = string.Empty;

    public string Source { get; init; } = string.Empty;

    public string Level { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public string RunId { get; init; } = string.Empty;

    public string ProfileId { get; init; } = string.Empty;

    public string CorrelationId { get; init; } = string.Empty;

    public int SessionId { get; init; }

    public string Exception { get; init; } = string.Empty;
}
