// -----------------------------------------------------------------------------
// File: GameTaskStatus.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Tasks/GameTaskStatus.cs
// Summary:
//   Defines the status values for game task execution.
//
// Responsibilities:
//   - Preserve legacy task outcome statuses used by migrated infrastructure
//   - Provide a richer outcome model than a plain success flag
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace GameContracts.Tasks;

public enum GameTaskStatus
{
    Success = 0,
    Failed = 1,
    Retryable = 2,
    Skipped = 3,
    Cancelled = 4
}
