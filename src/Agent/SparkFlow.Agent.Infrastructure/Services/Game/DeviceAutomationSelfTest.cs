using GameModules.WarAndOrder.Ports;
using SparkFlow.External.Adb.Abstractions;
using SparkFlow.External.Utilities;
using SparkFlow.External.Utilities.Types;

namespace SparkFlow.Agent.Infrastructure.Services.Game;

public sealed class DeviceAutomationSelfTest
{
    private readonly IAdbClient _adb;
    private readonly IDeviceAutomation _auto;
    private readonly MLogger _log;

    public DeviceAutomationSelfTest(IAdbClient adb, IDeviceAutomation auto, MLogger logger)
    {
        _adb = adb;
        _auto = auto;
        _log = logger ?? MLogger.Instance;
    }

    public async Task RunAsync(string? deviceId, CancellationToken ct)
    {
        _log.Info(LogChannel.SYSTEM, "[SelfTest] Starting DeviceAutomation self-test...");

        if (string.IsNullOrWhiteSpace(deviceId))
            throw new NotSupportedException("Please pass deviceId explicitly for now.");

        deviceId = deviceId.Trim();

        await _auto.WaitForDeviceReadyAsync(deviceId, ct);
        _log.Info(LogChannel.SYSTEM, $"[SelfTest] Device ready: {deviceId}");

        var png = await _auto.ScreenshotAsync(deviceId, ct);

        if (png.Length > 0)
        {
            var outDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                "SparkFlow_SelfTest");

            Directory.CreateDirectory(outDir);

            var path = Path.Combine(outDir, $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            await File.WriteAllBytesAsync(path, png, ct);

            _log.Info(LogChannel.SYSTEM, $"[SelfTest] Screenshot saved: {path}");
        }

        await _auto.TapAsync(deviceId, 540, 960, ct);
        _log.Info(LogChannel.SYSTEM, "[SelfTest] Tap executed at (540, 960)");

        var pkg = "com.camelgames.wo";
        var installed = await _auto.IsPackageInstalledAsync(deviceId, pkg, ct);

        if (installed)
        {
            await _auto.LaunchActivityAsync(deviceId, "com.camelgames.wo/com.camelgames.wo.MainActivity", ct);
            _log.Info(LogChannel.SYSTEM, "[SelfTest] WarAndOrder launch command sent ✅");
        }

        _log.Info(LogChannel.SYSTEM, "[SelfTest] Done ✅");
    }
}