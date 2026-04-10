// -----------------------------------------------------------------------------
// File: EmulatorInstanceInfo.cs
// Path: ./src/External/SparkFlow.External.Emulator/Models/EmulatorInstanceInfo.cs
// Summary:
//   Defines the EmulatorInstanceInfo data model.
//
// Responsibilities:
//   - Provide the implementation for EmulatorInstanceInfo
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.External.Emulator.Abstractions;

namespace SparkFlow.External.Emulator.Models;

public sealed record EmulatorInstanceInfo(
    string InstanceId,
    string Name,
    int? AdbPort,
    EmulatorState State,
    string RawLine
);
