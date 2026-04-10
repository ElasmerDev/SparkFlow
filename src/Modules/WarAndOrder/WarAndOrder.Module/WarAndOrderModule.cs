// -----------------------------------------------------------------------------
// File: WarAndOrderModule.cs
// Path: ./src/Modules/WarAndOrder/WarAndOrder.Module/WarAndOrderModule.cs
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
using SparkFlow.GameContracts;
using System.Text.Json;

namespace WarAndOrder.Module;

#pragma warning disable CS0618
public sealed class WarAndOrderModule : IGameModule
#pragma warning restore CS0618
{
    public string Name => "WarAndOrder";

    public Task<ModuleExecutionResult> ExecuteAsync(
        string taskName,
        IReadOnlyDictionary<string, string>? arguments,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return taskName.Trim().ToLowerInvariant() switch
        {
            "status-check" => Task.FromResult(ExecuteStatusCheck(arguments)),
            _ => Task.FromResult(ModuleExecutionResult.Failure(
                $"Unsupported task '{taskName}' for module '{Name}'."))
        };
    }

    private ModuleExecutionResult ExecuteStatusCheck(IReadOnlyDictionary<string, string>? arguments)
    {
        var outputJson = JsonSerializer.Serialize(new Dictionary<string, string?>
        {
            ["module"] = Name,
            ["task"] = "status-check",
            ["status"] = "ready",
            ["profile"] = GetArgument(arguments, "profile") ?? "default",
            ["region"] = GetArgument(arguments, "region") ?? "global"
        });

        return ModuleExecutionResult.Success(outputJson);
    }

    private static string? GetArgument(IReadOnlyDictionary<string, string>? arguments, string key)
    {
        if (arguments is null)
        {
            return null;
        }

        return arguments.TryGetValue(key, out var value)
            ? value
            : null;
    }
}
