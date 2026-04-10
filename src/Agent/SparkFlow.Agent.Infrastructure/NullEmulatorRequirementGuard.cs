/* ============================================================================
 * SparkFlow File Header
 * File: SparkFlow/SparkFlow.UI/Services/Emulator/NullEmulatorRequirementGuard.cs
 * Purpose: UI fallback: NullEmulatorRequirementGuard.
 * Notes:
 *  - Guarantees DI never fails.
 *  - Allows UI to load even when EmulatorLib is not ready.
 * ============================================================================ */

using SparkFlow.External.Emulator.Abstractions;

namespace SparkFlow.Agent.Infrastructure;

public sealed class NullEmulatorRequirementGuard : IEmulatorRequirementGuard
{
    public EmulatorRequirementResult Validate()
        => EmulatorRequirementResult.Ok();
}
