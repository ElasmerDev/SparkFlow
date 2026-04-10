using GameModules.WarAndOrder.Ports;
using SparkFlow.External.Adb.Abstractions;

namespace SparkFlow.Agent.Infrastructure.WarAndOrder;

public sealed class AdbDeviceAutomation : IDeviceAutomation
{
    private readonly IAdbClient _adbClient;

    public AdbDeviceAutomation(IAdbClient adbClient)
    {
        _adbClient = adbClient ?? throw new ArgumentNullException(nameof(adbClient));
    }

    public async Task<bool> IsPackageInstalledAsync(string deviceId, string packageName, CancellationToken ct)
    {
        var result = await _adbClient.ShellAsync(
            deviceId,
            $"pm list packages {packageName}",
            ct: ct).ConfigureAwait(false);

        return result.Contains(packageName, StringComparison.OrdinalIgnoreCase);
    }

    public Task LaunchActivityAsync(string deviceId, string activity, CancellationToken ct)
        => _adbClient.StartActivityAsync(deviceId, activity, ct: ct);

    public Task LaunchPackageAsync(string deviceId, string packageName, CancellationToken ct)
        => _adbClient.StartPackageMonkeyAsync(deviceId, packageName, ct: ct);

    public Task ForceStopAsync(string deviceId, string packageName, CancellationToken ct)
        => _adbClient.ForceStopPackageAsync(deviceId, packageName, ct: ct);

    public Task<byte[]> ScreenshotAsync(string deviceId, CancellationToken ct)
        => _adbClient.ScreenshotPngAsync(deviceId, ct: ct);

    public async Task TapAsync(string deviceId, int x, int y, CancellationToken ct)
    {
        await _adbClient.ShellAsync(deviceId, $"input tap {x} {y}", ct: ct).ConfigureAwait(false);
    }

    public Task WaitForDeviceReadyAsync(string deviceId, CancellationToken ct)
        => _adbClient.WaitForDeviceReadyAsync(deviceId, ct);

    public Task<bool> IsProcessRunningAsync(string deviceId, string packageName, CancellationToken ct)
        => _adbClient.IsPackageRunningAsync(deviceId, packageName, ct: ct);
}
