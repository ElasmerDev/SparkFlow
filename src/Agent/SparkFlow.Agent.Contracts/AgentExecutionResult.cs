// -----------------------------------------------------------------------------
// File: AgentExecutionResult.cs
// Path: ./src/Agent/SparkFlow.Agent.Contracts/AgentExecutionResult.cs
// Summary:
//   Defines the AgentExecutionResult data model.
//
// Responsibilities:
//   - Provide the implementation for AgentExecutionResult
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Agent.Contracts;

public sealed record AgentExecutionResult
{
    public string Status { get; init; } = "Succeeded";

    public string? OutputJson { get; init; }

    public string? ErrorMessage { get; init; }

    public static AgentExecutionResult Succeeded(string? outputJson = null)
    {
        return new AgentExecutionResult
        {
            Status = "Succeeded",
            OutputJson = outputJson
        };
    }

    public static AgentExecutionResult Failed(string errorMessage, string? outputJson = null)
    {
        return new AgentExecutionResult
        {
            Status = "Failed",
            ErrorMessage = errorMessage,
            OutputJson = outputJson
        };
    }

    public static AgentExecutionResult Cancelled(string? errorMessage = null, string? outputJson = null)
    {
        return new AgentExecutionResult
        {
            Status = "Cancelled",
            ErrorMessage = errorMessage,
            OutputJson = outputJson
        };
    }
}
