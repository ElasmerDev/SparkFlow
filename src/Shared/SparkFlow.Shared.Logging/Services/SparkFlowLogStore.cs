// -----------------------------------------------------------------------------
// File: SparkFlowLogStore.cs
// Path: ./src/Shared/SparkFlow.Shared.Logging/Services/SparkFlowLogStore.cs
// Summary:
//   Stores recent log entries emitted through the shared SparkFlow logger.
//
// Responsibilities:
//   - Keep a bounded in-memory snapshot of recent log entries
//   - Publish add and clear notifications for live viewers
//   - Remain thread-safe across UI, server, and worker processes
//
// Notes:
//   - Intended to be populated by the shared Serilog sink
// -----------------------------------------------------------------------------
using SparkFlow.Shared.Logging.Models;

namespace SparkFlow.Shared.Logging.Services;

public sealed class SparkFlowLogStore : ISparkFlowLogStore
{
    private readonly object _sync = new();
    private readonly List<SparkFlowLogEntry> _entries = new();

    public SparkFlowLogStore(int maxEntries = 3000)
    {
        MaxEntries = maxEntries <= 0 ? 3000 : maxEntries;
    }

    public event EventHandler<SparkFlowLogEntry>? EntryAdded;

    public event EventHandler? Cleared;

    public int MaxEntries { get; }

    public IReadOnlyList<SparkFlowLogEntry> GetSnapshot()
    {
        lock (_sync)
        {
            return _entries.ToArray();
        }
    }

    public void Clear()
    {
        lock (_sync)
        {
            _entries.Clear();
        }

        Cleared?.Invoke(this, EventArgs.Empty);
    }

    public void Append(SparkFlowLogEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        lock (_sync)
        {
            _entries.Add(entry);

            var overflow = _entries.Count - MaxEntries;
            if (overflow > 0)
            {
                _entries.RemoveRange(0, overflow);
            }
        }

        EntryAdded?.Invoke(this, entry);
    }
}
