// -----------------------------------------------------------------------------
// File: PortDetail.cs
// Path: ./src/External/SparkFlow.External.Utilities/Infrastructure/Network/PortDetail.cs
// Summary:
//   Implements the PortDetail component.
//
// Responsibilities:
//   - Provide the implementation for PortDetail
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Utilities.Infrastructure.Network
{
    /// <summary>
    /// Represents the details of a network port and the associated process.
    /// </summary>
    public class PortDetail
    {
        public int Port { get; set; }
        public int ProcessId { get; set; }

        // Must be public so the scanner can populate it.
        public string ProcessName { get; set; } = string.Empty;

        // Renamed from Path to avoid conflict with System.IO.Path.
        public string ExecutablePath { get; set; } = string.Empty;

        public override string ToString()
            => $"Port: {Port}, PID: {ProcessId}, Name: {ProcessName}, Path: {ExecutablePath}";
    }
}