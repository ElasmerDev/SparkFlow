// -----------------------------------------------------------------------------
// File: AdminApiClient.cs
// Path: ./src/Admin/SparkFlow.Admin.ServerClient/AdminApiClient.cs
// Summary:
//   Implements the AdminApiClient component.
//
// Responsibilities:
//   - Provide the implementation for AdminApiClient
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Threading;
using System.Threading.Tasks;

namespace SparkFlow.Admin.ServerClient;

public sealed class AdminApiClient
{
	public Task<string> GetDashboardSnapshotAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return Task.FromResult("Dashboard snapshot placeholder");
	}
}
