// -----------------------------------------------------------------------------
// File: MainWindow.axaml.cs
// Path: ./src/Client/SparkFlow.Client.Desktop/MainWindow.axaml.cs
// Summary:
//   Implements the MainWindow component.
//
// Responsibilities:
//   - Provide the implementation for MainWindow
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Microsoft.Extensions.DependencyInjection;
using SparkFlow.Client.ViewModels;
using SettingsStore.Interfaces;
using SukiUI;
using SukiUI.Controls;

namespace SparkFlow.Client.Desktop;

public partial class MainWindow : SukiWindow
{
    private readonly ISettingsAccessorAsync _settingsAccessor;

    public MainWindow()
    {
        InitializeComponent();

        _settingsAccessor = App.GetOrCreateSettingsAccessor();
        ApplyPersistedShellSettings();

        DataContext = App.ServiceProvider?.GetService(typeof(MainWindowViewModel)) as MainWindowViewModel
            ?? new MainWindowViewModel(_settingsAccessor);

        Closing += OnClosing;
    }

    private void OnToggleThemeClicked(object? sender, RoutedEventArgs e)
    {
        var nextTheme = Application.Current?.ActualThemeVariant == ThemeVariant.Light
            ? ThemeVariant.Dark
            : ThemeVariant.Light;

        SukiTheme.GetInstance().ChangeBaseTheme(nextTheme);
        _settingsAccessor.Current.PreferredTheme = nextTheme == ThemeVariant.Light ? "Light" : "Dark";
        _settingsAccessor.Save();
    }

    private void ApplyPersistedShellSettings()
    {
        var settings = _settingsAccessor.Current;

        if (settings.SizeWidth >= 800)
        {
            Width = settings.SizeWidth;
        }

        if (settings.SizeHeight >= 500)
        {
            Height = settings.SizeHeight;
        }

        var preferredTheme = string.Equals(settings.PreferredTheme, "Light", StringComparison.OrdinalIgnoreCase)
            ? ThemeVariant.Light
            : ThemeVariant.Dark;

        SukiTheme.GetInstance().ChangeBaseTheme(preferredTheme);

        if (settings.WindowMaximized)
        {
            WindowState = WindowState.Maximized;
        }
    }

    private void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        if (WindowState != WindowState.Maximized && WindowState != WindowState.FullScreen)
        {
            _settingsAccessor.Current.SizeWidth = (int)Math.Round(ClientSize.Width);
            _settingsAccessor.Current.SizeHeight = (int)Math.Round(ClientSize.Height);
        }

        _settingsAccessor.Current.WindowMaximized = WindowState == WindowState.Maximized;
        _settingsAccessor.Save();
    }
}
