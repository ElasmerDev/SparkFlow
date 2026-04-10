// -----------------------------------------------------------------------------
// File: ReportJobResultCommandHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Jobs/Commands/ReportJobResultCommandHandler.cs
// Summary:
//   Implements the ReportJobResultCommandHandler component.
//
// Responsibilities:
//   - Provide the implementation for ReportJobResultCommandHandler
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
using SparkFlow.Server.Contracts.Jobs.Requests;
using SparkFlow.Server.Contracts.Jobs.Responses;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Server.Domain.Jobs;
using SparkFlow.Shared.Core.Results;
using SparkFlow.Shared.Core.Time;

namespace SparkFlow.Server.Application.Jobs.Commands;

public sealed class ReportJobResultCommandHandler : IRequestHandler<ReportJobResultCommand, ServiceResult<ReportJobResultResponse>>
{
	private readonly IJobRepository _jobRepository;

	private readonly IClock _clock;

	private readonly ILogger<ReportJobResultCommandHandler> _logger;

	public ReportJobResultCommandHandler(IJobRepository jobRepository, IClock clock, ILogger<ReportJobResultCommandHandler> logger)
	{
		_jobRepository = jobRepository;
		_clock = clock;
		_logger = logger;
	}

	public async Task<ServiceResult<ReportJobResultResponse>> Handle(ReportJobResultCommand command, CancellationToken cancellationToken)
	{
		if (command.AuthenticatedAgentId == Guid.Empty)
		{
			return ServiceResult<ReportJobResultResponse>.Failure(ServiceError.Validation("The authenticated Agent identifier is required."));
		}
		ReportJobResultRequest request = command.Request;
		if (request.JobId == Guid.Empty)
		{
			return ServiceResult<ReportJobResultResponse>.Failure(ServiceError.Validation("The job identifier is required."));
		}
		if (string.IsNullOrWhiteSpace(request.Status))
		{
			return ServiceResult<ReportJobResultResponse>.Failure(ServiceError.Validation("The job status is required."));
		}
		AutomationJob? job = await _jobRepository.GetByIdAsync(request.JobId, cancellationToken);
		if (job == null)
		{
			return ServiceResult<ReportJobResultResponse>.Failure(ServiceError.NotFound("The job could not be found."));
		}
		if (!job.IsAssignedTo(command.AuthenticatedAgentId))
		{
			return ServiceResult<ReportJobResultResponse>.Failure(ServiceError.Conflict("The job is not assigned to the authenticated Agent."));
		}
		if (job.Status != JobStatus.Assigned)
		{
			return ServiceResult<ReportJobResultResponse>.Failure(ServiceError.Conflict("The job is no longer accepting execution results."));
		}
		if (job.IsLeaseExpired(_clock.UtcNowOffset))
		{
			return ServiceResult<ReportJobResultResponse>.Failure(ServiceError.Conflict("The job assignment has expired and must be re-acquired."));
		}
		DateTimeOffset startedAtUtc = NormalizeUtc(request.StartedAtUtc);
		DateTimeOffset completedAtUtc = NormalizeUtc(request.CompletedAtUtc);
		if (completedAtUtc < startedAtUtc)
		{
			return ServiceResult<ReportJobResultResponse>.Failure(ServiceError.Validation("CompletedAtUtc must be greater than or equal to StartedAtUtc."));
		}
		switch (request.Status.Trim().ToLowerInvariant())
		{
		case "succeeded":
			job.MarkSucceeded(command.AuthenticatedAgentId, startedAtUtc, completedAtUtc, request.OutputJson);
			break;
		case "failed":
			job.MarkFailed(command.AuthenticatedAgentId, startedAtUtc, completedAtUtc, request.ErrorMessage, request.OutputJson);
			break;
		case "cancelled":
			job.MarkFailed(command.AuthenticatedAgentId, startedAtUtc, completedAtUtc, request.ErrorMessage, request.OutputJson, JobStatus.Cancelled);
			break;
		default:
			return ServiceResult<ReportJobResultResponse>.Failure(ServiceError.Validation("Unsupported job status."));
		}
		await _jobRepository.SaveChangesAsync(cancellationToken);
		_logger.LogInformation("Job result received. JobId: {JobId}, AgentId: {AgentId}, Status: {Status}", request.JobId, command.AuthenticatedAgentId, request.Status);
		if (!string.IsNullOrWhiteSpace(request.ErrorMessage))
		{
			_logger.LogWarning("Job failed. JobId: {JobId}, Error: {Error}", request.JobId, request.ErrorMessage);
		}
		ReportJobResultResponse response = new ReportJobResultResponse
		{
			Accepted = true,
			ReasonCode = null,
			Message = "Job result accepted."
		};
		return ServiceResult.Success(response);
	}

	private static DateTimeOffset NormalizeUtc(DateTime value)
	{
		DateTimeKind kind = value.Kind;
		if (1 == 0)
		{
		}
		DateTime dateTime = ((kind != DateTimeKind.Unspecified) ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc));
		if (1 == 0)
		{
		}
		DateTime dateTime2 = dateTime;
		return new DateTimeOffset(dateTime2);
	}
}
