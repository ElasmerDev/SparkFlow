// -----------------------------------------------------------------------------
// File: LogChannel.cs
// Path: ./src/External/SparkFlow.External.Utilities/Types/LogChannel.cs
// Summary:
//   Defines the LogChannel enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by LogChannel
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Utilities.Types;

public enum LogChannel
{
    SYSTEM,
    NETWORK,
    NOTIFICATION,
    UI,
    SCRIPT,
    HINT,
    GAME,
}