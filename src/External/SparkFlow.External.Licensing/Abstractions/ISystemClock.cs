// -----------------------------------------------------------------------------
// File: ISystemClock.cs
// Path: ./src/External/SparkFlow.External.Licensing/Abstractions/ISystemClock.cs
// Summary:
//   Defines the ISystemClock contract.
//
// Responsibilities:
//   - Describe the contract exposed by ISystemClock
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace LicenseLib.Abstractions;

public interface ISystemClock
{
    DateTime UtcNow { get; }
    DateTime Now { get; }
}