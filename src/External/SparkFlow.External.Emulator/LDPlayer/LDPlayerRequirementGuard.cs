// -----------------------------------------------------------------------------
// File: LDPlayerRequirementGuard.cs
// Path: ./src/External/SparkFlow.External.Emulator/LDPlayer/LDPlayerRequirementGuard.cs
// Summary:
//   Implements the LDPlayerRequirementGuard component.
//
// Responsibilities:
//   - Provide the implementation for LDPlayerRequirementGuard
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using System.Runtime.Versioning;
using SparkFlow.External.Emulator.Abstractions;

namespace SparkFlow.External.Emulator.LDPlayer;

[SupportedOSPlatform("windows")]
public sealed class LDPlayerRequirementGuard : IEmulatorRequirementGuard
{
    public EmulatorRequirementResult Validate()
    {
        var path = LDPlayerDiscovery.DetectConsoleExe();
        if (path is null)
        {
            return EmulatorRequirementResult.Blocked(
                "LDPlayer Required",
                "LDPlayer is required to run SparkFlow.",
                "Install LDPlayer 9",
                "Ensure dnconsole.exe exists",
                "Restart SparkFlow");
        }

        return EmulatorRequirementResult.Ok();
    }
}
