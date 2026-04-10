// -----------------------------------------------------------------------------
// File: DependencyInjection.cs
// Path: ./src/Server/SparkFlow.Server.Application/DependencyInjection.cs
// Summary:
//   Implements the DependencyInjection component.
//
// Responsibilities:
//   - Provide the implementation for DependencyInjection
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SparkFlow.Server.Application.Agents.Options;
using SparkFlow.Server.Application.Agents.Services;
using SparkFlow.Server.Application.Behaviors;
using SparkFlow.Server.Application.Common.Behaviors;

namespace SparkFlow.Server.Application;

public static class DependencyInjection
{
	public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
	{
		ArgumentNullException.ThrowIfNull(services, "services");
		ArgumentNullException.ThrowIfNull(configuration, "configuration");
		services.AddMediatR(typeof(AssemblyReference).Assembly);
		services.AddValidatorsFromAssemblyContaining<AssemblyReference>();
		services.AddTransient(typeof(IPipelineBehavior<, >), typeof(RequestLoggingBehavior<, >));
		services.AddTransient(typeof(IPipelineBehavior<, >), typeof(ValidationBehavior<, >));
		services.AddScoped<RegisterAgentUseCase>();
		services.AddScoped<HeartbeatAgentUseCase>();
		services.AddScoped<GetAgentsUseCase>();
		services.AddScoped<AgentSelectionService>();
		services.AddOptions<AgentMonitoringOptions>().Bind(configuration.GetSection("AgentMonitoring")).ValidateDataAnnotations()
			.ValidateOnStart();
		return services;
	}
}
