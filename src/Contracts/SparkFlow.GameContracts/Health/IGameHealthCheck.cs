// -----------------------------------------------------------------------------
// File: IGameHealthCheck.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Health/IGameHealthCheck.cs
// Summary:
//   Defines the IGameHealthCheck contract.
//
// Responsibilities:
//   - Describe the contract exposed by IGameHealthCheck
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Threading;
using System.Threading.Tasks;
using GameContracts.Common;

namespace GameContracts.Health;

public interface IGameHealthCheck
{
    string CheckId { get; }

    /// <summary>
    /// Return null if OK, otherwise return an issue.
    /// </summary>
    Task<GameHealthIssue?> CheckAsync(GameContext context, CancellationToken ct);

    /// <summary>
    /// Try to fix automatically. Return true if fix likely succeeded.
    /// </summary>
    Task<bool> FixAsync(GameContext context, CancellationToken ct);
}