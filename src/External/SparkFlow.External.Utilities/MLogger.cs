// -----------------------------------------------------------------------------
// File: MLogger.cs
// Path: ./src/External/SparkFlow.External.Utilities/MLogger.cs
// Summary:
//   Provides the legacy SparkFlow logging facade over the shared Serilog backend.
//
// Responsibilities:
//   - Preserve the legacy MLogger API used across migrated code
//   - Forward all writes into the shared Serilog pipeline
//   - Raise in-memory log events for legacy live-log consumers
//
// Notes:
//   - This is now a compatibility bridge, not a standalone logging backend
// -----------------------------------------------------------------------------

using Serilog;
using SparkFlow.External.Utilities.Events;
using SparkFlow.External.Utilities.Logging;
using SparkFlow.External.Utilities.Models;
using SparkFlow.External.Utilities.Types;

namespace SparkFlow.External.Utilities;

public sealed class MLogger
{
    private static readonly Lazy<MLogger> InstanceLazy = new(() => new MLogger());
    private readonly object _sync = new();

    private bool _initialized;

    public static MLogger Instance => InstanceLazy.Value;

    public ILogger UiLog { get; private set; } = Serilog.Log.Logger;

    public ILogger ScriptLog { get; private set; } = Serilog.Log.Logger;

    public ILogger MainLog { get; private set; } = Serilog.Log.Logger;

    public bool UiDebugEnabled { get; set; }

    public event LoggedEventHandler? LogEvent;

    private MLogger()
    {
    }

    public void Init()
    {
        lock (_sync)
        {
            ConfigureFromCurrentLogger();
            _initialized = true;
        }
    }

    public void Log(LogChannel channel, LogLevel level, string message, int sessionId = 0)
        => Log(channel, level, message, sessionId, runId: null, profileId: null);

    public void Info(LogChannel channel, string message, int sessionId = 0)
        => Log(channel, LogLevel.INFO, message, sessionId);

    public void Warn(LogChannel channel, string message, int sessionId = 0)
        => Log(channel, LogLevel.WARNING, message, sessionId);

    public void Error(LogChannel channel, string message, int sessionId = 0)
        => Log(channel, LogLevel.ERROR, message, sessionId);

    public void Debug(LogChannel channel, string message, int sessionId = 0)
        => Log(channel, LogLevel.DEBUG, message, sessionId);

    public void UiDebug(string message, int sessionId = 0)
        => Log(LogChannel.UI, LogLevel.DEBUG, message, sessionId);

    public void Exception(LogChannel channel, Exception ex, string context = "", int sessionId = 0)
        => Exception(channel, ex, context, sessionId, runId: null, profileId: null);

    public void Log(
        LogComponent component,
        LogChannel channel,
        LogLevel level,
        string message,
        int sessionId = 0,
        string? runId = null,
        string? profileId = null)
    {
        if (channel == LogChannel.UI && level == LogLevel.DEBUG && !UiDebugEnabled)
        {
            return;
        }

        var entry = CreateEntry(component, channel, level, message, sessionId, runId, profileId);
        WriteEntry(entry);
    }

    public void Log(
        LogChannel channel,
        LogLevel level,
        string message,
        int sessionId,
        string? runId,
        string? profileId)
    {
        if (channel == LogChannel.UI && level == LogLevel.DEBUG && !UiDebugEnabled)
        {
            return;
        }

        var entry = CreateEntry(
            MapComponent(channel),
            channel,
            level,
            message,
            sessionId,
            runId,
            profileId);

        WriteEntry(entry);
    }

    public void Exception(
        LogComponent component,
        LogChannel channel,
        Exception ex,
        string context = "",
        int sessionId = 0,
        string? runId = null,
        string? profileId = null)
    {
        if (ex is null)
        {
            Log(component, channel, LogLevel.EXCEPTION, context, sessionId, runId, profileId);
            return;
        }

        var exceptionName = ex.GetType().Name;
        var exceptionMessage = ex.Message ?? string.Empty;
        var text = string.IsNullOrWhiteSpace(context)
            ? $"{exceptionName}: {exceptionMessage}"
            : $"{context} | {exceptionName}: {exceptionMessage}";

        var firstStackLine = TryReadFirstStackLine(ex);
        if (!string.IsNullOrWhiteSpace(firstStackLine))
        {
            text += $" | at {firstStackLine}";
        }

        var entry = CreateEntry(
            component,
            channel,
            LogLevel.EXCEPTION,
            text,
            sessionId,
            runId,
            profileId);

        var logger = BuildStructuredLogger(entry);
        logger.Error(ex, "{Message}", entry.Text);
        RaiseLogEvent(entry);
    }

    public void Exception(
        LogChannel channel,
        Exception ex,
        string context,
        int sessionId,
        string? runId,
        string? profileId)
        => Exception(MapComponent(channel), channel, ex, context, sessionId, runId, profileId);

    private void WriteEntry(LogEntry entry)
    {
        var logger = BuildStructuredLogger(entry);

        switch (entry.Level)
        {
            case LogLevel.DEBUG:
                logger.Debug("{Message}", entry.Text);
                break;
            case LogLevel.WARNING:
                logger.Warning("{Message}", entry.Text);
                break;
            case LogLevel.ERROR:
            case LogLevel.EXCEPTION:
                logger.Error("{Message}", entry.Text);
                break;
            default:
                logger.Information("{Message}", entry.Text);
                break;
        }

        RaiseLogEvent(entry);
    }

    private LogEntry CreateEntry(
        LogComponent component,
        LogChannel channel,
        LogLevel level,
        string? message,
        int sessionId,
        string? runId,
        string? profileId)
    {
        var entry = new LogEntry
        {
            Component = component,
            Channel = channel,
            Level = level,
            Text = message ?? string.Empty,
            SessionId = sessionId,
            RunId = runId?.Trim() ?? string.Empty,
            ProfileId = profileId?.Trim() ?? string.Empty,
            Source = component.ToString()
        };

        InjectContext(entry);
        return entry;
    }

    private void RaiseLogEvent(LogEntry entry)
        => LogEvent?.Invoke(this, new LogEventArgs(entry));

    private ILogger BuildStructuredLogger(LogEntry entry)
    {
        var rootLogger = GetRootLogger();

        return rootLogger
            .ForContext("Component", entry.Component.ToString())
            .ForContext("Channel", entry.Channel.ToString())
            .ForContext("Source", entry.Source ?? "Main")
            .ForContext("SessionId", entry.SessionId)
            .ForContext("RunId", entry.RunId ?? string.Empty)
            .ForContext("ProfileId", entry.ProfileId ?? string.Empty)
            .ForContext("AppLevel", entry.Level.ToString());
    }

    private ILogger GetRootLogger()
    {
        lock (_sync)
        {
            if (!_initialized)
            {
                ConfigureFromCurrentLogger();
                _initialized = true;
            }
            else
            {
                SyncWithGlobalLogger();
            }

            return MainLog;
        }
    }

    private void ConfigureFromCurrentLogger()
    {
        MainLog = ResolveRootLogger();
        UiLog = CreateContextLogger(MainLog, LogChannel.UI, LogComponent.Ui, "UI");
        ScriptLog = CreateContextLogger(MainLog, LogChannel.SCRIPT, LogComponent.Script, "Script");
    }

    private void SyncWithGlobalLogger()
    {
        var globalLogger = Serilog.Log.Logger;
        if (IsSilentLogger(globalLogger) || ReferenceEquals(MainLog, globalLogger))
        {
            return;
        }

        ConfigureFromCurrentLogger();
    }

    private static ILogger ResolveRootLogger()
    {
        if (!IsSilentLogger(Serilog.Log.Logger))
        {
            return Serilog.Log.Logger;
        }

        var fallbackLogger = CreateFallbackLogger();
        Serilog.Log.Logger = fallbackLogger;
        return fallbackLogger;
    }

    private static ILogger CreateContextLogger(
        ILogger rootLogger,
        LogChannel channel,
        LogComponent component,
        string source)
    {
        return rootLogger
            .ForContext("Channel", channel.ToString())
            .ForContext("Component", component.ToString())
            .ForContext("Source", source)
            .ForContext("AppLevel", LogLevel.INFO.ToString());
    }

    private static ILogger CreateFallbackLogger()
    {
        var logDirectory = Path.Combine(AppContext.BaseDirectory, "logs");
        Directory.CreateDirectory(logDirectory);

        return new LoggerConfiguration()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "SparkFlow")
            .Enrich.WithProperty("Environment", "Fallback")
            .Enrich.WithProperty("MachineName", Environment.MachineName)
            .WriteTo.Console()
            .WriteTo.Debug()
            .WriteTo.File(
                Path.Combine(logDirectory, "SparkFlow.Fallback-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                shared: true)
            .CreateLogger();
    }

    private static bool IsSilentLogger(ILogger logger)
        => logger.GetType().Name.Contains("Silent", StringComparison.OrdinalIgnoreCase);

    private static string? TryReadFirstStackLine(Exception ex)
    {
        if (string.IsNullOrWhiteSpace(ex.StackTrace))
        {
            return null;
        }

        var lines = ex.StackTrace.Split(
            ['\r', '\n'],
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return lines.Length > 0 ? lines[0] : null;
    }

    private static void InjectContext(LogEntry entry)
    {
        var context = LogContext.Current;
        if (context is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(entry.RunId) && !string.IsNullOrWhiteSpace(context.RunId))
        {
            entry.RunId = context.RunId.Trim();
        }

        if (string.IsNullOrWhiteSpace(entry.ProfileId) && !string.IsNullOrWhiteSpace(context.ProfileId))
        {
            entry.ProfileId = context.ProfileId.Trim();
        }
    }

    private static LogComponent MapComponent(LogChannel channel)
        => channel switch
        {
            LogChannel.SYSTEM => LogComponent.System,
            LogChannel.NETWORK => LogComponent.Network,
            LogChannel.NOTIFICATION => LogComponent.Notification,
            LogChannel.UI => LogComponent.Ui,
            LogChannel.SCRIPT => LogComponent.Script,
            LogChannel.HINT => LogComponent.Hint,
            LogChannel.GAME => LogComponent.Game,
            _ => LogComponent.Unknown
        };

    public delegate void LoggedEventHandler(object sender, LogEventArgs e);
}
