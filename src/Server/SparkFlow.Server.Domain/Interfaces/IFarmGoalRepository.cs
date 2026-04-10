// -----------------------------------------------------------------------------
// File: IFarmGoalRepository.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Interfaces/IFarmGoalRepository.cs
// Summary:
//   Defines persistence operations for farm goals.
// -----------------------------------------------------------------------------
using SparkFlow.Server.Domain.Farms;

namespace SparkFlow.Server.Domain.Interfaces;

public interface IFarmGoalRepository
{
    Task<FarmGoal?> GetActiveByFarmIdAsync(Guid farmId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FarmGoal>> GetByFarmIdAsync(Guid farmId, CancellationToken cancellationToken = default);

    Task AddAsync(FarmGoal goal, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
