// -----------------------------------------------------------------------------
// File: AdbDeviceNotFoundException.cs
// Path: ./src/External/SparkFlow.External.Adb/Exceptions/AdbDeviceNotFoundException.cs
// Summary:
//   Represents the AdbDeviceNotFoundException error type.
//
// Responsibilities:
//   - Provide the implementation for AdbDeviceNotFoundException
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Adb.Exceptions;

public sealed class AdbDeviceNotFoundException(string message) : Exception(message);