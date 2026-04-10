// -----------------------------------------------------------------------------
// File: LogLevel.cs
// Path: ./src/External/SparkFlow.External.Utilities/Types/LogLevel.cs
// Summary:
//   Defines the LogLevel enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by LogLevel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Utilities.Types;

/// <summary>
/// Represents the severity level of a log entry.
/// </summary>
public enum LogLevel
{
    INFO,
    WARNING,
    ERROR,
    DEBUG,
    EXCEPTION
}