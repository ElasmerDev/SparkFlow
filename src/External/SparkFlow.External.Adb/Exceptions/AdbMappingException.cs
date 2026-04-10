// -----------------------------------------------------------------------------
// File: AdbMappingException.cs
// Path: ./src/External/SparkFlow.External.Adb/Exceptions/AdbMappingException.cs
// Summary:
//   Represents the AdbMappingException error type.
//
// Responsibilities:
//   - Provide the implementation for AdbMappingException
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Adb.Exceptions;

public sealed class AdbMappingException(string message) : Exception(message);