// -----------------------------------------------------------------------------
// File: CollectResourcesTask.cs
// Path: ./src/Modules/WarAndOrder/WarAndOrder.Module/Tasks/CollectResourcesTask.cs
// Summary:
//   Implements the CollectResourcesTask component.
//
// Responsibilities:
//   - Provide the implementation for CollectResourcesTask
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using GameContracts.Common;
using GameContracts.Tasks;

namespace GameModules.WarAndOrder.Tasks;

/// <summary>
/// Example task: Collect resources.
/// 
/// NOTE:
/// This is only a scaffold.
/// Later you will implement the actual game interactions:
/// - navigate to resource buildings
/// - detect collect buttons
/// - tap
/// - verify result
/// </summary>
public sealed class CollectResourcesTask : WarAndOrderTaskBase
{
    public override string TaskId => "collect_resources";

    public override async Task<GameTaskResult> ExecuteAsync(GameContext context, CancellationToken ct)
    {
        // TODO: Implement real logic using Detection + DeviceAutomation.
        await Task.Delay(250, ct);

        return Ok("CollectResourcesTask executed (placeholder).");
    }
}