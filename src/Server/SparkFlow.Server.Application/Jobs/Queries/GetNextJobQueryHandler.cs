// -----------------------------------------------------------------------------
// File: GetNextJobQueryHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Jobs/Queries/GetNextJobQueryHandler.cs
// Summary:
//   Implements the GetNextJobQueryHandler component.
//
// Responsibilities:
//   - Provide the implementation for GetNextJobQueryHandler
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SparkFlow.Server.Contracts.Jobs.Responses;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Server.Domain.Jobs;
using SparkFlow.Shared.Configuration.Options;
using SparkFlow.Shared.Core.Results;
using SparkFlow.Shared.Core.Time;

namespace SparkFlow.Server.Application.Jobs.Queries;

public sealed class GetNextJobQueryHandler : IRequestHandler<GetNextJobQuery, ServiceResult<GetNextJobResponse>>
{
	private readonly IJobRepository _jobRepository;

	private readonly IClock _clock;

	private readonly JobDispatchOptions _jobDispatchOptions;

	private readonly ILogger<GetNextJobQueryHandler> _logger;

	public GetNextJobQueryHandler(IJobRepository jobRepository, IClock clock, IOptions<JobDispatchOptions> jobDispatchOptions, ILogger<GetNextJobQueryHandler> logger)
	{
		_jobRepository = jobRepository;
		_clock = clock;
		_jobDispatchOptions = jobDispatchOptions.Value;
		_logger = logger;
	}

	public async Task<ServiceResult<GetNextJobResponse>> Handle(GetNextJobQuery query, CancellationToken cancellationToken)
	{
		if (query.AuthenticatedAgentId == Guid.Empty)
		{
			return ServiceResult<GetNextJobResponse>.Failure(ServiceError.Validation("The authenticated Agent identifier is required."));
		}
		_logger.LogDebug("Processing job request for authenticated AgentId: {AgentId}", query.AuthenticatedAgentId);
		DateTimeOffset utcNow = _clock.UtcNowOffset;
		await RecoverExpiredAssignmentsAsync(utcNow, cancellationToken);
		AutomationJob? assignedJob = await _jobRepository.GetAssignedToAgentAsync(query.AuthenticatedAgentId, cancellationToken);
		if (assignedJob != null)
		{
			_logger.LogInformation("Returning already assigned job. JobId: {JobId}, AgentId: {AgentId}", assignedJob.JobId, query.AuthenticatedAgentId);
			return ServiceResult.Success(CreateJobResponse(assignedJob));
		}
		AutomationJob? nextPendingJob = await _jobRepository.GetNextPendingForAgentAsync(query.AuthenticatedAgentId, cancellationToken);
		if (nextPendingJob != null)
		{
			nextPendingJob.AssignTo(query.AuthenticatedAgentId, utcNow, TimeSpan.FromSeconds(_jobDispatchOptions.AssignmentLeaseSeconds));
			await _jobRepository.SaveChangesAsync(cancellationToken);
			_logger.LogInformation("Assigned job to agent. JobId: {JobId}, AgentId: {AgentId}", nextPendingJob.JobId, query.AuthenticatedAgentId);
			return ServiceResult.Success(CreateJobResponse(nextPendingJob));
		}
		GetNextJobResponse response = new GetNextJobResponse
		{
			HasJob = false,
			RetryAfterSeconds = _jobDispatchOptions.NoJobRetryAfterSeconds
		};
		return ServiceResult.Success(response);
	}

	private async Task RecoverExpiredAssignmentsAsync(DateTimeOffset utcNow, CancellationToken cancellationToken)
	{
		IReadOnlyList<AutomationJob> expiredJobs = await _jobRepository.GetExpiredAssignedAsync(utcNow, cancellationToken);
		if (expiredJobs.Count == 0)
		{
			return;
		}
		foreach (AutomationJob expiredJob in expiredJobs)
		{
			_logger.LogWarning("Re-queuing expired job assignment. JobId: {JobId}, PreviousAgentId: {AgentId}, LeaseExpiredAtUtc: {LeaseExpiredAtUtc}", expiredJob.JobId, expiredJob.AssignedAgentId, expiredJob.LeaseExpiresAtUtc);
			expiredJob.RequeueForRetry();
		}
		await _jobRepository.SaveChangesAsync(cancellationToken);
	}

	private static GetNextJobResponse CreateJobResponse(AutomationJob job)
	{
		return new GetNextJobResponse
		{
			HasJob = true,
			JobId = job.JobId,
			ModuleName = job.ModuleName,
			TaskName = job.TaskName,
			PayloadJson = job.PayloadJson,
			AssignedAtUtc = job.AssignedAtUtc?.UtcDateTime
		};
	}
}
