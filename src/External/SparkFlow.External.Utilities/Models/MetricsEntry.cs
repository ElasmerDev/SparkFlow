// -----------------------------------------------------------------------------
// File: MetricsEntry.cs
// Path: ./src/External/SparkFlow.External.Utilities/Models/MetricsEntry.cs
// Summary:
//   Implements the MetricsEntry component.
//
// Responsibilities:
//   - Provide the implementation for MetricsEntry
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.External.Utilities.Types;

namespace SparkFlow.External.Utilities.Models;

public class MetricsEntry
{
    public string Key { get; set; }
    public int Passes { get; set; }
    public int Fails { get; set; }
    public MetricsTypes Type { get; set; }

    public MetricsEntry()
    {
        Key = string.Empty;
        Passes = 0;
        Fails = 0;
        Type = MetricsTypes.IMAGE; // Make sure you have a default value.
    }
}