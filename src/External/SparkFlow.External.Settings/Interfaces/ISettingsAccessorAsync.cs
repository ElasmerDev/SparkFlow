// -----------------------------------------------------------------------------
// File: ISettingsAccessorAsync.cs
// Path: ./src/External/SparkFlow.External.Settings/Interfaces/ISettingsAccessorAsync.cs
// Summary:
//   Defines the ISettingsAccessorAsync contract.
//
// Responsibilities:
//   - Describe the contract exposed by ISettingsAccessorAsync
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SettingsStore.Interfaces;

public interface ISettingsAccessorAsync : ISettingsAccessor
{
    Task SaveAsync(CancellationToken ct = default);
    Task ResetAsync(CancellationToken ct = default);
}
