// -----------------------------------------------------------------------------
// File: IEmulator.cs
// Path: ./src/External/SparkFlow.External.Emulator/Abstractions/IEmulator.cs
// Summary:
//   Defines the IEmulator contract.
//
// Responsibilities:
//   - Describe the contract exposed by IEmulator
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Emulator.Abstractions;

public interface IEmulator
{
    bool IsInstalled { get; }

    IReadOnlyList<IEmulatorInstance> ScanInstances();

    IEmulatorInstance CreateInstanceFromTemplate(
        string templateInstanceId,
        string newName);

    IEmulatorInstance? TryGetInstance(string instanceId);
}
