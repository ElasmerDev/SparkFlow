// -----------------------------------------------------------------------------
// File: IDeviceBindingResolver.cs
// Path: ./src/External/SparkFlow.External.DeviceBinding/Abstractions/IDeviceBindingResolver.cs
// Summary:
//   Defines the IDeviceBindingResolver contract.
//
// Responsibilities:
//   - Describe the contract exposed by IDeviceBindingResolver
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.External.DeviceBinding.Models;

namespace SparkFlow.External.DeviceBinding.Abstractions;

public interface IDeviceBindingResolver
{
    DeviceResolveResult Resolve(DeviceBindingInfo binding, IReadOnlyList<string> onlineSerials);
}
