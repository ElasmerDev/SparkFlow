// -----------------------------------------------------------------------------
// File: AdbCommandException.cs
// Path: ./src/External/SparkFlow.External.Adb/Exceptions/AdbCommandException.cs
// Summary:
//   Represents the AdbCommandException error type.
//
// Responsibilities:
//   - Provide the implementation for AdbCommandException
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Adb.Exceptions;

public sealed class AdbCommandException(
    string message,
    int exitCode,
    string stdout,
    string stderr)
    : Exception(message)
{
    public int ExitCode { get; } = exitCode;
    public string StdOut { get; } = stdout;
    public string StdErr { get; } = stderr;
}