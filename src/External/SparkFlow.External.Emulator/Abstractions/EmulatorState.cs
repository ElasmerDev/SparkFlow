// -----------------------------------------------------------------------------
// File: EmulatorState.cs
// Path: ./src/External/SparkFlow.External.Emulator/Abstractions/EmulatorState.cs
// Summary:
//   Defines the EmulatorState enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by EmulatorState
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Emulator.Abstractions;

public enum EmulatorState
{
    Unknown = 0,
    Stopped = 1,
    Running = 2,
    Starting = 3,
    Stopping = 4
}
