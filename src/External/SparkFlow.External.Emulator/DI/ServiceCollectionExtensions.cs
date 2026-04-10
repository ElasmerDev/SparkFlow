// -----------------------------------------------------------------------------
// File: ServiceCollectionExtensions.cs
// Path: ./src/External/SparkFlow.External.Emulator/DI/ServiceCollectionExtensions.cs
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
using SparkFlow.External.Emulator.Abstractions;
using SparkFlow.External.Emulator.LDPlayer;

namespace SparkFlow.External.Emulator.DI;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEmulatorLib(this IServiceCollection services)
    {
        if (services is null)
            throw new ArgumentNullException(nameof(services));

        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("LDPlayer requires Windows.");

        // Detect console exe (dnconsole.exe OR ldconsole.exe)
        var consoleExe = LDPlayerDiscovery.DetectConsoleExe();
        if (string.IsNullOrWhiteSpace(consoleExe))
            throw new InvalidOperationException(
                "LDPlayer is required but neither dnconsole.exe nor ldconsole.exe was found. " +
                "Install LDPlayer 9 or set LDPLAYER_HOME environment variable.");

        services.AddSingleton(_ => new LDPlayerCli(consoleExe));
        services.AddSingleton<LDPlayerTemplateService>();
        services.AddSingleton<IEmulator, LDPlayerEmulator>();

        return services;
    }
}
