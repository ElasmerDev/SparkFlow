using GameModules.WarAndOrder.Ports;
using SparkFlow.External.Adb.Abstractions;
using SparkFlow.External.Emulator.Abstractions;

namespace SparkFlow.Agent.Infrastructure.WarAndOrder;

public sealed class LdPlayerEmulatorController : IEmulatorController
{
    private readonly IAdbClient _adbClient;
    private readonly IEmulator _emulator;

    public LdPlayerEmulatorController(IEmulator emulator, IAdbClient adbClient)
    {
        _emulator = emulator ?? throw new ArgumentNullException(nameof(emulator));
        _adbClient = adbClient ?? throw new ArgumentNullException(nameof(adbClient));
    }

    public async Task<bool> EnsureInstanceRunningAsync(string emulatorInstanceId, CancellationToken ct)
    {
        var instance = FindInstance(emulatorInstanceId);
        if (instance is null)
        {
            return false;
        }

        if (instance.State != EmulatorState.Running)
        {
            instance.Start();
            await instance.WaitUntilOnlineAsync(ct).ConfigureAwait(false);
        }

        if (TryBuildSerial(instance) is { } serial)
        {
            await TryConnectAsync(serial, ct).ConfigureAwait(false);
        }

        return true;
    }

    public async Task<string> ResolveDeviceIdAsync(string emulatorInstanceId, CancellationToken ct)
    {
        var instance = FindInstance(emulatorInstanceId);
        if (instance is not null && TryBuildSerial(instance) is { } serial)
        {
            await TryConnectAsync(serial, ct).ConfigureAwait(false);
            return serial;
        }

        var connectedDevices = await _adbClient.DevicesAsync(ct: ct).ConfigureAwait(false);
        var readyDevices = connectedDevices
            .Where(static device => string.Equals(device.State, "device", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (readyDevices.Length == 1)
        {
            return readyDevices[0].Serial;
        }

        throw new InvalidOperationException(
            $"Could not resolve a device id for emulator instance '{emulatorInstanceId}'.");
    }

    private IEmulatorInstance? FindInstance(string emulatorInstanceId)
    {
        if (string.IsNullOrWhiteSpace(emulatorInstanceId))
        {
            return null;
        }

        return _emulator.TryGetInstance(emulatorInstanceId)
            ?? _emulator.ScanInstances().FirstOrDefault(instance =>
                string.Equals(instance.InstanceId, emulatorInstanceId, StringComparison.OrdinalIgnoreCase));
    }

    private static string? TryBuildSerial(IEmulatorInstance instance)
    {
        return instance.AdbPort is int port && port > 0
            ? $"127.0.0.1:{port}"
            : null;
    }

    private async Task TryConnectAsync(string serial, CancellationToken ct)
    {
        try
        {
            await _adbClient.StartServerAsync(ct: ct).ConfigureAwait(false);
        }
        catch
        {
        }

        try
        {
            await _adbClient.RunRawAsync($"connect {serial}", 5000, ct).ConfigureAwait(false);
        }
        catch
        {
        }
    }
}
