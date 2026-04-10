// -----------------------------------------------------------------------------
// File: GetNextJobQuery.cs
// Path: ./src/Server/SparkFlow.Server.Application/Jobs/Queries/GetNextJobQuery.cs
// Summary:
//   Implements the GetNextJobQuery component.
//
// Responsibilities:
//   - Provide the implementation for GetNextJobQuery
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using MediatR;
using SparkFlow.Server.Contracts.Jobs.Requests;
using SparkFlow.Server.Contracts.Jobs.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Jobs.Queries;

public sealed record GetNextJobQuery : IRequest<ServiceResult<GetNextJobResponse>>, IBaseRequest
{
	public GetNextJobRequest Request { get; }

	public Guid AuthenticatedAgentId { get; }

	public GetNextJobQuery(GetNextJobRequest request, Guid authenticatedAgentId)
	{
		Request = request;
		AuthenticatedAgentId = authenticatedAgentId;
	}
}
