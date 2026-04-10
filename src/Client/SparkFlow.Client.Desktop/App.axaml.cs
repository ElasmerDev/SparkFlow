// -----------------------------------------------------------------------------
// File: App.axaml.cs
// Path: ./src/Client/SparkFlow.Client.Desktop/App.axaml.cs
// Summary:
//   Implements the App.axaml component.
//
// Responsibilities:
//   - Provide the implementation for App.axaml
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
extern alias ModernUtilities;

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using SettingsStore;
using SettingsStore.Interfaces;
using SettingsStore.Paths;
using SparkFlow.Agent.Infrastructure;
using SparkFlow.Client.Desktop.Services.Dialogs;
using SparkFlow.Client.Desktop.Services.Notifications;
using SparkFlow.Client.Desktop.Services.Windows;
using SparkFlow.Client.ViewModels;
using SparkFlow.Client.ViewModels.Dialogs.Contents;
using SparkFlow.Client.ViewModels.Pages.Accounts;
using SparkFlow.Client.ViewModels.Pages.Home;
using SparkFlow.Client.ViewModels.Pages.Logs;
using SparkFlow.Client.ViewModels.Pages.Settings;
using SparkFlow.Client.ViewModels.Shell;
using SparkFlow.Client.ViewModels.Shell.Controls;
using SparkFlow.Client.ViewModels.Windows.Accounts;
using SparkFlow.Client.Views.Dialogs.Contents;
using SparkFlow.Client.ViewModels.Services.Windows;
using SparkFlow.Shared.Core.Notifications;
using SparkFlow.Shared.Logging.Services;
using SparkFlow.Client.Views.Windows.Accounts;
using SparkFlow.External.Adb.Abstractions;
using SparkFlow.External.Emulator.Abstractions;
using SparkFlow.Shared.Configuration;
using SparkFlow.Shared.Logging.Extensions;
using SukiUI.Dialogs;
using SukiUI.Toasts;
using IAccountsSelector = SparkFlow.Agent.Contracts.IAccountsSelector;
using IAppInfoService = SparkFlow.Client.Contracts.IAppInfoService;
using IDialogService = SparkFlow.Client.Contracts.IDialogService;
using IGlobalRunnerService = SparkFlow.Agent.Contracts.IGlobalRunnerService;
using MLogger = ModernUtilities::SparkFlow.External.Utilities.MLogger;
using IPlatformRequirementGuard = SparkFlow.Agent.Contracts.IPlatformRequirementGuard;
using IProfilesAutoBinder = SparkFlow.Agent.Contracts.IProfilesAutoBinder;
using IProfilesStore = SparkFlow.Agent.Contracts.IProfilesStore;
using NotificationHub = ModernUtilities::SparkFlow.External.Utilities.Notifications.NotificationHub;
using NotificationType = ModernUtilities::SparkFlow.External.Utilities.Notifications.NotificationType;

namespace SparkFlow.Client.Desktop;

public partial class App : Application
{
    private static ISettingsAccessorAsync? _settingsAccessor;

    internal static IServiceProvider? ServiceProvider { get; set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var baseDir = AppContext.BaseDirectory;
        Directory.CreateDirectory(SettingsPaths.GetPortableProfilesDirectory(baseDir));
        Directory.CreateDirectory(SettingsPaths.GetPortableSettingsDirectory(baseDir));
        Directory.CreateDirectory(SettingsPaths.GetPortableLogsDirectory(baseDir));
        Directory.CreateDirectory(Path.Combine(baseDir, "games"));

        var settingsPath = GetSettingsPath();
        var configuration = BuildConfiguration(baseDir, settingsPath);
        var settingsAccessor = CreateSettingsAccessor(settingsPath);
        _settingsAccessor = settingsAccessor;

        var services = new ServiceCollection();

        services.AddSingleton<IConfiguration>(configuration);
        services.AddSparkFlowSerilog(configuration, "SparkFlow.Client.Desktop");

        services.AddSingleton<ISettingsAccessor>(settingsAccessor);
        services.AddSingleton<ISettingsAccessorAsync>(settingsAccessor);
        services.AddSingleton(settingsAccessor);

        MLogger.Instance.Init();
        services.AddCoreServices(settingsAccessor);

        services.AddSingleton<ISukiToastManager, SukiToastManager>();
        services.AddSingleton<ISukiDialogManager, SukiDialogManager>();
        services.AddSingleton<IAppNotificationService, SukiAppNotificationService>();

        services.AddSingleton<AppInfoViewModel>(sp =>
            new AppInfoViewModel(sp.GetRequiredService<IAppInfoService>()));

        services.AddSingleton<HomePageViewModel>(sp =>
            new HomePageViewModel(sp.GetRequiredService<AppInfoViewModel>()));

        services.AddSingleton<AccountsPageViewModel>(sp =>
            new AccountsPageViewModel(
                sp.GetRequiredService<IEmulator>(),
                sp.GetRequiredService<IPlatformRequirementGuard>(),
                sp.GetRequiredService<IAdbClient>(),
                sp.GetRequiredService<IProfilesStore>(),
                sp.GetRequiredService<IAccountsSelector>(),
                sp.GetRequiredService<ProfileDeviceBinder>(),
                sp.GetRequiredService<ProfileDeviceResolver>(),
                sp.GetRequiredService<IProfilesAutoBinder>(),
                sp.GetRequiredService<IAccountWindowsService>(),
                sp.GetRequiredService<IDialogService>(),
                sp.GetRequiredService<IAppNotificationService>()));
        services.AddSingleton<LogsPageViewModel>(sp =>
            new LogsPageViewModel(sp.GetRequiredService<ISparkFlowLogStore>()));
        services.AddSingleton<SettingsPageViewModel>();

        services.AddSingleton<AppControlViewModel>(sp =>
            new AppControlViewModel(
                sp.GetRequiredService<IGlobalRunnerService>(),
                sp.GetRequiredService<IAccountsSelector>(),
                sp.GetRequiredService<ISettingsAccessor>(),
                sp.GetRequiredService<IAppNotificationService>()));

        services.AddSingleton<MainWindowViewModel>(sp =>
            new MainWindowViewModel(
                sp.GetRequiredService<AppInfoViewModel>(),
                sp.GetRequiredService<AppControlViewModel>(),
                sp.GetRequiredService<HomePageViewModel>(),
                sp.GetRequiredService<AccountsPageViewModel>(),
                sp.GetRequiredService<LogsPageViewModel>(),
                sp.GetRequiredService<SettingsPageViewModel>(),
                sp.GetRequiredService<ISukiToastManager>(),
                sp.GetRequiredService<ISukiDialogManager>()));

        services.AddSingleton<IDialogService, SukiDialogService>();

        services.AddTransient<AccountHealthCheckDialogContentViewModel>();
        services.AddTransient<AccountHealthCheckDialogContent>();
        services.AddTransient<AccountTasksWindowViewModel>();
        services.AddTransient<AccountDashboardWindowViewModel>();

        services.AddTransient<AccountTasksWindow>(sp => new AccountTasksWindow
        {
            DataContext = sp.GetRequiredService<AccountTasksWindowViewModel>()
        });

        services.AddTransient<AccountDashboardWindow>(sp => new AccountDashboardWindow
        {
            DataContext = sp.GetRequiredService<AccountDashboardWindowViewModel>()
        });

        services.AddSingleton<Func<AccountHealthCheckDialogContentViewModel>>(sp => sp.GetRequiredService<AccountHealthCheckDialogContentViewModel>);
        services.AddSingleton<Func<AccountHealthCheckDialogContent>>(sp => sp.GetRequiredService<AccountHealthCheckDialogContent>);
        services.AddSingleton<Func<AccountTasksWindow>>(sp => sp.GetRequiredService<AccountTasksWindow>);
        services.AddSingleton<Func<AccountDashboardWindow>>(sp => sp.GetRequiredService<AccountDashboardWindow>);
        services.AddSingleton<IAccountWindowsService, AccountWindowsService>();

        services.AddTransient<MainWindow>();

        ServiceProvider = services.BuildServiceProvider();

        var notifications = ServiceProvider.GetRequiredService<IAppNotificationService>();
        NotificationHub.Instance.SetForwarder((item, durationMs) =>
        {
            notifications.Show(new AppNotificationRequest(
                item.Title,
                item.Message,
                item.Type switch
                {
                    NotificationType.Success => AppNotificationSeverity.Success,
                    NotificationType.Warning => AppNotificationSeverity.Warning,
                    NotificationType.Error => AppNotificationSeverity.Error,
                    _ => AppNotificationSeverity.Information
                },
                durationMs));
        });

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = ServiceProvider.GetRequiredService<MainWindow>();
        }

        base.OnFrameworkInitializationCompleted();
    }

    internal static ISettingsAccessorAsync GetOrCreateSettingsAccessor()
    {
        _settingsAccessor ??= CreateSettingsAccessor(GetSettingsPath());
        return _settingsAccessor;
    }

    private static string GetSettingsPath()
    {
        return SettingsPaths.GetPortableSettingsFile(AppContext.BaseDirectory);
    }

    private static SettingsAccessor CreateSettingsAccessor(string settingsPath)
    {
        return SettingsAccessorFactory.CreateFileBacked(settingsPath);
    }

    private static IConfiguration BuildConfiguration(string baseDirectory, string settingsPath)
    {
        var settingsDirectory = Path.GetDirectoryName(settingsPath)
            ?? SettingsPaths.GetPortableSettingsDirectory(baseDirectory);

        Directory.CreateDirectory(settingsDirectory);

        return new ConfigurationBuilder()
            .SetBasePath(baseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .AddJsonFile(
                new PhysicalFileProvider(settingsDirectory),
                Path.GetFileName(settingsPath),
                optional: true,
                reloadOnChange: false)
            .AddEnvironmentVariables(prefix: "SPARKFLOW_")
            .Build();
    }
}
