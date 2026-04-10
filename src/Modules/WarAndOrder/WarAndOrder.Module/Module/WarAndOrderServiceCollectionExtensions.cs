// -----------------------------------------------------------------------------
// File: WarAndOrderServiceCollectionExtensions.cs
// Path: ./src/Modules/WarAndOrder/WarAndOrder.Module/Module/WarAndOrderServiceCollectionExtensions.cs
// Summary:
//   Implements the WarAndOrderServiceCollectionExtensions component.
//
// Responsibilities:
//   - Provide the implementation for WarAndOrderServiceCollectionExtensions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using GameContracts.Detection;
using GameContracts.Health;
using GameContracts.Lifecycle;
using GameContracts.Tasks;
using GameModules.WarAndOrder.Detection;
using GameModules.WarAndOrder.Health;
using GameModules.WarAndOrder.Lifecycle;
using GameModules.WarAndOrder.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SparkFlow.GameContracts;

namespace GameModules.WarAndOrder.Module;

/// <summary>
/// DI registration for WarAndOrder module.
/// Call this from your App/CompositionRoot:
/// services.AddWarAndOrderModule();
/// </summary>
public static class WarAndOrderServiceCollectionExtensions
{
    public static IServiceCollection AddWarAndOrderModule(this IServiceCollection services)
    {
        services.AddSingleton<WarAndOrderLifecycle>();
        services.AddSingleton<WarAndOrderDetector>();
        services.AddSingleton<CollectResourcesTask>();
        services.AddSingleton<UpgradeBuildingTask>();
        services.AddSingleton<AdbConnectionHealthCheck>();

        services.AddSingleton<IGameAutomationModule>(serviceProvider =>
            new WarAndOrderModule(
                serviceProvider.GetRequiredService<WarAndOrderLifecycle>(),
                serviceProvider.GetRequiredService<WarAndOrderDetector>(),
                new IGameTask[]
                {
                    serviceProvider.GetRequiredService<CollectResourcesTask>(),
                    serviceProvider.GetRequiredService<UpgradeBuildingTask>()
                },
                new IGameHealthCheck[]
                {
                    serviceProvider.GetRequiredService<AdbConnectionHealthCheck>()
                }));

        return services;
    }
}
