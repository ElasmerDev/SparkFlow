// -----------------------------------------------------------------------------
// File: FarmSnapshotRepository.cs
// Path: ./src/Server/SparkFlow.Server.Infrastructure/Repositories/FarmSnapshotRepository.cs
// Summary:
//   Implements persistence operations for farm snapshots.
// -----------------------------------------------------------------------------
using Microsoft.EntityFrameworkCore;
using SparkFlow.Server.Domain.Farms;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Server.Infrastructure.Persistence;

namespace SparkFlow.Server.Infrastructure.Repositories;

public sealed class FarmSnapshotRepository : IFarmSnapshotRepository
{
    private readonly AppDbContext _dbContext;

    public FarmSnapshotRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<FarmSnapshot?> GetLatestByFarmIdAsync(Guid farmId, CancellationToken cancellationToken = default)
        => _dbContext.FarmSnapshots
            .Where(snapshot => snapshot.FarmId == farmId)
            .OrderByDescending(snapshot => snapshot.CapturedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public Task AddAsync(FarmSnapshot snapshot, CancellationToken cancellationToken = default)
        => _dbContext.FarmSnapshots.AddAsync(snapshot, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);
}
