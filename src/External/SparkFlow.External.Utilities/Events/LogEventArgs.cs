// -----------------------------------------------------------------------------
// File: LogEventArgs.cs
// Path: ./src/External/SparkFlow.External.Utilities/Events/LogEventArgs.cs
// Summary:
//   Implements the LogEventArgs component.
//
// Responsibilities:
//   - Provide the implementation for LogEventArgs
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.External.Utilities.Models;

namespace SparkFlow.External.Utilities.Events;

public sealed class LogEventArgs : EventArgs
{
    public LogEntry LogEntry { get; }

    public LogEventArgs(LogEntry logEntry)
    {
        LogEntry = logEntry ?? throw new ArgumentNullException(nameof(logEntry));
    }
}
