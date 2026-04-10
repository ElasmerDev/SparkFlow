// -----------------------------------------------------------------------------
// File: PortScanner.cs
// Path: ./src/External/SparkFlow.External.Utilities/Net/PortScanner.cs
// Summary:
//   Implements the PortScanner component.
//
// Responsibilities:
//   - Provide the implementation for PortScanner
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.External.Utilities.Abstractions;
using SparkFlow.External.Utilities.Infrastructure.Network;
using SparkFlow.External.Utilities.Options;

namespace SparkFlow.External.Utilities.Net
{
    public class PortScanner : IPortScanner
    {
        private readonly TcpService _tcp = new TcpService();
        private readonly PortScannerOptions _opts;

        public PortScanner(PortScannerOptions opts)
        {
            _opts = opts;
        }

        public bool IsPortInUse(int port) => _tcp.IsPortInUse(port);

        public (bool ok, PortDetail detail) TryGetPortDetail(int port)
        {
            var t = _tcp.GetPortDetails(port);
            return (t.Item1, t.Item2);
        }

        public int FindFreePort(int startPort = 5000, int endPort = 65000)
        {
            var s = startPort > 0 ? startPort : _opts.FreePortStart;
            var e = endPort > 0 ? endPort : _opts.FreePortEnd;
            return _tcp.FindFreePort(s, e);
        }

        public IReadOnlyDictionary<int, PortDetail> GetAllListeningPorts()
            => _tcp.GetAllListeningPorts();
    }
}
