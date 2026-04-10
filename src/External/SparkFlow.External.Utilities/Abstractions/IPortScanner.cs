// -----------------------------------------------------------------------------
// File: IPortScanner.cs
// Path: ./src/External/SparkFlow.External.Utilities/Abstractions/IPortScanner.cs
// Summary:
//   Defines the IPortScanner contract.
//
// Responsibilities:
//   - Describe the contract exposed by IPortScanner
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------

using SparkFlow.External.Utilities.Infrastructure.Network;

namespace SparkFlow.External.Utilities.Abstractions
{
    public interface IPortScanner
    {
        bool IsPortInUse(int port);

        (bool ok, PortDetail detail) TryGetPortDetail(int port);

        int FindFreePort(int startPort = 5000, int endPort = 65000);

        IReadOnlyDictionary<int, PortDetail> GetAllListeningPorts();
    }
}
