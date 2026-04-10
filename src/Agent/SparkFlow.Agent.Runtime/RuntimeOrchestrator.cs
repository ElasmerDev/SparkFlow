// -----------------------------------------------------------------------------
// File: RuntimeOrchestrator.cs
// Path: ./src/Agent/SparkFlow.Agent.Runtime/RuntimeOrchestrator.cs
// Summary:
//   Routes agent commands to either built-in runtime handlers or game modules.
//
// Responsibilities:
//   - Execute built-in SparkFlow runtime commands
//   - Dispatch module-scoped commands to the matching game module
//   - Return normalized AgentExecutionResult responses
// -----------------------------------------------------------------------------

extern alias AgentContracts;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SparkFlow.GameContracts;
using AgentCommand = AgentContracts::SparkFlow.Agent.Contracts.AgentCommand;
using AgentExecutionResult = AgentContracts::SparkFlow.Agent.Contracts.AgentExecutionResult;

namespace SparkFlow.Agent.Runtime;

public sealed class RuntimeOrchestrator
{
    private readonly RuntimeBuiltInCommandExecutor _builtInCommandExecutor;

    private readonly RuntimeModuleCommandExecutor _moduleCommandExecutor;

    private readonly RuntimeModuleRegistry _moduleRegistry;

    public RuntimeOrchestrator(IEnumerable<IGameAutomationModule>? modules = null)
    {
        _builtInCommandExecutor = new RuntimeBuiltInCommandExecutor();
        _moduleCommandExecutor = new RuntimeModuleCommandExecutor();
        _moduleRegistry = new RuntimeModuleRegistry(modules);
    }

    public Task<AgentExecutionResult> ExecuteAsync(
        AgentCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            return Task.FromResult(AgentExecutionResult.Failed("Command name is required."));
        }

        cancellationToken.ThrowIfCancellationRequested();

        if (_builtInCommandExecutor.TryExecute(command, out AgentExecutionResult? builtInResult))
        {
            return Task.FromResult(builtInResult!);
        }

        return ExecuteModuleCommandAsync(command, cancellationToken);
    }

    private async Task<AgentExecutionResult> ExecuteModuleCommandAsync(
        AgentCommand command,
        CancellationToken cancellationToken)
    {
        if (!TrySplitCommandName(command.Name, out var moduleName, out var taskName))
        {
            return AgentExecutionResult.Failed(
                $"Unsupported agent command '{command.Name}'.");
        }

        if (!_moduleRegistry.TryResolve(moduleName, out IGameAutomationModule? module))
        {
            return AgentExecutionResult.Failed(
                $"No module is registered for command '{command.Name}'.");
        }

        ModuleExecutionResult result = await _moduleCommandExecutor.ExecuteAsync(
            module,
            moduleName,
            taskName,
            command.Arguments,
            cancellationToken);

        return result.IsSuccess
            ? AgentExecutionResult.Succeeded(result.OutputJson)
            : AgentExecutionResult.Failed(
                result.ErrorMessage ?? $"Module '{moduleName}' failed.",
                result.OutputJson);
    }

    private static bool TrySplitCommandName(
        string commandName,
        out string moduleName,
        out string taskName)
    {
        moduleName = string.Empty;
        taskName = string.Empty;

        if (string.IsNullOrWhiteSpace(commandName))
        {
            return false;
        }

        var separatorIndex = commandName.IndexOf('.');
        if (separatorIndex <= 0 || separatorIndex == commandName.Length - 1)
        {
            return false;
        }

        moduleName = commandName[..separatorIndex];
        taskName = commandName[(separatorIndex + 1)..];

        return true;
    }
}
