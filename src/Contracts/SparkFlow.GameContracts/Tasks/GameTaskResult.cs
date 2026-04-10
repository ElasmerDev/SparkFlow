// -----------------------------------------------------------------------------
// File: GameTaskResult.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Tasks/GameTaskResult.cs
// Summary:
//   Defines the game task execution result model.
//
// Responsibilities:
//   - Represent modern success/failure outcomes used by module tasks
//   - Preserve legacy status-based semantics needed by migrated infrastructure
//   - Provide helper factory methods for common task outcomes
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace GameContracts.Tasks;

public sealed class GameTaskResult
{
    public GameTaskResult(bool success, string message)
    {
        Status = success ? GameTaskStatus.Success : GameTaskStatus.Failed;
        Message = message;
    }

    public GameTaskStatus Status { get; init; }

    public string Message { get; init; } = string.Empty;

    public bool Success => Status == GameTaskStatus.Success;

    public static GameTaskResult SuccessResult(string? msg = null)
        => new(true, msg ?? string.Empty);

    public static GameTaskResult Failed(string? msg = null)
        => new(false, msg ?? string.Empty);

    public static GameTaskResult Retry(string? msg = null)
        => new GameTaskResult(false, msg ?? string.Empty)
        {
            Status = GameTaskStatus.Retryable
        };

    public static GameTaskResult Skipped(string? msg = null)
        => new GameTaskResult(false, msg ?? string.Empty)
        {
            Status = GameTaskStatus.Skipped
        };

    public static GameTaskResult Cancelled(string? msg = null)
        => new GameTaskResult(false, msg ?? string.Empty)
        {
            Status = GameTaskStatus.Cancelled
        };
}
