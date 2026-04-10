// -----------------------------------------------------------------------------
// File: DeviceIdentityService.cs
// Path: ./src/External/SparkFlow.External.DeviceBinding/Services/DeviceIdentityService.cs
// Summary:
//   Implements the DeviceIdentityService component.
//
// Responsibilities:
//   - Provide the implementation for DeviceIdentityService
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.External.Adb.Abstractions;
using SparkFlow.External.DeviceBinding.Abstractions;
using SparkFlow.External.DeviceBinding.Internal;
using SparkFlow.External.DeviceBinding.Models;
using SparkFlow.External.Utilities;
using SparkFlow.External.Utilities.Types;

namespace SparkFlow.External.DeviceBinding.Services;

/// <summary>
/// Production device identity service.
/// Uses SparkFlow-owned GUID (primary) + AndroidId (fallback).
/// </summary>
public sealed class DeviceIdentityService : IDeviceIdentityService
{
    private readonly IAdbClient _adb;

    public DeviceIdentityService(IAdbClient adb)
    {
        _adb = adb ?? throw new ArgumentNullException(nameof(adb));
    }

    public DeviceIdentityResult GetOrCreateGuid(string adbSerial)
    {
        var existing = _adb.Shell(adbSerial, $"cat {DeviceIdPaths.GuidFilePath}");

        if (!string.IsNullOrWhiteSpace(existing))
        {
            return new DeviceIdentityResult
            {
                Guid = existing.Trim(),
                WasCreated = false
            };
        }

        var guid = Guid.NewGuid().ToString("N");

        _adb.Shell(adbSerial, $"echo {guid} > {DeviceIdPaths.GuidFilePath}");

        MLogger.Instance.Info(
            LogChannel.SYSTEM,
            $"[Binding] SparkFlow GUID created | Serial={adbSerial} | Guid={guid}");

        return new DeviceIdentityResult
        {
            Guid = guid,
            WasCreated = true
        };
    }

    public string? ReadAndroidId(string adbSerial)
    {
        var id = _adb.Shell(adbSerial, "settings get secure android_id");
        return string.IsNullOrWhiteSpace(id) ? null : id.Trim();
    }
}
