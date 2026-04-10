using GameModules.WarAndOrder.Ports;
using SparkFlow.Agent.Contracts;
using SparkFlow.External.Emulator.Abstractions;

namespace SparkFlow.Agent.Infrastructure.Services.Game.Ports;

public sealed class LdPlayerEmulatorController : IEmulatorController
{
    private readonly IEmulator _emulator;
    private readonly IDeviceSessionFactory _sessions;

    public LdPlayerEmulatorController(
        IEmulator emulator,
        IDeviceSessionFactory sessions)
    {
        _emulator = emulator ?? throw new ArgumentNullException(nameof(emulator));
        _sessions = sessions ?? throw new ArgumentNullException(nameof(sessions));
    }

    public async Task<bool> EnsureInstanceRunningAsync(string emulatorInstanceId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(emulatorInstanceId))
            throw new ArgumentException("Instance id is required.", nameof(emulatorInstanceId));

        var instance = GetInstance(emulatorInstanceId);

        EnableAdbIfPossible(instance);

        if (instance.State != EmulatorState.Running)
            instance.Start();

        var deadline = DateTime.UtcNow.AddMinutes(2);

        while (DateTime.UtcNow < deadline)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                var serial = await ResolveDeviceIdAsync(emulatorInstanceId, ct).ConfigureAwait(false);
                if (!string.IsNullOrWhiteSpace(serial))
                    return true;
            }
            catch
            {
                // keep retrying until timeout
            }

            await Task.Delay(1000, ct).ConfigureAwait(false);
        }

        return false;
    }

    public async Task<string> ResolveDeviceIdAsync(string emulatorInstanceId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(emulatorInstanceId))
            throw new ArgumentException("Instance id is required.", nameof(emulatorInstanceId));

        var instance = GetInstance(emulatorInstanceId);

        if (instance is not IAdbPortProvider portProvider || portProvider.AdbPort is null)
            throw new InvalidOperationException($"No ADB port found for instance '{emulatorInstanceId}'.");

        var serial = $"127.0.0.1:{portProvider.AdbPort.Value}";

        // Validate that we can actually open a session and the device is ready
        await using var dev = await _sessions.OpenSessionAsync(serial, ct).ConfigureAwait(false);
        await dev.WaitUntilReadyAsync(ct).ConfigureAwait(false);

        return serial;
    }

    private IEmulatorInstance GetInstance(string emulatorInstanceId)
    {
        var instance = _emulator.TryGetInstance(emulatorInstanceId);

        if (instance is not null)
            return instance;

        _ = _emulator.ScanInstances();

        instance = _emulator.TryGetInstance(emulatorInstanceId);

        if (instance is null)
            throw new InvalidOperationException($"Emulator instance '{emulatorInstanceId}' was not found.");

        return instance;
    }

    private static void EnableAdbIfPossible(IEmulatorInstance instance)
    {
        // LDPlayer concrete type has EnableAdb(), but the interface may not expose it.
        var method = instance.GetType().GetMethod("EnableAdb");
        method?.Invoke(instance, null);
    }
}