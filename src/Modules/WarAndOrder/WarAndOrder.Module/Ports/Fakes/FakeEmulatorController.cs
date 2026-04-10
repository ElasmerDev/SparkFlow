// -----------------------------------------------------------------------------
// File: FakeEmulatorController.cs
// Path: ./src/Modules/WarAndOrder/WarAndOrder.Module/Ports/Fakes/FakeEmulatorController.cs
// Summary:
//   Implements the FakeEmulatorController component.
//
// Responsibilities:
//   - Provide the implementation for FakeEmulatorController
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace GameModules.WarAndOrder.Ports.Fakes;

/// <summary>
/// Minimal fake for emulator controller. Useful for tests.
/// </summary>
public sealed class FakeEmulatorController : IEmulatorController
{
    public Task<bool> EnsureInstanceRunningAsync(string emulatorInstanceId, CancellationToken ct)
        => Task.FromResult(true);

    public Task<string> ResolveDeviceIdAsync(string emulatorInstanceId, CancellationToken ct)
        => Task.FromResult("fake-device-1");
}