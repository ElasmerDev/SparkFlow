// -----------------------------------------------------------------------------
// File: IAdbProvisioning.cs
// Path: ./src/External/SparkFlow.External.Adb/Abstractions/IAdbProvisioning.cs
// Summary:
//   Defines the IAdbProvisioning contract.
//
// Responsibilities:
//   - Describe the contract exposed by IAdbProvisioning
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Adb.Abstractions;

public interface IAdbProvisioning
{
    /// <summary>
    /// Ensures ADB platform-tools exist in RuntimePlatformToolsDir and returns full path to adb.exe
    /// </summary>
    string EnsureProvisioned();
}