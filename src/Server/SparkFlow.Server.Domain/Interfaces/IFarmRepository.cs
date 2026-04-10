// -----------------------------------------------------------------------------
// File: IFarmRepository.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Interfaces/IFarmRepository.cs
// Summary:
//   Defines farm persistence operations.
// -----------------------------------------------------------------------------
using SparkFlow.Server.Domain.Farms;

namespace SparkFlow.Server.Domain.Interfaces;

public interface IFarmRepository
{
    Task<Farm?> GetByIdAsync(Guid farmId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Farm>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<bool> ExistsForAgentProfileAsync(
        Guid agentId,
        string profileId,
        CancellationToken cancellationToken = default);

    Task AddAsync(Farm farm, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
