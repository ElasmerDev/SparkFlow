// -----------------------------------------------------------------------------
// File: RuntimeArgumentReader.cs
// Path: ./src/Agent/SparkFlow.Agent.Runtime/RuntimeArgumentReader.cs
// Summary:
//   Provides small helpers for reading runtime command arguments.
// -----------------------------------------------------------------------------
extern alias AgentContracts;

using System.Collections.Generic;
using AgentCommand = AgentContracts::SparkFlow.Agent.Contracts.AgentCommand;

namespace SparkFlow.Agent.Runtime;

internal static class RuntimeArgumentReader
{
	public static string? GetArgument(AgentCommand command, string key)
	{
		return GetArgument(command.Arguments, key);
	}

	public static string? GetArgument(IReadOnlyDictionary<string, string>? arguments, string key)
	{
		if (arguments is null)
		{
			return null;
		}

		return arguments.TryGetValue(key, out string? value)
			? value
			: null;
	}
}
