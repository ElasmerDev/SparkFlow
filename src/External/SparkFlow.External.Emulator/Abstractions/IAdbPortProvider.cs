// -----------------------------------------------------------------------------
// File: IAdbPortProvider.cs
// Path: ./src/External/SparkFlow.External.Emulator/Abstractions/IAdbPortProvider.cs
// Summary:
//   Defines the IAdbPortProvider contract.
//
// Responsibilities:
//   - Describe the contract exposed by IAdbPortProvider
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Emulator.Abstractions;

public interface IAdbPortProvider
{
    int? AdbPort { get; }
}
