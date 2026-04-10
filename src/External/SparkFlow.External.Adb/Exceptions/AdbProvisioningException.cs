// -----------------------------------------------------------------------------
// File: AdbProvisioningException.cs
// Path: ./src/External/SparkFlow.External.Adb/Exceptions/AdbProvisioningException.cs
// Summary:
//   Represents the AdbProvisioningException error type.
//
// Responsibilities:
//   - Provide the implementation for AdbProvisioningException
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Adb.Exceptions;

public sealed class AdbProvisioningException : Exception
{
    public AdbProvisioningException(string message) : base(message) { }
    public AdbProvisioningException(string message, Exception inner) : base(message, inner) { }
}