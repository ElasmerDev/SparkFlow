// -----------------------------------------------------------------------------
// File: JobsController.cs
// Path: ./src/Server/SparkFlow.Server.Api/Controllers/JobsController.cs
// Summary:
//   Implements the JobsController component.
//
// Responsibilities:
//   - Provide the implementation for JobsController
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SparkFlow.Server.Api.Extensions;
using SparkFlow.Server.Application.Jobs.Commands;
using SparkFlow.Server.Application.Jobs.Queries;
using SparkFlow.Server.Contracts.Jobs.Requests;
using SparkFlow.Server.Contracts.Jobs.Responses;

namespace SparkFlow.Server.Api.Controllers;

[ApiController]
[Route("api/jobs")]
[Authorize(Policy = "AgentRuntime")]
public sealed class JobsController : ControllerBase
{
	private readonly IMediator _mediator;

	private readonly ILogger<JobsController> _logger;

	public JobsController(IMediator mediator, ILogger<JobsController> logger)
	{
		_mediator = mediator;
		_logger = logger;
	}

	[HttpPost("next")]
	[ProducesResponseType(typeof(GetNextJobResponse), 200)]
	public async Task<IActionResult> GetNextJob([FromBody] GetNextJobRequest request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			return BadRequest("Request body is required.");
		}
		Guid authenticatedAgentId = base.User.GetRequiredAgentId();
		if (request.AgentId != Guid.Empty && request.AgentId != authenticatedAgentId)
		{
			_logger.LogWarning("Rejected job polling request with mismatched AgentId. AuthenticatedAgentId: {AuthenticatedAgentId}, RequestAgentId: {RequestAgentId}", authenticatedAgentId, request.AgentId);
			return Forbid();
		}
		_logger.LogDebug("Job polling request received. AgentId: {AgentId}", authenticatedAgentId);
		return (await _mediator.Send(new GetNextJobQuery(request, authenticatedAgentId), cancellationToken)).ToActionResult(this);
	}

	[HttpPost("result")]
	[ProducesResponseType(typeof(ReportJobResultResponse), 200)]
	public async Task<IActionResult> ReportJobResult([FromBody] ReportJobResultRequest request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			return BadRequest("Request body is required.");
		}
		Guid authenticatedAgentId = base.User.GetRequiredAgentId();
		if (request.AgentId != Guid.Empty && request.AgentId != authenticatedAgentId)
		{
			_logger.LogWarning("Rejected job result report with mismatched AgentId. AuthenticatedAgentId: {AuthenticatedAgentId}, RequestAgentId: {RequestAgentId}", authenticatedAgentId, request.AgentId);
			return Forbid();
		}
		_logger.LogDebug("Job result received. JobId: {JobId}, AgentId: {AgentId}, Status: {Status}", request.JobId, authenticatedAgentId, request.Status);
		return (await _mediator.Send(new ReportJobResultCommand(request, authenticatedAgentId), cancellationToken)).ToActionResult(this);
	}
}
