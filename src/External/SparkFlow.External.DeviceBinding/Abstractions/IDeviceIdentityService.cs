// -----------------------------------------------------------------------------
// File: IDeviceIdentityService.cs
// Path: ./src/External/SparkFlow.External.DeviceBinding/Abstractions/IDeviceIdentityService.cs
// Summary:
//   Defines the IDeviceIdentityService contract.
//
// Responsibilities:
//   - Describe the contract exposed by IDeviceIdentityService
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.External.DeviceBinding.Models;

namespace SparkFlow.External.DeviceBinding.Abstractions;

public interface IDeviceIdentityService
{
    DeviceIdentityResult GetOrCreateGuid(string adbSerial);
    string? ReadAndroidId(string adbSerial);
}
