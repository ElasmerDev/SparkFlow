// -----------------------------------------------------------------------------
// File: MemorySettingsProvider.cs
// Path: ./src/External/SparkFlow.External.Settings/Providers/MemorySettingsProvider.cs
// Summary:
//   Implements the MemorySettingsProvider component.
//
// Responsibilities:
//   - Provide the implementation for MemorySettingsProvider
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SettingsStore.Interfaces;
using SettingsStore.Models;

namespace SettingsStore.Providers;

/// <summary>
/// In-memory settings provider.
/// Useful for testing.
/// </summary>
public sealed class MemorySettingsProvider : ISettingsProviderAsync
{
    private AppSettings _settings = new();

    public AppSettings Load() => _settings;

    public Task<AppSettings> LoadAsync(CancellationToken ct = default) => Task.FromResult(_settings);

    public void Save(AppSettings settings) => _settings = settings;

    public Task SaveAsync(AppSettings settings, CancellationToken ct = default)
    {
        _settings = settings;
        return Task.CompletedTask;
    }

    public AppSettings Reset()
    {
        _settings = new AppSettings();
        return _settings;
    }

    public Task<AppSettings> ResetAsync(CancellationToken ct = default)
    {
        _settings = new AppSettings();
        return Task.FromResult(_settings);
    }
}