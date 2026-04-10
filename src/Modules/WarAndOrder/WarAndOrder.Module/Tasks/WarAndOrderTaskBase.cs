// -----------------------------------------------------------------------------
// File: WarAndOrderTaskBase.cs
// Path: ./src/Modules/WarAndOrder/WarAndOrder.Module/Tasks/WarAndOrderTaskBase.cs
// Summary:
//   Implements the WarAndOrderTaskBase component.
//
// Responsibilities:
//   - Provide the implementation for WarAndOrderTaskBase
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using GameContracts.Common;
using GameContracts.Tasks;

namespace GameModules.WarAndOrder.Tasks;

/// <summary>
/// Base class for WarAndOrder tasks.
/// Use it to share helper methods and common patterns.
/// </summary>
public abstract class WarAndOrderTaskBase : IGameTask
{
    public abstract string TaskId { get; }

    public abstract Task<GameTaskResult> ExecuteAsync(GameContext context, CancellationToken ct);

    protected static GameTaskResult Ok(string message) => new(true, message);
    protected static GameTaskResult Fail(string message) => new(false, message);
}