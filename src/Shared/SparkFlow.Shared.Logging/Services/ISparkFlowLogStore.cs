// -----------------------------------------------------------------------------
// File: ISparkFlowLogStore.cs
// Path: ./src/Shared/SparkFlow.Shared.Logging/Services/ISparkFlowLogStore.cs
// Summary:
//   Defines the shared in-memory log store contract used by SparkFlow hosts.
//
// Responsibilities:
//   - Expose a consistent snapshot API for live log viewers
//   - Publish entry-added and clear events for reactive UI consumers
//   - Provide a single clearing surface for the active in-memory log buffer
//
// Notes:
//   - Backed by the shared Serilog pipeline rather than legacy event wiring
// -----------------------------------------------------------------------------
using SparkFlow.Shared.Logging.Models;

namespace SparkFlow.Shared.Logging.Services;

public interface ISparkFlowLogStore
{
    event EventHandler<SparkFlowLogEntry>? EntryAdded;

    event EventHandler? Cleared;

    IReadOnlyList<SparkFlowLogEntry> GetSnapshot();

    void Clear();
}
