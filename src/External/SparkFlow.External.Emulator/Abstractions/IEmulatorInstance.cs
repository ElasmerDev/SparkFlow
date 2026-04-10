// -----------------------------------------------------------------------------
// File: IEmulatorInstance.cs
// Path: ./src/External/SparkFlow.External.Emulator/Abstractions/IEmulatorInstance.cs
// Summary:
//   Defines the IEmulatorInstance contract.
//
// Responsibilities:
//   - Describe the contract exposed by IEmulatorInstance
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Emulator.Abstractions;

public interface IEmulatorInstance : IAdbPortProvider
{
    string InstanceId { get; }
    string Name { get; }

    EmulatorState State { get; }

    void Start();
    void Stop();

    Task WaitUntilOnlineAsync(CancellationToken ct);
}
