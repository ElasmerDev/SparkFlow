// -----------------------------------------------------------------------------
// File: AgentRepository.cs
// Path: ./src/Server/SparkFlow.Server.Infrastructure/Repositories/AgentRepository.cs
// Summary:
//   Implements the AgentRepository component.
//
// Responsibilities:
//   - Provide the implementation for AgentRepository
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SparkFlow.Server.Domain.Agents;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Server.Infrastructure.Persistence;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.Infrastructure.Repositories;

public sealed class AgentRepository : IAgentRepository
{
	private readonly AppDbContext _dbContext;

	public AgentRepository(AppDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public Task<AgentEntity?> GetByIdAsync(Guid agentId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _dbContext.Agents.SingleOrDefaultAsync((AgentEntity x) => x.AgentId == agentId, cancellationToken);
	}

	public Task<AgentEntity?> GetByAgentIdAsync(string agentId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _dbContext.Agents.SingleOrDefaultAsync((AgentEntity x) => x.InstallationId == agentId, cancellationToken);
	}

	public Task<AgentEntity?> GetByInstallationIdAsync(string installationId, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _dbContext.Agents.SingleOrDefaultAsync((AgentEntity x) => x.InstallationId == installationId, cancellationToken);
	}

	public Task<AgentEntity?> GetByInstallationAndFingerprintAsync(string installationId, string machineFingerprint, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _dbContext.Agents.SingleOrDefaultAsync((AgentEntity x) => x.InstallationId == installationId && x.MachineFingerprint == machineFingerprint, cancellationToken);
	}

	public Task<AgentEntity?> GetByAuthTokenHashAsync(string authTokenHash, CancellationToken cancellationToken = default(CancellationToken))
	{
		return _dbContext.Agents.SingleOrDefaultAsync((AgentEntity x) => x.AgentAuthTokenHash == authTokenHash, cancellationToken);
	}

	public async Task<IReadOnlyList<AgentEntity>> GetAllAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return await _dbContext.Agents.OrderBy((AgentEntity x) => x.DisplayName).ToListAsync(cancellationToken);
	}

	public async Task AddAsync(AgentEntity agent, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _dbContext.Agents.AddAsync(agent, cancellationToken);
	}

	public Task SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return _dbContext.SaveChangesAsync(cancellationToken);
	}
}
