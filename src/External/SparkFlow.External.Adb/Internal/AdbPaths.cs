// -----------------------------------------------------------------------------
// File: AdbPaths.cs
// Path: ./src/External/SparkFlow.External.Adb/Internal/AdbPaths.cs
// Summary:
//   Implements the AdbPaths component.
//
// Responsibilities:
//   - Provide the implementation for AdbPaths
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

namespace SparkFlow.External.Adb.Internal;

internal sealed class AdbPaths
{
    public required string BundledDir { get; init; }
    public required string RuntimeDir { get; init; }
    public required string AdbExeName { get; init; }
    public required string VersionFileName { get; init; }

    public string RuntimeAdbExe => Path.Combine(RuntimeDir, AdbExeName);
    public string RuntimeVersionFile => Path.Combine(RuntimeDir, VersionFileName);
}
