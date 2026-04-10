// -----------------------------------------------------------------------------
// File: App.axaml.cs
// Path: ./src/Admin/SparkFlow.Admin.Desktop/App.axaml.cs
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
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Configuration;
using SettingsStore.Paths;
using SettingsStore.Stores;
using SparkFlow.Shared.Logging;

namespace SparkFlow.Admin.Desktop;

public partial class App : Application
{
    internal static JsonFileStore<AdminWindowSettings>? WindowSettingsStore { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var baseDirectory = AppContext.BaseDirectory;
        Directory.CreateDirectory(SettingsPaths.GetPortableSettingsDirectory(baseDirectory));
        Directory.CreateDirectory(SettingsPaths.GetPortableLogsDirectory(baseDirectory));

        WindowSettingsStore = new JsonFileStore<AdminWindowSettings>(
            SettingsPaths.GetPortableSettingsFile(baseDirectory, "admin-window.json"));

        var configuration = new ConfigurationBuilder()
            .SetBasePath(baseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables(prefix: "SPARKFLOW_")
            .Build();

        SparkFlowSerilogFactory.ConfigureGlobalLogger(configuration, "SparkFlow.Admin.Desktop");

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new SparkFlow.Admin.ViewModels.MainWindowViewModel()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
