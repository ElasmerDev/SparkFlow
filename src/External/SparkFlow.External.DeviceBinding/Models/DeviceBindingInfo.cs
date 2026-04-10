// -----------------------------------------------------------------------------
// File: DeviceBindingInfo.cs
// Path: ./src/External/SparkFlow.External.DeviceBinding/Models/DeviceBindingInfo.cs
// Summary:
//   Implements the DeviceBindingInfo component.
//
// Responsibilities:
//   - Provide the implementation for DeviceBindingInfo
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.DeviceBinding.Models;

public sealed class DeviceBindingInfo
{
    public string? BoundGuid { get; set; }
    public string? AndroidId { get; set; }
    public string? LastKnownAdbSerial { get; set; }

    // Best-effort hint only (not required by resolver).
    public string? InstanceHintId { get; set; }
}
