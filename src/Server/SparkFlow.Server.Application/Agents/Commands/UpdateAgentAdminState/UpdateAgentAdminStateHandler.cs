// -----------------------------------------------------------------------------
// File: UpdateAgentAdminStateHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Commands/UpdateAgentAdminState/UpdateAgentAdminStateHandler.cs
// Summary:
//   Implements the UpdateAgentAdminStateHandler component.
//
// Responsibilities:
//   - Provide the implementation for UpdateAgentAdminStateHandler
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Server.Domain.Agents;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.Application.Agents.Commands.UpdateAgentAdminState;

public sealed class UpdateAgentAdminStateHandler : IRequestHandler<UpdateAgentAdminStateCommand, ServiceResult<AgentDto>>
{
	private readonly IAgentRepository _repository;

	private readonly ILogger<UpdateAgentAdminStateHandler> _logger;

	public UpdateAgentAdminStateHandler(IAgentRepository repository, ILogger<UpdateAgentAdminStateHandler> logger)
	{
		_repository = repository;
		_logger = logger;
	}

	public async Task<ServiceResult<AgentDto>> Handle(UpdateAgentAdminStateCommand request, CancellationToken cancellationToken)
	{
		if (request.AgentId == Guid.Empty)
		{
			return ServiceResult<AgentDto>.Failure(ServiceError.Validation("AgentId is required."));
		}
		if (!Enum.TryParse<AgentAdminState>(request.TargetAdminState, ignoreCase: true, out var targetState))
		{
			return ServiceResult<AgentDto>.Failure(ServiceError.Validation("Target admin state is invalid."));
		}
		AgentEntity? agent = await _repository.GetByIdAsync(request.AgentId, cancellationToken);
		if (agent == null)
		{
			return ServiceResult<AgentDto>.Failure(ServiceError.NotFound("Agent was not found."));
		}
		agent.SetAdminState(targetState);
		await _repository.SaveChangesAsync(cancellationToken);
		_logger.LogInformation("Agent admin state updated. AgentId: {AgentId}, NewState: {NewState}", agent.AgentId, agent.AdminState);
		return ServiceResult.Success(new AgentDto
		{
			AgentId = agent.AgentId,
			InstallationId = agent.InstallationId,
			DisplayName = agent.DisplayName,
			HostName = agent.HostName,
			ProtocolVersion = agent.ProtocolVersion,
			IsOnline = agent.IsOnline,
			LastSeen = agent.LastSeen.UtcDateTime,
			CreatedAtUtc = agent.CreatedAt,
			AdminState = agent.AdminState.ToString(),
			TrustState = agent.TrustState.ToString(),
			RuntimeState = agent.RuntimeState.ToString()
		});
	}
}
