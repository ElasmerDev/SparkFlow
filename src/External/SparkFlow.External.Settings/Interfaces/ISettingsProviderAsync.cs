// -----------------------------------------------------------------------------
// File: ISettingsProviderAsync.cs
// Path: ./src/External/SparkFlow.External.Settings/Interfaces/ISettingsProviderAsync.cs
// Summary:
//   Defines the ISettingsProviderAsync contract.
//
// Responsibilities:
//   - Describe the contract exposed by ISettingsProviderAsync
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SettingsStore.Models;

namespace SettingsStore.Interfaces;

public interface ISettingsProviderAsync : ISettingsProvider
{
    Task<AppSettings> LoadAsync(CancellationToken ct = default);
    Task SaveAsync(AppSettings settings, CancellationToken ct = default);
    Task<AppSettings> ResetAsync(CancellationToken ct = default);
}