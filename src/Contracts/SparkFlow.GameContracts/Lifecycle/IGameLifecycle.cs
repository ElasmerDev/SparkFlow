// -----------------------------------------------------------------------------
// File: IGameLifecycle.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Lifecycle/IGameLifecycle.cs
// Summary:
//   Defines the IGameLifecycle contract.
//
// Responsibilities:
//   - Describe the contract exposed by IGameLifecycle
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Threading;
using System.Threading.Tasks;
using GameContracts.Common;

namespace GameContracts.Lifecycle;

public interface IGameLifecycle
{
    Task InstallAsync(GameContext context, CancellationToken ct);
    Task LaunchAsync(GameContext context, CancellationToken ct);
    Task WaitUntilReadyAsync(GameContext context, CancellationToken ct);
    Task ShutdownAsync(GameContext context, CancellationToken ct);
}