// -----------------------------------------------------------------------------
// File: Program.cs
// Path: ./src/Agent/SparkFlow.Agent.Host/Program.cs
// Summary:
//   Implements the Program component.
//
// Responsibilities:
//   - Provide the implementation for Program
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SparkFlow.Agent.Infrastructure;
using SparkFlow.Agent.Infrastructure.WarAndOrder;
using SparkFlow.Agent.Runtime;
using SparkFlow.Agent.ServerClient;
using SparkFlow.Agent.WorkerService;
using GameModules.WarAndOrder.Module;
using GameModules.WarAndOrder.Ports;
using SparkFlow.External.Adb.Abstractions;
using SparkFlow.External.Adb.Options;
using SparkFlow.External.Adb.Services;
using SparkFlow.External.Emulator.DI;
using SparkFlow.External.Utilities.Abstractions;
using SparkFlow.External.Utilities.Net;
using SparkFlow.External.Utilities.Options;
using SparkFlow.Shared.Configuration.Options;
using SparkFlow.Shared.Logging.Extensions;
using AppHost = Microsoft.Extensions.Hosting.Host;

namespace SparkFlow.Agent.Host;

internal static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = AppHost.CreateApplicationBuilder(args);

        builder.Configuration.AddJsonFile(
            Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
            optional: true,
            reloadOnChange: false);

        builder.Services.AddSparkFlowSerilog(builder.Configuration, "SparkFlow.Agent.Host");

        builder.Services.AddSingleton(new PortScannerOptions
        {
            AllowAggressiveReclaim = false,
            MaxRetries = 2,
            RetryDelayMs = 500,
            FreePortStart = 5000,
            FreePortEnd = 65000
        });
        builder.Services.AddSingleton<IPortScanner, PortScanner>();
        builder.Services.AddSingleton(new AdbOptions
        {
            BundledPlatformToolsDir = Path.Combine(AppContext.BaseDirectory, "Assets", "platform-tools"),
            RuntimePlatformToolsDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SparkFlow",
                "runtime",
                "platform-tools"),
            BundledVersion = "bundled",
            RestartServerOnProvision = true
        });
        builder.Services.AddSingleton<IAdbProvisioning, AdbProvisioning>();
        builder.Services.AddSingleton<IAdbClient, AdbClient>();
        builder.Services.AddSingleton<IDeviceAutomation, AdbDeviceAutomation>();

        try
        {
            builder.Services.AddEmulatorLib();
            builder.Services.AddSingleton<IEmulatorController, LdPlayerEmulatorController>();
        }
        catch
        {
            builder.Services.AddSingleton<IEmulatorController, GameModules.WarAndOrder.Ports.Fakes.FakeEmulatorController>();
        }

        builder.Services
            .AddOptions<ServerConnectionOptions>()
            .Bind(builder.Configuration.GetSection(ServerConnectionOptions.SectionName))
            .ValidateDataAnnotations()
            .Validate(
                static (ServerConnectionOptions options) => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _),
                "Server:BaseUrl must be an absolute URI.")
            .ValidateOnStart();

        builder.Services
            .AddOptions<AgentExecutionOptions>()
            .Bind(builder.Configuration.GetSection(AgentExecutionOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        builder.Services.AddHttpClient<ServerApiClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<ServerConnectionOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl, UriKind.Absolute);
            client.Timeout = TimeSpan.FromSeconds(options.RequestTimeoutSeconds);
        });

        builder.Services.AddWarAndOrderModule();
        builder.Services.AddSingleton<RuntimeOrchestrator>();
        builder.Services.AddSingleton<LocalIdentityStore>();
        builder.Services.AddSingleton<AgentIdentityCoordinator>();
        builder.Services.AddSingleton<AgentJobProcessor>();
        builder.Services.AddHostedService<AgentBackgroundService>();

        using var app = builder.Build();
        await app.RunAsync();
    }
}
