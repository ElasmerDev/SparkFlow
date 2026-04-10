// -----------------------------------------------------------------------------
// File: ISettingsProvider.cs
// Path: ./src/External/SparkFlow.External.Settings/Interfaces/ISettingsProvider.cs
// Summary:
//   Defines the ISettingsProvider contract.
//
// Responsibilities:
//   - Describe the contract exposed by ISettingsProvider
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SettingsStore.Models;

namespace SettingsStore.Interfaces
{
    /// <summary>
    /// Low-level settings persistence abstraction.
    /// </summary>
    public interface ISettingsProvider
    {
        AppSettings Load();
        void Save(AppSettings settings);
        AppSettings Reset();
    }
}