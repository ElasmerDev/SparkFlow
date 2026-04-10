// -----------------------------------------------------------------------------
// File: RuntimeModuleCommandExecutor.cs
// Path: ./src/Agent/SparkFlow.Agent.Runtime/RuntimeModuleCommandExecutor.cs
// Summary:
//   Executes typed module commands once the target module has been resolved.
// -----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GameContracts.Common;
using GameContracts.Health;
using GameContracts.Tasks;
using SparkFlow.GameContracts;

namespace SparkFlow.Agent.Runtime;

internal sealed class RuntimeModuleCommandExecutor
{
	private const string StatusCheckCommand = "status-check";
	private const string HealthCheckCommand = "health-check";
	private const string LaunchCommand = "launch";
	private const string LaunchGameCommand = "launch-game";
	private const string ShutdownCommand = "shutdown";
	private const string ShutdownGameCommand = "shutdown-game";

	public async Task<ModuleExecutionResult> ExecuteAsync(
		IGameAutomationModule module,
		string requestedModuleName,
		string taskName,
		IReadOnlyDictionary<string, string>? arguments,
		CancellationToken cancellationToken)
	{
		string normalizedTaskName = taskName.Trim().ToLowerInvariant();
		GameContext context = RuntimeGameContextFactory.Create(module, arguments);

		if (normalizedTaskName == StatusCheckCommand)
		{
			return ModuleExecutionResult.Success(
				RuntimeModulePayloadFactory.CreateStatusPayload(
					module,
					requestedModuleName,
					context,
					arguments,
					StatusCheckCommand));
		}

		if (normalizedTaskName is LaunchCommand or LaunchGameCommand)
		{
			await module.Lifecycle.LaunchAsync(context, cancellationToken).ConfigureAwait(false);
			await module.Lifecycle.WaitUntilReadyAsync(context, cancellationToken).ConfigureAwait(false);

			return ModuleExecutionResult.Success(
				RuntimeModulePayloadFactory.CreateLifecyclePayload(
					module,
					requestedModuleName,
					context,
					normalizedTaskName,
					"ready"));
		}

		if (normalizedTaskName is ShutdownCommand or ShutdownGameCommand)
		{
			await module.Lifecycle.ShutdownAsync(context, cancellationToken).ConfigureAwait(false);

			return ModuleExecutionResult.Success(
				RuntimeModulePayloadFactory.CreateLifecyclePayload(
					module,
					requestedModuleName,
					context,
					normalizedTaskName,
					"stopped"));
		}

		if (normalizedTaskName == HealthCheckCommand)
		{
			return await ExecuteHealthChecksAsync(
				module,
				requestedModuleName,
				context,
				arguments,
				cancellationToken).ConfigureAwait(false);
		}

		return await ExecuteTypedTaskAsync(
			module,
			requestedModuleName,
			taskName,
			context,
			cancellationToken).ConfigureAwait(false);
	}

	private static async Task<ModuleExecutionResult> ExecuteHealthChecksAsync(
		IGameAutomationModule module,
		string requestedModuleName,
		GameContext context,
		IReadOnlyDictionary<string, string>? arguments,
		CancellationToken cancellationToken)
	{
		bool shouldAutoFix = bool.TryParse(RuntimeArgumentReader.GetArgument(arguments, "autoFix"), out bool autoFix) && autoFix;
		List<Dictionary<string, object?>> issues = new List<Dictionary<string, object?>>();

		foreach (IGameHealthCheck check in module.HealthChecks)
		{
			GameHealthIssue? issue = await check.CheckAsync(context, cancellationToken).ConfigureAwait(false);
			if (issue is null)
			{
				continue;
			}

			bool fixedIssue = false;
			if (shouldAutoFix && issue.CanAutoFix)
			{
				fixedIssue = await check.FixAsync(context, cancellationToken).ConfigureAwait(false);
			}

			issues.Add(RuntimeModulePayloadFactory.CreateHealthIssue(check, issue, fixedIssue));
		}

		string payload = RuntimeModulePayloadFactory.CreateHealthPayload(module, requestedModuleName, context, issues);
		return issues.Count == 0
			? ModuleExecutionResult.Success(payload)
			: ModuleExecutionResult.Failure("One or more health checks reported issues.", payload);
	}

	private static async Task<ModuleExecutionResult> ExecuteTypedTaskAsync(
		IGameAutomationModule module,
		string requestedModuleName,
		string taskName,
		GameContext context,
		CancellationToken cancellationToken)
	{
		IGameTask? task = module.Tasks.FirstOrDefault(candidate =>
			string.Equals(candidate.TaskId, taskName, StringComparison.OrdinalIgnoreCase));

		if (task is null)
		{
			return ModuleExecutionResult.Failure(
				$"Task '{taskName}' is not registered for module '{requestedModuleName}'.",
				RuntimeModulePayloadFactory.CreateUnknownTaskPayload(module, requestedModuleName, taskName));
		}

		GameTaskResult taskResult = await task.ExecuteAsync(context, cancellationToken).ConfigureAwait(false);
		return RuntimeModulePayloadFactory.CreateTaskResult(module, requestedModuleName, context, task, taskResult);
	}
}
