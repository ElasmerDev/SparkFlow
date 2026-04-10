// -----------------------------------------------------------------------------
// File: ModuleExecutionResult.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/ModuleExecutionResult.cs
// Summary:
//   Defines the ModuleExecutionResult data model.
//
// Responsibilities:
//   - Provide the implementation for ModuleExecutionResult
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.GameContracts;

public sealed record ModuleExecutionResult
{
    public bool IsSuccess { get; init; }

    public string? OutputJson { get; init; }

    public string? ErrorMessage { get; init; }

    public static ModuleExecutionResult Success(string? outputJson = null)
    {
        return new ModuleExecutionResult
        {
            IsSuccess = true,
            OutputJson = outputJson
        };
    }

    public static ModuleExecutionResult Failure(string errorMessage, string? outputJson = null)
    {
        return new ModuleExecutionResult
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            OutputJson = outputJson
        };
    }
}
