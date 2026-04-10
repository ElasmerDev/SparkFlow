// -----------------------------------------------------------------------------
// File: IAgentRepository.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Interfaces/IAgentRepository.cs
// Summary:
//   Implements the IAgentRepository component.
//
// Responsibilities:
//   - Provide the implementation for IAgentRepository
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SparkFlow.Server.Domain.Agents;

namespace SparkFlow.Server.Domain.Interfaces;

public interface IAgentRepository
{
	Task<Agent?> GetByIdAsync(Guid agentId, CancellationToken cancellationToken = default(CancellationToken));

	Task<Agent?> GetByAgentIdAsync(string agentId, CancellationToken cancellationToken = default(CancellationToken));

	Task<Agent?> GetByInstallationIdAsync(string installationId, CancellationToken cancellationToken = default(CancellationToken));

	Task<Agent?> GetByInstallationAndFingerprintAsync(string installationId, string machineFingerprint, CancellationToken cancellationToken = default(CancellationToken));

	Task<Agent?> GetByAuthTokenHashAsync(string authTokenHash, CancellationToken cancellationToken = default(CancellationToken));

	Task<IReadOnlyList<Agent>> GetAllAsync(CancellationToken cancellationToken = default(CancellationToken));

	Task AddAsync(Agent agent, CancellationToken cancellationToken = default(CancellationToken));

	Task SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken));
}
