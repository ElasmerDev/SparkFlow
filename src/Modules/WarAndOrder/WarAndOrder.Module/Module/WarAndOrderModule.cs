// -----------------------------------------------------------------------------
// File: WarAndOrderModule.cs
// Path: ./src/Modules/WarAndOrder/WarAndOrder.Module/Module/WarAndOrderModule.cs
// Summary:
//   Implements the WarAndOrderModule component.
//
// Responsibilities:
//   - Provide the implementation for WarAndOrderModule
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using GameContracts.Detection;
using GameContracts.Health;
using GameContracts.Lifecycle;
using GameContracts.Tasks;
using GameModules.WarAndOrder.Common;
using SparkFlow.GameContracts;

namespace GameModules.WarAndOrder.Module;

/// <summary>
/// The "entry point" for the War and Order game module.
/// Core will discover it via DI as <see cref="IGameAutomationModule"/>.
/// </summary>
public sealed class WarAndOrderModule : IGameAutomationModule
{
    public string GameId => WarAndOrderConstants.GameId;

    public IGameLifecycle Lifecycle { get; }
    public IGameDetector Detector { get; }
    public IEnumerable<IGameTask> Tasks { get; }
    public IEnumerable<IGameHealthCheck> HealthChecks { get; }

    public WarAndOrderModule(
        IGameLifecycle lifecycle,
        IGameDetector detector,
        IEnumerable<IGameTask> tasks,
        IEnumerable<IGameHealthCheck> healthChecks)
    {
        Lifecycle = lifecycle;
        Detector = detector;
        Tasks = tasks;
        HealthChecks = healthChecks;
    }
}
