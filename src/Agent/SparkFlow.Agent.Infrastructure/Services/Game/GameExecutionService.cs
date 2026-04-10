using GameContracts.Abstractions;
using GameContracts.Common;
using GameContracts.Tasks;
using GameModules.WarAndOrder.Ports;
using SparkFlow.External.Utilities;
using SparkFlow.External.Utilities.Types;

namespace SparkFlow.Agent.Infrastructure.Services.Game;

public sealed class GameExecutionService
{
    private readonly IEmulatorController _emulator;
    private readonly MLogger _log;

    public GameExecutionService(
        IEmulatorController emulator,
        MLogger logger)
    {
        _emulator = emulator ?? throw new ArgumentNullException(nameof(emulator));
        _log = logger;
    }

    public async Task<GameStartupResult> RunAsync(
        IGameModule module,
        string emulatorInstanceId,
        int sessionId,
        string runId,
        CancellationToken ct)
    {
        if (module is null) throw new ArgumentNullException(nameof(module));
        if (string.IsNullOrWhiteSpace(emulatorInstanceId))
            throw new ArgumentException("Instance id is required.", nameof(emulatorInstanceId));
        if (string.IsNullOrWhiteSpace(runId))
            throw new ArgumentException("Run id is required.", nameof(runId));

        string? deviceId = null;

        try
        {
            _log.Log(
                LogComponent.Game,
                LogChannel.GAME,
                LogLevel.INFO,
                $"[GameExecution] Start | Game={module.GameId} | Instance={emulatorInstanceId}",
                sessionId,
                runId,
                emulatorInstanceId);

            // 1) Ensure emulator running
            var started = await _emulator.EnsureInstanceRunningAsync(emulatorInstanceId, ct)
                .ConfigureAwait(false);

            if (!started)
            {
                return new GameStartupResult(
                    Success: false,
                    Stage: "ensure_emulator_running",
                    InstanceId: emulatorInstanceId,
                    Error: "Failed to start emulator instance.");
            }

            // 2) Resolve device id (ADB serial)
            deviceId = await _emulator.ResolveDeviceIdAsync(emulatorInstanceId, ct)
                .ConfigureAwait(false);

            var gameCtx = new GameContext
            {
                ProfileId = emulatorInstanceId,
                DeviceId = deviceId
            };

            _log.Log(
                LogComponent.Game,
                LogChannel.GAME,
                LogLevel.INFO,
                $"[GameExecution] Device resolved | Device={deviceId}",
                sessionId,
                runId,
                emulatorInstanceId);

            // 3) Detect install
            var isInstalled = await module.Detector.IsInstalledAsync(gameCtx, ct)
                .ConfigureAwait(false);

            if (!isInstalled)
            {
                return new GameStartupResult(
                    Success: false,
                    Stage: "validate_install",
                    InstanceId: emulatorInstanceId,
                    DeviceId: deviceId,
                    Error: $"Game '{module.GameId}' is not installed.");
            }

            // 4) Launch game
            await module.Lifecycle.LaunchAsync(gameCtx, ct).ConfigureAwait(false);

            // 5) Wait until ready
            await module.Lifecycle.WaitUntilReadyAsync(gameCtx, ct).ConfigureAwait(false);

            // 6) Verify ready
            var ready = await module.Detector.IsMainScreenReadyAsync(gameCtx, ct)
                .ConfigureAwait(false);

            if (!ready)
            {
                return new GameStartupResult(
                    Success: false,
                    Stage: "verify_ready",
                    InstanceId: emulatorInstanceId,
                    DeviceId: deviceId,
                    Error: "Game process started, but ready state was not confirmed.");
            }

            // 7) Execute tasks sequentially
            foreach (var task in module.Tasks ?? Enumerable.Empty<IGameTask>())
            {
                ct.ThrowIfCancellationRequested();

                _log.Log(
                    LogComponent.Game,
                    LogChannel.GAME,
                    LogLevel.INFO,
                    $"[Task] Start | {task.TaskId}",
                    sessionId,
                    runId,
                    emulatorInstanceId);

                GameTaskResult result;

                try
                {
                    result = await task.ExecuteAsync(gameCtx, ct).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _log.Exception(
                        LogComponent.Game,
                        LogChannel.GAME,
                        ex,
                        $"[Task] Exception | {task.TaskId}",
                        sessionId,
                        runId,
                        emulatorInstanceId);

                    continue;
                }

                var msg = result.Message ?? string.Empty;

                if (result.Status == GameTaskStatus.Success)
                {
                    _log.Log(
                        LogComponent.Game,
                        LogChannel.GAME,
                        LogLevel.INFO,
                        $"[Task] Success | {task.TaskId} | {msg}",
                        sessionId,
                        runId,
                        emulatorInstanceId);
                }
                else
                {
                    _log.Log(
                        LogComponent.Game,
                        LogChannel.GAME,
                        LogLevel.WARNING,
                        $"[Task] Failed | {task.TaskId} | {msg}",
                        sessionId,
                        runId,
                        emulatorInstanceId);
                }
            }

            _log.Log(
                LogComponent.Game,
                LogChannel.GAME,
                LogLevel.INFO,
                $"[GameExecution] Done | Game={module.GameId} | Device={deviceId}",
                sessionId,
                runId,
                emulatorInstanceId);

            return new GameStartupResult(
                Success: true,
                Stage: "done",
                InstanceId: emulatorInstanceId,
                DeviceId: deviceId);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _log.Exception(
                LogComponent.Game,
                LogChannel.GAME,
                ex,
                "[GameExecution] Fatal exception",
                sessionId,
                runId,
                emulatorInstanceId);

            return new GameStartupResult(
                Success: false,
                Stage: "exception",
                InstanceId: emulatorInstanceId,
                DeviceId: deviceId,
                Error: ex.Message);
        }
    }
}