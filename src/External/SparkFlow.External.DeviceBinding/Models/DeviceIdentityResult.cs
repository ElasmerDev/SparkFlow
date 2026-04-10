// -----------------------------------------------------------------------------
// File: DeviceIdentityResult.cs
// Path: ./src/External/SparkFlow.External.DeviceBinding/Models/DeviceIdentityResult.cs
// Summary:
//   Implements the DeviceIdentityResult component.
//
// Responsibilities:
//   - Provide the implementation for DeviceIdentityResult
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.DeviceBinding.Models;

public sealed class DeviceIdentityResult
{
    public string Guid { get; init; } = string.Empty;
    public bool WasCreated { get; init; }
}
