// -----------------------------------------------------------------------------
// File: IGameTask.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Tasks/IGameTask.cs
// Summary:
//   Defines the IGameTask contract.
//
// Responsibilities:
//   - Describe the contract exposed by IGameTask
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Threading;
using System.Threading.Tasks;
using GameContracts.Common;

namespace GameContracts.Tasks;

public interface IGameTask
{
    string TaskId { get; }
    Task<GameTaskResult> ExecuteAsync(GameContext context, CancellationToken ct);
}