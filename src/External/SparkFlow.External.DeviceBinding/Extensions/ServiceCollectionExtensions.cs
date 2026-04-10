// -----------------------------------------------------------------------------
// File: ServiceCollectionExtensions.cs
// Path: ./src/External/SparkFlow.External.DeviceBinding/Extensions/ServiceCollectionExtensions.cs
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

using Microsoft.Extensions.DependencyInjection;
using SparkFlow.External.DeviceBinding.Abstractions;
using SparkFlow.External.DeviceBinding.Services;

namespace SparkFlow.External.DeviceBinding.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDeviceBindingLib(this IServiceCollection services)
    {
        services.AddSingleton<IDeviceIdentityService, DeviceIdentityService>();
        services.AddSingleton<IDeviceBindingResolver, DeviceBindingResolver>();
        return services;
    }
}
