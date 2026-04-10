// -----------------------------------------------------------------------------
// File: AgentJobProcessor.cs
// Path: ./src/Agent/SparkFlow.Agent.WorkerService/AgentJobProcessor.cs
// Summary:
//   Executes dispatched jobs and reports their results back to the server.
// -----------------------------------------------------------------------------
extern alias AgentContracts;

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SparkFlow.Agent.Infrastructure;
using SparkFlow.Agent.Runtime;
using SparkFlow.Agent.ServerClient;
using SparkFlow.Server.Contracts.Jobs.Requests;
using SparkFlow.Server.Contracts.Jobs.Responses;
using SparkFlow.Shared.Core.Results;
using AgentCommand = AgentContracts::SparkFlow.Agent.Contracts.AgentCommand;
using AgentExecutionResult = AgentContracts::SparkFlow.Agent.Contracts.AgentExecutionResult;

namespace SparkFlow.Agent.WorkerService;

public sealed class AgentJobProcessor
{
	private readonly ServerApiClient _serverApiClient;

	private readonly RuntimeOrchestrator _runtimeOrchestrator;

	private readonly ILogger<AgentJobProcessor> _logger;

	public AgentJobProcessor(ServerApiClient serverApiClient, RuntimeOrchestrator runtimeOrchestrator, ILogger<AgentJobProcessor> logger)
	{
		_serverApiClient = serverApiClient;
		_runtimeOrchestrator = runtimeOrchestrator;
		_logger = logger;
	}

	public async Task ExecuteAndReportJobAsync(AgentIdentityState identityState, string workerAuthToken, GetNextJobResponse job, CancellationToken cancellationToken)
	{
		DateTime startedAtUtc = DateTime.UtcNow;
		AgentExecutionResult executionResult = await ExecuteJobAsync(job, cancellationToken);
		DateTime completedAtUtc = DateTime.UtcNow;

		ServiceResult<ReportJobResultResponse> reportResult = await _serverApiClient.ReportJobResultAsync(new ReportJobResultRequest
		{
			JobId = (job.JobId ?? Guid.Empty),
			AgentId = (identityState.AgentId ?? Guid.Empty),
			Status = executionResult.Status,
			StartedAtUtc = startedAtUtc,
			CompletedAtUtc = completedAtUtc,
			ErrorMessage = executionResult.ErrorMessage,
			OutputJson = executionResult.OutputJson
		}, workerAuthToken, cancellationToken);

		if (!reportResult.IsSuccess || reportResult.Value == null)
		{
			_logger.LogWarning("Job result reporting failed. JobId: {JobId}, ErrorCode: {ErrorCode}, ErrorMessage: {ErrorMessage}", job.JobId, reportResult.Error?.Code, reportResult.Error?.Message);
			return;
		}

		_logger.LogInformation("Job processed. JobId: {JobId}, Status: {Status}, Accepted: {Accepted}", job.JobId, executionResult.Status, reportResult.Value.Accepted);
	}

	private async Task<AgentExecutionResult> ExecuteJobAsync(GetNextJobResponse job, CancellationToken cancellationToken)
	{
		if (!job.JobId.HasValue || job.JobId == Guid.Empty)
		{
			return AgentExecutionResult.Failed("The server returned a job without a valid JobId.");
		}

		ServiceResult<AgentCommand> commandResult = TryCreateCommand(job);
		if (commandResult.IsFailure)
		{
			return AgentExecutionResult.Failed(commandResult.Error?.Message ?? "The server returned an invalid agent command.");
		}

		return await _runtimeOrchestrator.ExecuteAsync(commandResult.EnsureValue(), cancellationToken);
	}

	private static ServiceResult<AgentCommand> TryCreateCommand(GetNextJobResponse job)
	{
		if (string.IsNullOrWhiteSpace(job.ModuleName))
		{
			return ServiceResult<AgentCommand>.Failure(ServiceError.Validation("The server returned a job without ModuleName."));
		}

		if (string.IsNullOrWhiteSpace(job.TaskName))
		{
			return ServiceResult<AgentCommand>.Failure(ServiceError.Validation("The server returned a job without TaskName."));
		}

		ServiceResult<IReadOnlyDictionary<string, string>> argumentsResult = TryParseArguments(job.PayloadJson);
		if (argumentsResult.IsFailure)
		{
			return argumentsResult.ToFailure<AgentCommand>();
		}

		return ServiceResult.Success(new AgentCommand(job.ModuleName + "." + job.TaskName, argumentsResult.EnsureValue()));
	}

	private static ServiceResult<IReadOnlyDictionary<string, string>> TryParseArguments(string? payloadJson)
	{
		if (string.IsNullOrWhiteSpace(payloadJson))
		{
			return ServiceResult<IReadOnlyDictionary<string, string>>.Success(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
		}

		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(payloadJson);
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
			{
				return ServiceResult<IReadOnlyDictionary<string, string>>.Failure(ServiceError.Validation("Job payload must be a JSON object."));
			}

			Dictionary<string, string> arguments = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
			{
				string value = item.Value.ValueKind switch
				{
					JsonValueKind.String => item.Value.GetString() ?? string.Empty,
					JsonValueKind.Null => string.Empty,
					_ => item.Value.GetRawText()
				};

				arguments[item.Name] = value;
			}

			return ServiceResult<IReadOnlyDictionary<string, string>>.Success(arguments);
		}
		catch (JsonException ex)
		{
			return ServiceResult<IReadOnlyDictionary<string, string>>.Failure(ServiceError.Validation("Job payload is invalid JSON. " + ex.Message));
		}
	}
}
