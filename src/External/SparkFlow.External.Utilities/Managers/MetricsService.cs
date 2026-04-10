// -----------------------------------------------------------------------------
// File: MetricsService.cs
// Path: ./src/External/SparkFlow.External.Utilities/Managers/MetricsService.cs
// Summary:
//   Implements the MetricsService component.
//
// Responsibilities:
//   - Provide the implementation for MetricsService
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.External.Utilities.Models;

namespace SparkFlow.External.Utilities.Managers;

/// <summary>
/// Metrics collection service.
/// Note: The original implementation was not available in the source package.
/// This service is intentionally non-functional to avoid false assumptions.
/// </summary>
public sealed class MetricsService
{
    private static readonly Lazy<MetricsService> _lazyInstance =
        new(() => new MetricsService());

    /// <summary>
    /// Legacy singleton instance (kept for compatibility).
    /// Prefer DI and your own metrics pipeline.
    /// </summary>
    public static MetricsService Instance => _lazyInstance.Value;

    private MetricsService() { }

    public Task<MetricsEntry[]> GetEntries() =>
        Task.FromResult(Array.Empty<MetricsEntry>());

    public Task WriteToFileAsync(MetricsEntry[] entries) =>
        throw new NotSupportedException("MetricsService is a stub in this package. Provide a real metrics implementation.");

    public void ProcessQueue() =>
        throw new NotSupportedException("MetricsService is a stub in this package. Provide a real metrics implementation.");
}