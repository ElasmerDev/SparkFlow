// -----------------------------------------------------------------------------
// File: DeviceResolveResult.cs
// Path: ./src/External/SparkFlow.External.DeviceBinding/Models/DeviceResolveResult.cs
// Summary:
//   Implements the DeviceResolveResult component.
//
// Responsibilities:
//   - Provide the implementation for DeviceResolveResult
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.DeviceBinding.Models;

public sealed class DeviceResolveResult
{
    public string? ResolvedSerial { get; private init; }
    public BindingState State { get; init; }

    public static DeviceResolveResult Online(string serial)
        => new() { ResolvedSerial = serial, State = BindingState.BoundOnline };

    public static DeviceResolveResult Missing()
        => new() { State = BindingState.Missing };

    public static DeviceResolveResult Unbound()
        => new() { State = BindingState.Unbound };
}
