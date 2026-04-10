// -----------------------------------------------------------------------------
// File: IGameAutomationModule.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/IGameAutomationModule.cs
// Summary:
//   Defines the unified typed automation contract used by modern game modules.
//
// Responsibilities:
//   - Expose the lifecycle, detection, task, and health surfaces for a module
//   - Provide the single modern contract consumed by the agent runtime
//   - Replace the previous split between string-command and abstraction-only models
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using GameContracts.Detection;
using GameContracts.Health;
using GameContracts.Lifecycle;
using GameContracts.Tasks;

namespace SparkFlow.GameContracts;

public interface IGameAutomationModule
{
    string GameId { get; }

    IGameLifecycle Lifecycle { get; }

    IGameDetector Detector { get; }

    IEnumerable<IGameTask> Tasks { get; }

    IEnumerable<IGameHealthCheck> HealthChecks { get; }
}
