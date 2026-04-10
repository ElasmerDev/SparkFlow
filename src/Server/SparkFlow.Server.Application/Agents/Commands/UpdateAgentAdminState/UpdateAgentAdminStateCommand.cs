// -----------------------------------------------------------------------------
// File: UpdateAgentAdminStateCommand.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Commands/UpdateAgentAdminState/UpdateAgentAdminStateCommand.cs
// Summary:
//   Implements the UpdateAgentAdminStateCommand component.
//
// Responsibilities:
//   - Provide the implementation for UpdateAgentAdminStateCommand
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using MediatR;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Agents.Commands.UpdateAgentAdminState;

public sealed class UpdateAgentAdminStateCommand : IRequest<ServiceResult<AgentDto>>, IBaseRequest
{
	public Guid AgentId { get; }

	public string TargetAdminState { get; }

	public UpdateAgentAdminStateCommand(Guid agentId, string targetAdminState)
	{
		AgentId = agentId;
		TargetAdminState = targetAdminState;
	}
}
