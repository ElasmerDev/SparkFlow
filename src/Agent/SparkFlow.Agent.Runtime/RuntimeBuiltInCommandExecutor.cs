// -----------------------------------------------------------------------------
// File: RuntimeBuiltInCommandExecutor.cs
// Path: ./src/Agent/SparkFlow.Agent.Runtime/RuntimeBuiltInCommandExecutor.cs
// Summary:
//   Executes built-in SparkFlow runtime commands that do not target modules.
// -----------------------------------------------------------------------------
extern alias AgentContracts;

using System;
using System.Collections.Generic;
using System.Text.Json;
using AgentCommand = AgentContracts::SparkFlow.Agent.Contracts.AgentCommand;
using AgentExecutionResult = AgentContracts::SparkFlow.Agent.Contracts.AgentExecutionResult;

namespace SparkFlow.Agent.Runtime;

internal sealed class RuntimeBuiltInCommandExecutor
{
	private const string SelfTestCommand = "sparkflow.self-test";
	private const string EchoCommand = "sparkflow.echo";

	public bool TryExecute(AgentCommand command, out AgentExecutionResult? result)
	{
		ArgumentNullException.ThrowIfNull(command);

		string normalizedCommandName = command.Name.Trim();
		if (normalizedCommandName.Equals(SelfTestCommand, StringComparison.OrdinalIgnoreCase))
		{
			result = ExecuteSelfTest(command);
			return true;
		}

		if (normalizedCommandName.Equals(EchoCommand, StringComparison.OrdinalIgnoreCase))
		{
			result = ExecuteEcho(command);
			return true;
		}

		result = null;
		return false;
	}

	private static AgentExecutionResult ExecuteSelfTest(AgentCommand command)
	{
		Dictionary<string, string?> payload = new Dictionary<string, string?>
		{
			["command"] = command.Name,
			["result"] = "ok",
			["message"] = RuntimeArgumentReader.GetArgument(command, "message") ?? "SparkFlow self-test completed.",
			["hostName"] = RuntimeArgumentReader.GetArgument(command, "hostName"),
			["installationId"] = RuntimeArgumentReader.GetArgument(command, "installationId")
		};

		return AgentExecutionResult.Succeeded(JsonSerializer.Serialize(payload));
	}

	private static AgentExecutionResult ExecuteEcho(AgentCommand command)
	{
		Dictionary<string, string?> payload = new Dictionary<string, string?>
		{
			["command"] = command.Name,
			["echo"] = RuntimeArgumentReader.GetArgument(command, "message") ?? string.Empty
		};

		return AgentExecutionResult.Succeeded(JsonSerializer.Serialize(payload));
	}
}
