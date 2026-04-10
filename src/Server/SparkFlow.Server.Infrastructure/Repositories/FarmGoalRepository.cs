// -----------------------------------------------------------------------------
// File: FarmGoalRepository.cs
// Path: ./src/Server/SparkFlow.Server.Infrastructure/Repositories/FarmGoalRepository.cs
// Summary:
//   Implements persistence operations for farm goals.
// -----------------------------------------------------------------------------
using Microsoft.EntityFrameworkCore;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Domain.Farms;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Server.Infrastructure.Persistence;

namespace SparkFlow.Server.Infrastructure.Repositories;

public sealed class FarmGoalRepository : IFarmGoalRepository
{
    private readonly AppDbContext _dbContext;

    public FarmGoalRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<FarmGoal?> GetActiveByFarmIdAsync(Guid farmId, CancellationToken cancellationToken = default)
        => _dbContext.FarmGoals
            .Where(goal => goal.FarmId == farmId && goal.Status == FarmGoalStatus.Active)
            .OrderByDescending(goal => goal.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<FarmGoal>> GetByFarmIdAsync(Guid farmId, CancellationToken cancellationToken = default)
        => await _dbContext.FarmGoals
            .Where(goal => goal.FarmId == farmId)
            .OrderByDescending(goal => goal.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public Task AddAsync(FarmGoal goal, CancellationToken cancellationToken = default)
        => _dbContext.FarmGoals.AddAsync(goal, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);
}
