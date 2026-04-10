// -----------------------------------------------------------------------------
// File: ReportJobResultCommand.cs
// Path: ./src/Server/SparkFlow.Server.Application/Jobs/Commands/ReportJobResultCommand.cs
// Summary:
//   Implements the ReportJobResultCommand component.
//
// Responsibilities:
//   - Provide the implementation for ReportJobResultCommand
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

namespace SparkFlow.Server.Application.Jobs.Commands;

public sealed record ReportJobResultCommand : IRequest<ServiceResult<ReportJobResultResponse>>, IBaseRequest
{
	public ReportJobResultRequest Request { get; }

	public Guid AuthenticatedAgentId { get; }

	public ReportJobResultCommand(ReportJobResultRequest request, Guid authenticatedAgentId)
	{
		Request = request;
		AuthenticatedAgentId = authenticatedAgentId;
	}
}
