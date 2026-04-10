using GameModules.WarAndOrder.Module;
using GameModules.WarAndOrder.Ports;
using Microsoft.Extensions.DependencyInjection;
using SettingsStore;
using SettingsStore.Interfaces;
using SparkFlow.Abstractions.Services.Emulator.AutoStart;
using SparkFlow.Abstractions.Services.Health;
using SparkFlow.Abstractions.Services.Health.Abstractions;
using SparkFlow.Abstractions.Services.Logging;
using SparkFlow.Agent.Contracts;
using SparkFlow.Agent.Infrastructure;
using SparkFlow.Agent.Infrastructure.Services.Game;
using SparkFlow.Agent.Infrastructure.Services.Game.Ports;
using SparkFlow.Agent.Infrastructure.Services.Health;
using SparkFlow.Agent.Infrastructure.Services.Health.Items;
using SparkFlow.Agent.Infrastructure.Services.Health.Storage;
using SparkFlow.Agent.Infrastructure.Services.Settings;
using SparkFlow.Agent.Runtime;
using SparkFlow.Client.Contracts;
using SparkFlow.Engine.Engine.Scheduler;
using SparkFlow.External.Adb.Abstractions;
using SparkFlow.External.Adb.Options;
using SparkFlow.External.Adb.Services;
using SparkFlow.External.DeviceBinding.Extensions;
using SparkFlow.External.Emulator.Abstractions;
using SparkFlow.External.Emulator.DI;
using SparkFlow.External.Emulator.LDPlayer;
using SparkFlow.External.Utilities;
using SparkFlow.External.Utilities.Abstractions;
using SparkFlow.External.Utilities.Net;
using SparkFlow.External.Utilities.Options;
using SparkFlow.Infrastructure.Services.Health.Items;
using SparkFlow.Infrastructure.Services.Logging;

namespace SparkFlow.Shared.Configuration;

public static class CoreModule
{
    public static IServiceCollection AddCoreServices(
        this IServiceCollection services,
        ISettingsAccessor settingsAccessor)
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException(
                "SparkFlow requires Windows and LDPlayer to run.");

        if (services is null)
            throw new ArgumentNullException(nameof(services));

        if (settingsAccessor is null)
            throw new ArgumentNullException(nameof(settingsAccessor));

        // =========================================================
        // LOGGING
        // =========================================================
        services.AddSingleton(MLogger.Instance);
        services.AddSingleton<ILogHub>(_ => new LogHub(maxLogs: 3000));

        // =========================================================
        // SETTINGS
        // =========================================================
        services.AddSingleton(settingsAccessor);
        services.AddSingleton<SettingsAccessor>(_ => (SettingsAccessor)settingsAccessor);
        services.AddSingleton<ISettingsService>(_ =>
            new SettingsService(settingsAccessor));

        services.AddSingleton<IAppInfoService, AppInfoService>();

        // =========================================================
        // PORT SCANNER
        // =========================================================
        services.AddSingleton(_ => new PortScannerOptions
        {
            AllowAggressiveReclaim = false,
            MaxRetries = 2,
            RetryDelayMs = 500,
            FreePortStart = 5000,
            FreePortEnd = 65000
        });

        services.AddSingleton<IPortScanner, PortScanner>();

        // =========================================================
        // ADB
        // =========================================================
        services.AddSingleton(_ =>
        {
            var baseDir = AppContext.BaseDirectory;
            var bundledDir = Path.Combine(baseDir, "Assets", "platform-tools");
            var runtimeDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SparkFlow",
                "runtime",
                "platform-tools");

            return new AdbOptions
            {
                BundledPlatformToolsDir = bundledDir,
                RuntimePlatformToolsDir = runtimeDir,
                BundledVersion = "bundled",
                RestartServerOnProvision = true
            };
        });

        services.AddSingleton<IAdbProvisioning, AdbProvisioning>();
        services.AddSingleton<IAdbClient, AdbClient>();
        services.AddSingleton<IAdbMapping, AdbMapping>();

        // =========================================================
        // DEVICE BINDING
        // =========================================================
        services.AddDeviceBindingLib();

        // =========================================================
        // EMULATOR (LDPLAYER ONLY)
        // =========================================================
        services.AddEmulatorLib();
        services.AddSingleton<IEmulatorRequirementGuard, LDPlayerRequirementGuard>();
        services.AddSingleton<IPlatformRequirementGuard, LDPlayerRequirementGuardAdapter>();

        // =========================================================
        // DEVICE SESSIONS
        // =========================================================
        services.AddSingleton<IDeviceSessionFactory, DeviceSessionFactory>();

        // =========================================================
        // GAME MODULE + PORTS
        // =========================================================
        services.AddSingleton<GameTaskRunner>();
        services.AddSingleton<DeviceAutomationSelfTest>();

        services.AddSingleton<IDeviceAutomation, DeviceAutomationAdapter>();
        services.AddWarAndOrderModule();

        // ✅ NEW (IMPORTANT)
        services.AddSingleton<IEmulatorController, LdPlayerEmulatorController>();
        services.AddSingleton<GameExecutionService>();

        // =========================================================
        // ACCOUNTS
        // =========================================================
        services.AddSingleton<IProfilesStore, ProfilesStore>();
        services.AddSingleton<IAccountsSelector, AccountsSelector>();
        services.AddSingleton<ProfileValidationService>();
        services.AddSingleton<ProfileValidationWorker>();
        services.AddSingleton<ProfileDeviceBinder>();
        services.AddSingleton<ProfileDeviceResolver>();
        services.AddSingleton<IProfilesAutoBinder, ProfilesAutoBinder>();

        // =========================================================
        // EMULATOR SERVICES
        // =========================================================
        services.AddSingleton<IEmulatorAutoStarter, LDPlayerEmulatorAutoStarter>();
        services.AddSingleton<IEmulatorInstanceControlService, EmulatorInstanceControlService>();

        // =========================================================
        // HEALTH CHECK
        // =========================================================
        services.AddSingleton<IHealthReportStore, FileHealthReportStore>();

        services.AddSingleton<IHealthCheckItem, BindAdbSerialFromInstanceItem>();
        services.AddSingleton<IHealthCheckItem, AdbSerialPresentItem>();
        services.AddSingleton<IHealthCheckItem, RuntimeFoldersItem>();
        services.AddSingleton<IHealthCheckItem, AdbRunningItem>();
        services.AddSingleton<IHealthCheckItem, AdbDeviceListedItem>();
        services.AddSingleton<IHealthCheckItem, AdbDeviceStateItem>();
        services.AddSingleton<IHealthCheckItem, AdbDeviceResponsiveItem>();
        services.AddSingleton<IHealthCheckItem, DeviceReadyItem>();
        services.AddSingleton<IHealthCheckItem, ScreenshotWorksItem>();
        services.AddSingleton<IHealthCheckItem, ResolutionOkItem>();
        services.AddSingleton<IHealthCheckItem, WarAndOrderInstalledItem>();
        services.AddSingleton<IHealthCheckItem, WarAndOrderLaunchItem>();

        services.AddSingleton<HealthCheckRunner>();
        services.AddSingleton<IHealthCheckService, HealthCheckService>();

        // =========================================================
        // MONITORING
        // =========================================================
        services.AddSingleton<LocalMonitoringHost>();

        // =========================================================
        // ENGINE
        // =========================================================
        services.AddSingleton<IAccountQueue, AccountQueue>();
        services.AddSingleton<IRotationManager, RotationManager>();
        services.AddSingleton<IWaitLogic, WaitLogic>();
        services.AddSingleton<IResourceCheckScheduler, ResourceCheckScheduler>();
        services.AddSingleton<IInstanceSwitcher, InstanceSwitcher>();

        // =========================================================
        // GLOBAL RUNNER
        // =========================================================
        services.AddSingleton<IGlobalRunnerService, GlobalRunnerService>();

        return services;
    }
}
