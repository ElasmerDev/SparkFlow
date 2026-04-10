// -----------------------------------------------------------------------------
// File: FakeDeviceAutomation.cs
// Path: ./src/Modules/WarAndOrder/WarAndOrder.Module/Ports/Fakes/FakeDeviceAutomation.cs
// Summary:
//   Implements the FakeDeviceAutomation component.
//
// Responsibilities:
//   - Provide the implementation for FakeDeviceAutomation
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using GameModules.WarAndOrder.Ports;

namespace GameModules.WarAndOrder.Ports.Fakes;

public sealed class FakeDeviceAutomation : IDeviceAutomation
{
    public Task<bool> IsPackageInstalledAsync(string deviceId, string packageName, CancellationToken ct)
        => Task.FromResult(true);

    public Task LaunchActivityAsync(string deviceId, string activity, CancellationToken ct)
        => Task.CompletedTask;

    public Task LaunchPackageAsync(string deviceId, string packageName, CancellationToken ct)
        => Task.CompletedTask;

    public Task ForceStopAsync(string deviceId, string packageName, CancellationToken ct)
        => Task.CompletedTask;

    public Task<byte[]> ScreenshotAsync(string deviceId, CancellationToken ct)
        => Task.FromResult(Array.Empty<byte>());

    public Task TapAsync(string deviceId, int x, int y, CancellationToken ct)
        => Task.CompletedTask;

    public Task WaitForDeviceReadyAsync(string deviceId, CancellationToken ct)
        => Task.CompletedTask;

    public Task<bool> IsProcessRunningAsync(string deviceId, string packageName, CancellationToken ct)
        => Task.FromResult(false); // Fake always says "not running"
}