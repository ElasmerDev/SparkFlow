// -----------------------------------------------------------------------------
// File: IJobRepository.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Interfaces/IJobRepository.cs
// Summary:
//   Defines the IJobRepository contract.
//
// Responsibilities:
//   - Describe the contract exposed by IJobRepository
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SparkFlow.Server.Domain.Jobs;

namespace SparkFlow.Server.Domain.Interfaces;

public interface IJobRepository
{
    Task<AutomationJob?> GetByIdAsync(Guid jobId, CancellationToken cancellationToken = default);

    Task<AutomationJob?> GetAssignedToAgentAsync(Guid agentId, CancellationToken cancellationToken = default);

    Task<AutomationJob?> GetNextPendingForAgentAsync(Guid agentId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AutomationJob>> GetExpiredAssignedAsync(
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsForTargetAgentAsync(
        Guid targetAgentId,
        string moduleName,
        string taskName,
        CancellationToken cancellationToken = default);

    Task AddAsync(AutomationJob job, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
