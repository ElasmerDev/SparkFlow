// -----------------------------------------------------------------------------
// File: HostBuilderExtensions.cs
// Path: ./src/Shared/SparkFlow.Shared.Logging/Extensions/HostBuilderExtensions.cs
// Summary:
//   Implements the HostBuilderExtensions component.
//
// Responsibilities:
//   - Provide the implementation for HostBuilderExtensions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using SparkFlow.Shared.Logging.Services;

namespace SparkFlow.Shared.Logging.Extensions;

public static class HostBuilderExtensions
{
    public static IHostBuilder UseSparkFlowSerilog(this IHostBuilder hostBuilder, string applicationName)
    {
        ArgumentNullException.ThrowIfNull(hostBuilder);

        var logStore = new SparkFlowLogStore();

        return hostBuilder
            .ConfigureServices((_, services) =>
            {
                services.AddSingleton(logStore);
                services.AddSingleton<ISparkFlowLogStore>(logStore);
            })
            .UseSerilog((context, _, loggerConfiguration) =>
            {
                SparkFlowSerilogFactory.ConfigureLogger(
                    loggerConfiguration,
                    context.Configuration,
                    applicationName,
                    logStore);
            });
    }

    public static ILogger CreateBootstrapLogger(string applicationName)
        => SparkFlowSerilogFactory.CreateBootstrapLogger(applicationName);
}
