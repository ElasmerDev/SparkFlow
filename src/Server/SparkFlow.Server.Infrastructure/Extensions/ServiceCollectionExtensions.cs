// -----------------------------------------------------------------------------
// File: ServiceCollectionExtensions.cs
// Path: ./src/Server/SparkFlow.Server.Infrastructure/Extensions/ServiceCollectionExtensions.cs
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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Server.Infrastructure.Persistence;
using SparkFlow.Server.Infrastructure.Repositories;
using SparkFlow.Server.Infrastructure.Time;

namespace SparkFlow.Server.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
	{
		string? connectionString = configuration.GetConnectionString("SparkFlowDb");
		if (string.IsNullOrWhiteSpace(connectionString))
		{
			throw new InvalidOperationException("Connection string 'SparkFlowDb' was not found.");
		}
		services.AddDbContext<AppDbContext>(delegate(DbContextOptionsBuilder options)
		{
			options.UseSqlite(connectionString);
		});
		services.AddScoped<IAgentRepository, AgentRepository>();
		services.AddScoped<IFarmRepository, FarmRepository>();
		services.AddScoped<IFarmGoalRepository, FarmGoalRepository>();
		services.AddScoped<IFarmSnapshotRepository, FarmSnapshotRepository>();
		services.AddScoped<IJobRepository, JobRepository>();
		services.AddScoped<IServerClock, ServerClock>();
		return services;
	}
}
