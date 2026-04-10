// -----------------------------------------------------------------------------
// File: PortScannerOptions.cs
// Path: ./src/External/SparkFlow.External.Utilities/Options/PortScannerOptions.cs
// Summary:
//   Implements the PortScannerOptions component.
//
// Responsibilities:
//   - Provide the implementation for PortScannerOptions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Utilities.Options
{
    public class PortScannerOptions
    {
        public bool AllowAggressiveReclaim { get; set; } = false;
        public int MaxRetries { get; set; } = 2;
        public int RetryDelayMs { get; set; } = 500;

        public int FreePortStart { get; set; } = 5000;
        public int FreePortEnd { get; set; } = 65000;
    }
}