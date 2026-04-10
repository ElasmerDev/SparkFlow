// -----------------------------------------------------------------------------
// File: MetricsPass.cs
// Path: ./src/External/SparkFlow.External.Utilities/Models/MetricsPass.cs
// Summary:
//   Implements the MetricsPass component.
//
// Responsibilities:
//   - Provide the implementation for MetricsPass
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.External.Utilities.Types;

namespace SparkFlow.External.Utilities.Models;

public class MetricsPass
{
    public string Key { get; set; }
    public bool Passed { get; set; }
    public MetricsTypes Type { get; set; }

    public MetricsPass()
    {
        Key = string.Empty;
        Passed = false;
        Type = MetricsTypes.IMAGE; // Make sure you have a default value. MetricsTypes.Unknown
    }
}