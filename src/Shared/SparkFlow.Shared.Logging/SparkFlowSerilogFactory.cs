// -----------------------------------------------------------------------------
// File: SparkFlowSerilogFactory.cs
// Path: ./src/Shared/SparkFlow.Shared.Logging/SparkFlowSerilogFactory.cs
// Summary:
//   Builds the shared Serilog pipeline used across SparkFlow hosts.
//
// Responsibilities:
//   - Create a Serilog logger from SparkFlow configuration
//   - Apply shared enrichers and sinks consistently
//   - Provide a single logging bootstrap path for all hosts
//
// Notes:
//   - Used by server, agent, client, and admin hosts
// -----------------------------------------------------------------------------
using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using SparkFlow.Shared.Logging.Services;
using SparkFlow.Shared.Logging.Sinks;
using SparkFlow.Shared.Logging.Options;

namespace SparkFlow.Shared.Logging;

public static class SparkFlowSerilogFactory
{
    public static ILogger ConfigureGlobalLogger(
        IConfiguration configuration,
        string applicationName,
        SparkFlowLogStore? logStore = null)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var logger = CreateLogger(configuration, applicationName, logStore);
        Log.Logger = logger;
        return logger;
    }

    public static ILogger CreateLogger(
        IConfiguration configuration,
        string applicationName,
        SparkFlowLogStore? logStore = null)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var loggerConfiguration = new LoggerConfiguration();
        ConfigureLogger(loggerConfiguration, configuration, applicationName, logStore);
        return loggerConfiguration.CreateLogger();
    }

    public static ILogger CreateBootstrapLogger(string applicationName)
    {
        var resolvedApplicationName = string.IsNullOrWhiteSpace(applicationName)
            ? "SparkFlow"
            : applicationName;

        return new LoggerConfiguration()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", resolvedApplicationName)
            .Enrich.WithProperty("Environment", "Bootstrap")
            .Enrich.WithProperty("MachineName", Environment.MachineName)
            .WriteTo.Console()
            .WriteTo.Debug()
            .CreateLogger();
    }

    public static void ConfigureLogger(
        LoggerConfiguration loggerConfiguration,
        IConfiguration configuration,
        string fallbackApplicationName,
        SparkFlowLogStore? logStore = null)
    {
        ArgumentNullException.ThrowIfNull(loggerConfiguration);
        ArgumentNullException.ThrowIfNull(configuration);

        var loggingOptions = BindLoggingOptions(configuration);
        var applicationOptions = BindApplicationOptions(configuration, fallbackApplicationName);

        ConfigureSharedLogger(
            loggerConfiguration,
            loggingOptions,
            applicationOptions.ApplicationName,
            applicationOptions.EnvironmentName,
            applicationOptions.InstanceName,
            logStore);
    }

    private static LoggingOptions BindLoggingOptions(IConfiguration configuration)
    {
        var loggingOptions = new LoggingOptions();
        configuration.GetSection(LoggingOptions.SectionName).Bind(loggingOptions);
        return loggingOptions;
    }

    private static ApplicationOptions BindApplicationOptions(
        IConfiguration configuration,
        string fallbackApplicationName)
    {
        var applicationOptions = new ApplicationOptions();
        configuration.GetSection(ApplicationOptions.SectionName).Bind(applicationOptions);

        if (string.IsNullOrWhiteSpace(applicationOptions.ApplicationName))
        {
            applicationOptions.ApplicationName = string.IsNullOrWhiteSpace(fallbackApplicationName)
                ? "SparkFlow"
                : fallbackApplicationName;
        }

        if (string.IsNullOrWhiteSpace(applicationOptions.EnvironmentName))
        {
            applicationOptions.EnvironmentName = "Development";
        }

        return applicationOptions;
    }

    private static void ConfigureSharedLogger(
        LoggerConfiguration loggerConfiguration,
        LoggingOptions loggingOptions,
        string applicationName,
        string environmentName,
        string? instanceName,
        SparkFlowLogStore? logStore)
    {
        var minimumLevel = ParseLogLevel(loggingOptions.MinimumLevel);
        var rollingInterval = ParseRollingInterval(loggingOptions.RollingInterval);
        var logDirectory = ResolveLogDirectory(loggingOptions.LogDirectory);
        var fileName = $"{SanitizeFileName(applicationName)}-.json";
        var logPath = Path.Combine(logDirectory, fileName);

        Directory.CreateDirectory(logDirectory);

        loggerConfiguration
            .MinimumLevel.Is(minimumLevel)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", applicationName)
            .Enrich.WithProperty("Environment", environmentName)
            .Enrich.WithProperty("Instance", instanceName ?? string.Empty)
            .Enrich.WithProperty("MachineName", Environment.MachineName);

        if (logStore is not null)
        {
            loggerConfiguration.WriteTo.Sink(new SparkFlowLogStoreSink(logStore));
        }

        if (loggingOptions.WriteToConsole)
        {
            loggerConfiguration.WriteTo.Console();
        }

        if (loggingOptions.WriteToDebug)
        {
            loggerConfiguration.WriteTo.Debug();
        }

        if (loggingOptions.WriteToFile)
        {
            loggerConfiguration.WriteTo.File(
                new CompactJsonFormatter(),
                logPath,
                LogEventLevel.Verbose,
                rollingInterval: rollingInterval,
                retainedFileCountLimit: loggingOptions.RetainedFileCountLimit,
                fileSizeLimitBytes: 1_073_741_824L,
                shared: true);
        }
    }

    private static LogEventLevel ParseLogLevel(string? value)
        => Enum.TryParse<LogEventLevel>(value, ignoreCase: true, out var parsed)
            ? parsed
            : LogEventLevel.Information;

    private static RollingInterval ParseRollingInterval(string? value)
        => Enum.TryParse<RollingInterval>(value, ignoreCase: true, out var parsed)
            ? parsed
            : RollingInterval.Day;

    private static string ResolveLogDirectory(string? configuredPath)
    {
        if (string.IsNullOrWhiteSpace(configuredPath))
        {
            return Path.Combine(AppContext.BaseDirectory, "logs");
        }

        if (Path.IsPathRooted(configuredPath))
        {
            return configuredPath;
        }

        return Path.Combine(AppContext.BaseDirectory, configuredPath);
    }

    private static string SanitizeFileName(string fileName)
    {
        var sanitized = fileName;

        foreach (var invalidCharacter in Path.GetInvalidFileNameChars())
        {
            sanitized = sanitized.Replace(invalidCharacter, '-');
        }

        return sanitized;
    }
}
