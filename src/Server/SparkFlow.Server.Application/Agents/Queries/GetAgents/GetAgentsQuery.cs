// -----------------------------------------------------------------------------
// File: GetAgentsQuery.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Queries/GetAgents/GetAgentsQuery.cs
// Summary:
//   Implements the GetAgentsQuery component.
//
// Responsibilities:
//   - Provide the implementation for GetAgentsQuery
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using MediatR;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Agents.Queries.GetAgents;

public sealed class GetAgentsQuery : IRequest<ServiceResult<List<AgentDto>>>, IBaseRequest
{
}
