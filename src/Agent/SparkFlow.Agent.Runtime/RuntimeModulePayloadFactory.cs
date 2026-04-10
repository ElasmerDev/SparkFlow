// -----------------------------------------------------------------------------
// File: RuntimeModulePayloadFactory.cs
// Path: ./src/Agent/SparkFlow.Agent.Runtime/RuntimeModulePayloadFactory.cs
// Summary:
//   Centralizes JSON payload creation for module command execution results.
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using GameContracts.Common;
using GameContracts.Health;
using GameContracts.Tasks;
using SparkFlow.GameContracts;

namespace SparkFlow.Agent.Runtime;

internal static class RuntimeModulePayloadFactory
{
	public static string CreateStatusPayload(
		IGameAutomationModule module,
		string requestedModuleName,
		GameContext context,
		IReadOnlyDictionary<string, string>? arguments,
		string statusCheckCommand)
	{
		return JsonSerializer.Serialize(new Dictionary<string, object?>
		{
			["module"] = requestedModuleName,
			["gameId"] = module.GameId,
			["task"] = statusCheckCommand,
			["status"] = "ready",
			["profileId"] = context.ProfileId,
			["deviceId"] = context.DeviceId,
			["region"] = RuntimeArgumentReader.GetArgument(arguments, "region"),
			["tasks"] = module.Tasks.Select(static task => task.TaskId).OrderBy(static task => task).ToArray(),
			["healthChecks"] = module.HealthChecks.Select(static check => check.CheckId).OrderBy(static check => check).ToArray()
		});
	}

	public static string CreateLifecyclePayload(
		IGameAutomationModule module,
		string requestedModuleName,
		GameContext context,
		string commandName,
		string state)
	{
		return JsonSerializer.Serialize(new Dictionary<string, object?>
		{
			["module"] = requestedModuleName,
			["gameId"] = module.GameId,
			["command"] = commandName,
			["state"] = state,
			["profileId"] = context.ProfileId,
			["deviceId"] = context.DeviceId
		});
	}

	public static string CreateUnknownTaskPayload(
		IGameAutomationModule module,
		string requestedModuleName,
		string taskName)
	{
		string[] knownTasks = module.Tasks
			.Select(static candidate => candidate.TaskId)
			.OrderBy(static candidate => candidate, System.StringComparer.OrdinalIgnoreCase)
			.ToArray();

		return JsonSerializer.Serialize(new Dictionary<string, object?>
		{
			["module"] = requestedModuleName,
			["gameId"] = module.GameId,
			["requestedTask"] = taskName,
			["knownTasks"] = knownTasks
		});
	}

	public static string CreateHealthPayload(
		IGameAutomationModule module,
		string requestedModuleName,
		GameContext context,
		List<Dictionary<string, object?>> issues)
	{
		return JsonSerializer.Serialize(new Dictionary<string, object?>
		{
			["module"] = requestedModuleName,
			["gameId"] = module.GameId,
			["profileId"] = context.ProfileId,
			["deviceId"] = context.DeviceId,
			["issues"] = issues
		});
	}

	public static ModuleExecutionResult CreateTaskResult(
		IGameAutomationModule module,
		string requestedModuleName,
		GameContext context,
		IGameTask task,
		GameTaskResult taskResult)
	{
		string payload = JsonSerializer.Serialize(new Dictionary<string, object?>
		{
			["module"] = requestedModuleName,
			["gameId"] = module.GameId,
			["task"] = task.TaskId,
			["status"] = taskResult.Status.ToString(),
			["message"] = taskResult.Message,
			["profileId"] = context.ProfileId,
			["deviceId"] = context.DeviceId
		});

		return taskResult.Status switch
		{
			GameTaskStatus.Success => ModuleExecutionResult.Success(payload),
			GameTaskStatus.Skipped => ModuleExecutionResult.Success(payload),
			GameTaskStatus.Retryable => ModuleExecutionResult.Failure(
				string.IsNullOrWhiteSpace(taskResult.Message)
					? $"Task '{task.TaskId}' requested retry."
					: taskResult.Message,
				payload),
			GameTaskStatus.Cancelled => ModuleExecutionResult.Failure(
				string.IsNullOrWhiteSpace(taskResult.Message)
					? $"Task '{task.TaskId}' was cancelled."
					: taskResult.Message,
				payload),
			_ => ModuleExecutionResult.Failure(
				string.IsNullOrWhiteSpace(taskResult.Message)
					? $"Task '{task.TaskId}' failed."
					: taskResult.Message,
				payload)
		};
	}

	public static Dictionary<string, object?> CreateHealthIssue(IGameHealthCheck check, GameHealthIssue issue, bool fixedIssue)
	{
		return new Dictionary<string, object?>
		{
			["checkId"] = check.CheckId,
			["severity"] = issue.Severity.ToString(),
			["title"] = issue.Title,
			["details"] = issue.Details,
			["canAutoFix"] = issue.CanAutoFix,
			["fixed"] = fixedIssue
		};
	}
}
