// -----------------------------------------------------------------------------
// File: ServiceCollectionExtensions.cs
// Path: ./src/Shared/SparkFlow.Shared.Configuration/Extensions/ServiceCollectionExtensions.cs
// Summary:
//   Implements the ServiceCollectionExtensions component.
//
// Responsibilities:
//   - Provide the implementation for ServiceCollectionExtensions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SparkFlow.Shared.Configuration.Options;
using IClock = SparkFlow.Shared.Core.Time.IClock;
using SystemClock = SparkFlow.Shared.Core.Time.SystemClock;

namespace SparkFlow.Shared.Configuration.Extensions;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddSparkFlowSharedFoundation(this IServiceCollection services, IConfiguration configuration)
	{
		ArgumentNullException.ThrowIfNull(services, "services");
		ArgumentNullException.ThrowIfNull(configuration, "configuration");
		services.AddSingleton<IClock, SystemClock>();
		services.AddOptions<ApplicationOptions>().Bind(configuration.GetSection("Application")).ValidateDataAnnotations()
			.ValidateOnStart();
		services.AddOptions<ServerConnectionOptions>().Bind(configuration.GetSection("Server")).ValidateDataAnnotations()
			.ValidateOnStart();
		services.AddOptions<LocalApiOptions>().Bind(configuration.GetSection("LocalApi")).ValidateDataAnnotations()
			.ValidateOnStart();
		services.AddOptions<LoggingOptions>().Bind(configuration.GetSection("Logging")).ValidateDataAnnotations()
			.ValidateOnStart();
		services.AddOptions<JobDispatchOptions>().Bind(configuration.GetSection("JobDispatch")).ValidateDataAnnotations()
			.ValidateOnStart();
		return services;
	}
}
