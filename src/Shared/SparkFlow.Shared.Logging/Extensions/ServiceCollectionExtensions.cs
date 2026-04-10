// -----------------------------------------------------------------------------
// File: ServiceCollectionExtensions.cs
// Path: ./src/Shared/SparkFlow.Shared.Logging/Extensions/ServiceCollectionExtensions.cs
// Summary:
//   Registers the shared SparkFlow logging pipeline on arbitrary service collections.
//
// Responsibilities:
//   - Configure the shared Serilog logger for non-web/non-host apps
//   - Register Microsoft logging over the shared Serilog backend
//   - Expose the root Serilog logger through dependency injection
//
// Notes:
//   - Used by desktop applications that do not bootstrap through IHostBuilder
// -----------------------------------------------------------------------------
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using SparkFlow.Shared.Logging.Services;

namespace SparkFlow.Shared.Logging.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSparkFlowSerilog(
        this IServiceCollection services,
        IConfiguration configuration,
        string applicationName)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var logStore = new SparkFlowLogStore();
        var logger = SparkFlowSerilogFactory.ConfigureGlobalLogger(configuration, applicationName, logStore);

        services.AddSingleton(logStore);
        services.AddSingleton<ISparkFlowLogStore>(logStore);
        services.AddSingleton(logger);
        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.ClearProviders();
            loggingBuilder.AddSerilog(logger, dispose: false);
        });

        return services;
    }
}
