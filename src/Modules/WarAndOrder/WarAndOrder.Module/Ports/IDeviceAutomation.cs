// -----------------------------------------------------------------------------
// File: IDeviceAutomation.cs
// Path: ./src/Modules/WarAndOrder/WarAndOrder.Module/Ports/IDeviceAutomation.cs
// Summary:
//   Defines the IDeviceAutomation contract.
//
// Responsibilities:
//   - Describe the contract exposed by IDeviceAutomation
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Drawing;

namespace GameModules.WarAndOrder.Ports;

public interface IDeviceAutomation
{
    Task<bool> IsPackageInstalledAsync(string deviceId, string packageName, CancellationToken ct);

    Task LaunchActivityAsync(string deviceId, string activity, CancellationToken ct);

    Task LaunchPackageAsync(string deviceId, string packageName, CancellationToken ct);

    Task ForceStopAsync(string deviceId, string packageName, CancellationToken ct);

    Task<byte[]> ScreenshotAsync(string deviceId, CancellationToken ct);

    Task TapAsync(string deviceId, int x, int y, CancellationToken ct);

    Task WaitForDeviceReadyAsync(string deviceId, CancellationToken ct);

    /// <summary>
    /// Checks whether a process (by package name) is currently running.
    /// Foreground/background does not matter.
    /// </summary>
    Task<bool> IsProcessRunningAsync(string deviceId, string packageName, CancellationToken ct);
}