// -----------------------------------------------------------------------------
// File: ISettingsAccessor.cs
// Path: ./src/External/SparkFlow.External.Settings/Interfaces/ISettingsAccessor.cs
// Summary:
//   Defines the ISettingsAccessor contract.
//
// Responsibilities:
//   - Describe the contract exposed by ISettingsAccessor
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SettingsStore.Models;

namespace SettingsStore.Interfaces;

/// <summary>
/// High-level access to application settings.
/// Used by Core.
/// </summary>
public interface ISettingsAccessor
{
    AppSettings Current { get; }

    void Save();
    void Reset();
}
