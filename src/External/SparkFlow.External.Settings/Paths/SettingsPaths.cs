// -----------------------------------------------------------------------------
// File: SettingsPaths.cs
// Path: ./src/External/SparkFlow.External.Settings/Paths/SettingsPaths.cs
// Summary:
//   Provides shared path helpers for SparkFlow settings storage.
//
// Responsibilities:
//   - Resolve portable runtime/settings paths under an app base directory
//   - Resolve LocalApplicationData-backed file paths for machine-local state
//   - Keep settings path construction consistent across client, admin, and agent
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.IO;
using System.Linq;

namespace SettingsStore.Paths;

public static class SettingsPaths
{
    public static string GetPortableRuntimeDirectory(string baseDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);
        return Path.Combine(baseDirectory, "runtime");
    }

    public static string GetPortableSettingsDirectory(string baseDirectory)
    {
        return Path.Combine(GetPortableRuntimeDirectory(baseDirectory), "settings");
    }

    public static string GetPortableLogsDirectory(string baseDirectory)
    {
        return Path.Combine(GetPortableRuntimeDirectory(baseDirectory), "logs");
    }

    public static string GetPortableProfilesDirectory(string baseDirectory)
    {
        return Path.Combine(GetPortableRuntimeDirectory(baseDirectory), "profiles");
    }

    public static string GetPortableSettingsFile(string baseDirectory, string fileName = "app-settings.json")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        return Path.Combine(GetPortableSettingsDirectory(baseDirectory), fileName);
    }

    public static string GetLocalApplicationDataFile(string productName, params string[] pathSegments)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);

        var root = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            productName);

        if (pathSegments is null || pathSegments.Length == 0)
        {
            return root;
        }

        var cleanSegments = pathSegments
            .Where(static segment => !string.IsNullOrWhiteSpace(segment))
            .ToArray();

        return cleanSegments.Length == 0
            ? root
            : Path.Combine(new[] { root }.Concat(cleanSegments).ToArray());
    }
}
