// -----------------------------------------------------------------------------
// File: LogContext.cs
// Path: ./src/External/SparkFlow.External.Utilities/Logging/LogContext.cs
// Summary:
//   Implements the LogContextData component.
//
// Responsibilities:
//   - Provide the implementation for LogContextData
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Utilities.Logging;

public sealed class LogContextData
{
    public string? RunId { get; init; }
    public string? ProfileId { get; init; }
}

public static class LogContext
{
    private static readonly AsyncLocal<LogContextData?> _current = new();

    public static LogContextData? Current => _current.Value;

    public static IDisposable Push(LogContextData data)
    {
        var prev = _current.Value;
        _current.Value = data;
        return new PopDisposable(prev);
    }

    private sealed class PopDisposable : IDisposable
    {
        private readonly LogContextData? _prev;
        public PopDisposable(LogContextData? prev) => _prev = prev;
        public void Dispose() => _current.Value = _prev;
    }
}