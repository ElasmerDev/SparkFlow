// -----------------------------------------------------------------------------
// File: SparkFlowLogStoreSink.cs
// Path: ./src/Shared/SparkFlow.Shared.Logging/Sinks/SparkFlowLogStoreSink.cs
// Summary:
//   Captures shared Serilog events into the SparkFlow in-memory log store.
//
// Responsibilities:
//   - Convert Serilog events into normalized SparkFlow log records
//   - Preserve structured properties needed by UI log filtering
//   - Feed the shared in-memory log store used by client tooling
//
// Notes:
//   - This sink complements file/console sinks and is not a replacement for them
// -----------------------------------------------------------------------------
using System.Globalization;
using Serilog.Core;
using Serilog.Events;
using SparkFlow.Shared.Logging.Constants;
using SparkFlow.Shared.Logging.Models;
using SparkFlow.Shared.Logging.Services;

namespace SparkFlow.Shared.Logging.Sinks;

internal sealed class SparkFlowLogStoreSink : ILogEventSink
{
    private readonly SparkFlowLogStore _logStore;

    public SparkFlowLogStoreSink(SparkFlowLogStore logStore)
    {
        _logStore = logStore ?? throw new ArgumentNullException(nameof(logStore));
    }

    public void Emit(LogEvent logEvent)
    {
        if (logEvent is null)
        {
            return;
        }

        _logStore.Append(new SparkFlowLogEntry
        {
            Timestamp = logEvent.Timestamp,
            Application = ReadString(logEvent, LogPropertyNames.Application),
            Environment = ReadString(logEvent, LogPropertyNames.Environment),
            Instance = ReadString(logEvent, LogPropertyNames.Instance),
            Component = ReadString(logEvent, LogPropertyNames.Component, "System"),
            Channel = ReadString(logEvent, LogPropertyNames.Channel, "SYSTEM"),
            Source = ReadString(logEvent, LogPropertyNames.Source, "Main"),
            Level = ReadLevel(logEvent),
            Message = logEvent.RenderMessage(CultureInfo.InvariantCulture),
            RunId = ReadString(logEvent, LogPropertyNames.RunId),
            ProfileId = ReadString(logEvent, LogPropertyNames.ProfileId),
            CorrelationId = ReadString(logEvent, LogPropertyNames.CorrelationId),
            SessionId = ReadInt32(logEvent, LogPropertyNames.SessionId),
            Exception = logEvent.Exception?.ToString() ?? string.Empty
        });
    }

    private static string ReadLevel(LogEvent logEvent)
    {
        var appLevel = ReadString(logEvent, LogPropertyNames.AppLevel);
        return string.IsNullOrWhiteSpace(appLevel)
            ? logEvent.Level.ToString()
            : appLevel;
    }

    private static string ReadString(LogEvent logEvent, string propertyName, string defaultValue = "")
    {
        if (!logEvent.Properties.TryGetValue(propertyName, out var value))
        {
            return defaultValue;
        }

        return value switch
        {
            ScalarValue { Value: string stringValue } => stringValue,
            ScalarValue { Value: null } => defaultValue,
            ScalarValue scalarValue => Convert.ToString(scalarValue.Value, CultureInfo.InvariantCulture) ?? defaultValue,
            _ => value.ToString().Trim('"')
        };
    }

    private static int ReadInt32(LogEvent logEvent, string propertyName)
    {
        if (!logEvent.Properties.TryGetValue(propertyName, out var value))
        {
            return 0;
        }

        return value switch
        {
            ScalarValue { Value: int intValue } => intValue,
            ScalarValue { Value: long longValue } => unchecked((int)longValue),
            ScalarValue { Value: short shortValue } => shortValue,
            ScalarValue { Value: byte byteValue } => byteValue,
            ScalarValue scalarValue when int.TryParse(
                Convert.ToString(scalarValue.Value, CultureInfo.InvariantCulture),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var parsedValue) => parsedValue,
            _ => 0
        };
    }
}
