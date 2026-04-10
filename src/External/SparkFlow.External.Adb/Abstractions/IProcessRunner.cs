// -----------------------------------------------------------------------------
// File: IProcessRunner.cs
// Path: ./src/External/SparkFlow.External.Adb/Abstractions/IProcessRunner.cs
// Summary:
//   Defines the IProcessRunner contract.
//
// Responsibilities:
//   - Describe the contract exposed by IProcessRunner
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Adb.Abstractions;

public interface IProcessRunner
{
    Task<(int exitCode, string stdout, string stderr)> RunAsync(
        string fileName,
        string arguments,
        int timeoutMs = 30_000,
        CancellationToken ct = default);
}