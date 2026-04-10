// -----------------------------------------------------------------------------
// File: IFarmSnapshotRepository.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Interfaces/IFarmSnapshotRepository.cs
// Summary:
//   Defines persistence operations for farm snapshots.
// -----------------------------------------------------------------------------
using SparkFlow.Server.Domain.Farms;

namespace SparkFlow.Server.Domain.Interfaces;

public interface IFarmSnapshotRepository
{
    Task<FarmSnapshot?> GetLatestByFarmIdAsync(Guid farmId, CancellationToken cancellationToken = default);

    Task AddAsync(FarmSnapshot snapshot, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
