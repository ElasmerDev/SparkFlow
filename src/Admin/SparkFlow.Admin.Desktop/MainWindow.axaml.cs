// -----------------------------------------------------------------------------
// File: MainWindow.axaml.cs
// Path: ./src/Admin/SparkFlow.Admin.Desktop/MainWindow.axaml.cs
// Summary:
//   Implements the MainWindow.axaml component.
//
// Responsibilities:
//   - Provide the implementation for MainWindow.axaml
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using Avalonia.Controls;

namespace SparkFlow.Admin.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ApplyPersistedWindowSettings();
        Closing += OnClosing;
    }

    private void ApplyPersistedWindowSettings()
    {
        var settings = App.WindowSettingsStore?.LoadOrCreate(() => new AdminWindowSettings
        {
            Width = (int)Math.Round(Width),
            Height = (int)Math.Round(Height),
            WindowMaximized = false
        });

        if (settings == null)
        {
            return;
        }

        if (settings.Width >= 800)
        {
            Width = settings.Width;
        }

        if (settings.Height >= 500)
        {
            Height = settings.Height;
        }

        if (settings.WindowMaximized)
        {
            WindowState = WindowState.Maximized;
        }
    }

    private void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        var store = App.WindowSettingsStore;
        if (store == null)
        {
            return;
        }

        var settings = new AdminWindowSettings
        {
            Width = WindowState == WindowState.Maximized
                ? (int)Math.Round(Width)
                : (int)Math.Round(ClientSize.Width),
            Height = WindowState == WindowState.Maximized
                ? (int)Math.Round(Height)
                : (int)Math.Round(ClientSize.Height),
            WindowMaximized = WindowState == WindowState.Maximized
        };

        store.Save(settings);
    }
}
