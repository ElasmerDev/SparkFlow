// -----------------------------------------------------------------------------
// File: IEmulatorRequirementGuard.cs
// Path: ./src/External/SparkFlow.External.Emulator/Abstractions/IEmulatorRequirementGuard.cs
// Summary:
//   Defines the IEmulatorRequirementGuard contract.
//
// Responsibilities:
//   - Describe the contract exposed by IEmulatorRequirementGuard
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Emulator.Abstractions;

public interface IEmulatorRequirementGuard
{
    EmulatorRequirementResult Validate();
}
