// -----------------------------------------------------------------------------
// File: SystemClock.cs
// Path: ./src/External/SparkFlow.External.Licensing/Services/SystemClock.cs
// Summary:
//   Implements the SystemClock component.
//
// Responsibilities:
//   - Provide the implementation for SystemClock
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using LicenseLib.Abstractions;

namespace LicenseLib.Services;

public sealed class SystemClock : ISystemClock
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateTime Now => DateTime.Now;
}