// -----------------------------------------------------------------------------
// File: AdbDevice.cs
// Path: ./src/External/SparkFlow.External.Adb/Models/AdbDevice.cs
// Summary:
//   Defines the AdbDevice data model.
//
// Responsibilities:
//   - Provide the implementation for AdbDevice
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Adb.Models;

public sealed record AdbDevice(
    string Serial,
    string State,
    string? Product = null,
    string? Model = null,
    string? Device = null
);