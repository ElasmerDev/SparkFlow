// -----------------------------------------------------------------------------
// File: IGameDetector.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Detection/IGameDetector.cs
// Summary:
//   Defines the IGameDetector contract.
//
// Responsibilities:
//   - Describe the contract exposed by IGameDetector
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Threading;
using System.Threading.Tasks;
using GameContracts.Common;

namespace GameContracts.Detection;

public interface IGameDetector
{
    Task<bool> IsInstalledAsync(GameContext context, CancellationToken ct);
    Task<bool> IsMainScreenReadyAsync(GameContext context, CancellationToken ct);
    Task<bool> IsTutorialCompletedAsync(GameContext context, CancellationToken ct);
    Task<bool> HasBlockingDialogsAsync(GameContext context, CancellationToken ct);
}