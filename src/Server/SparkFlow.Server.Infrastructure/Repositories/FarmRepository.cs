// -----------------------------------------------------------------------------
// File: FarmRepository.cs
// Path: ./src/Server/SparkFlow.Server.Infrastructure/Repositories/FarmRepository.cs
// Summary:
//   Implements farm persistence operations.
// -----------------------------------------------------------------------------
using Microsoft.EntityFrameworkCore;
using SparkFlow.Server.Domain.Farms;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Server.Infrastructure.Persistence;

namespace SparkFlow.Server.Infrastructure.Repositories;

public sealed class FarmRepository : IFarmRepository
{
    private readonly AppDbContext _dbContext;

    public FarmRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Farm?> GetByIdAsync(Guid farmId, CancellationToken cancellationToken = default)
        => _dbContext.Farms.SingleOrDefaultAsync(farm => farm.FarmId == farmId, cancellationToken);

    public async Task<IReadOnlyList<Farm>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _dbContext.Farms
            .OrderByDescending(farm => farm.UpdatedAtUtc)
            .ThenBy(farm => farm.DisplayName)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsForAgentProfileAsync(
        Guid agentId,
        string profileId,
        CancellationToken cancellationToken = default)
        => _dbContext.Farms.AnyAsync(
            farm => farm.AgentId == agentId && farm.ProfileId == profileId,
            cancellationToken);

    public Task AddAsync(Farm farm, CancellationToken cancellationToken = default)
        => _dbContext.Farms.AddAsync(farm, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);
}
