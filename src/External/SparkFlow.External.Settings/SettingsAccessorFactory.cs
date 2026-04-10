// -----------------------------------------------------------------------------
// File: SettingsAccessorFactory.cs
// Path: ./src/External/SparkFlow.External.Settings/SettingsAccessorFactory.cs
// Summary:
//   Provides factory helpers for creating settings accessors.
//
// Responsibilities:
//   - Create file-backed settings accessors with the standard provider
//   - Create in-memory settings accessors for tests and design-time scenarios
//   - Centralize accessor construction so apps do not duplicate it
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SettingsStore.Models;
using SettingsStore.Providers;

namespace SettingsStore;

public static class SettingsAccessorFactory
{
    public static SettingsAccessor CreateFileBacked(string filePath)
    {
        return new SettingsAccessor(new FileSettingsProvider(filePath));
    }

    public static SettingsAccessor CreateInMemory(AppSettings? settings = null)
    {
        var provider = new MemorySettingsProvider();

        if (settings != null)
        {
            provider.Save(settings);
        }

        return new SettingsAccessor(provider);
    }
}
