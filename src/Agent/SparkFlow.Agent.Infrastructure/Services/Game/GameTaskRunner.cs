/* ============================================================================
 * SparkFlow File Header
 * File: Infrastructure/Game/GameTaskRunner.cs
 * ============================================================================ */

using GameContracts.Common;
using GameContracts.Tasks;
using SparkFlow.External.Utilities;
using SparkFlow.External.Utilities.Types;

namespace SparkFlow.Agent.Infrastructure.Services.Game;

public sealed class GameTaskRunner
{
    private readonly MLogger _log;

    public GameTaskRunner(MLogger log)
    {
        _log = log ?? MLogger.Instance;
    }

    public async Task RunAsync(
        IEnumerable<IGameTask> tasks,
        GameContext context,
        int sessionId,
        string runId,
        string instanceId,
        CancellationToken ct)
    {
        foreach (var task in tasks ?? Enumerable.Empty<IGameTask>())
        {
            ct.ThrowIfCancellationRequested();

            _log.Log(
                LogComponent.Game,
                LogChannel.GAME,
                LogLevel.INFO,
                $"[Task] Start | {task.TaskId}",
                sessionId,
                runId,
                instanceId);

            int attempts = 0;
            const int maxRetries = 2;

            while (true)
            {
                attempts++;

                GameTaskResult? result = null;

                try
                {
                    result = await task.ExecuteAsync(context, ct).ConfigureAwait(false);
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
                        instanceId);

                    result = GameTaskResult.Retry("Unhandled exception");
                }

                var msg = result?.Message ?? string.Empty;

                switch (result?.Status)
                {
                    case GameTaskStatus.Success:
                        _log.Log(
                            LogComponent.Game,
                            LogChannel.GAME,
                            LogLevel.INFO,
                            $"[Task] Success | {task.TaskId} | {msg}",
                            sessionId,
                            runId,
                            instanceId);
                        break;

                    case GameTaskStatus.Retryable:
                        if (attempts <= maxRetries)
                        {
                            _log.Log(
                                LogComponent.Game,
                                LogChannel.GAME,
                                LogLevel.WARNING,
                                $"[Task] Retry {attempts} | {task.TaskId}",
                                sessionId,
                                runId,
                                instanceId);

                            await Task.Delay(1000, ct);
                            continue;
                        }

                        goto case GameTaskStatus.Failed;

                    case GameTaskStatus.Failed:
                        _log.Log(
                            LogComponent.Game,
                            LogChannel.GAME,
                            LogLevel.ERROR,
                            $"[Task] Failed | {task.TaskId} | {msg}",
                            sessionId,
                            runId,
                            instanceId);

                        return; // 🔥 stop execution بالكامل

                    case GameTaskStatus.Cancelled:
                        return;

                    case GameTaskStatus.Skipped:
                        _log.Log(
                            LogComponent.Game,
                            LogChannel.GAME,
                            LogLevel.INFO,
                            $"[Task] Skipped | {task.TaskId}",
                            sessionId,
                            runId,
                            instanceId);
                        break;
                }

                break;
            }
        }
    }
}