// -----------------------------------------------------------------------------
// File: IAdbMapping.cs
// Path: ./src/External/SparkFlow.External.Adb/Abstractions/IAdbMapping.cs
// Summary:
//   Defines the IAdbMapping contract.
//
// Responsibilities:
//   - Describe the contract exposed by IAdbMapping
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Adb.Abstractions;

public interface IAdbMapping
{
    Task<IReadOnlyDictionary<int, string>> BuildMappingAsync(
        IReadOnlyList<int> instanceIds,
        Func<int, Task> launchInstanceAsync,
        Func<int, Task> stopInstanceAsync,
        CancellationToken ct);

    Task<string> ResolveSerialForInstanceAsync(
        int instanceId,
        Func<int, Task> launchInstanceAsync,
        Func<int, Task> stopInstanceAsync,
        CancellationToken ct);
}