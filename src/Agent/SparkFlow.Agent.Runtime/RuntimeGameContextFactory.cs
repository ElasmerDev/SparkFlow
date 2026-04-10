// -----------------------------------------------------------------------------
// File: RuntimeGameContextFactory.cs
// Path: ./src/Agent/SparkFlow.Agent.Runtime/RuntimeGameContextFactory.cs
// Summary:
//   Builds typed game contexts from runtime command arguments.
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using GameContracts.Common;
using SparkFlow.GameContracts;

namespace SparkFlow.Agent.Runtime;

internal static class RuntimeGameContextFactory
{
	public static GameContext Create(IGameAutomationModule module, IReadOnlyDictionary<string, string>? arguments)
	{
		return new GameContext
		{
			GameId = module.GameId,
			ProfileId = RuntimeArgumentReader.GetArgument(arguments, "profileId")
				?? RuntimeArgumentReader.GetArgument(arguments, "profile")
				?? RuntimeArgumentReader.GetArgument(arguments, "farmId")
				?? "default",
			DeviceId = RuntimeArgumentReader.GetArgument(arguments, "deviceId")
				?? RuntimeArgumentReader.GetArgument(arguments, "adbSerial")
				?? RuntimeArgumentReader.GetArgument(arguments, "device")
		};
	}
}
