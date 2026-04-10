// -----------------------------------------------------------------------------
// File: ActionResultExtensions.cs
// Path: ./src/Server/SparkFlow.Server.Api/Extensions/ActionResultExtensions.cs
// Summary:
//   Implements the ActionResultExtensions component.
//
// Responsibilities:
//   - Provide the implementation for ActionResultExtensions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using Microsoft.AspNetCore.Mvc;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Api.Extensions;

public static class ActionResultExtensions
{
	public static IActionResult ToActionResult<T>(this ServiceResult<T> result, ControllerBase controller)
	{
		ArgumentNullException.ThrowIfNull(result, "result");
		ArgumentNullException.ThrowIfNull(controller, "controller");
		if (result.IsSuccess)
		{
			return controller.Ok(result.Value);
		}
		return CreateProblemResult(GetRequiredError(result), controller);
	}

	public static IActionResult ToActionResult(this ServiceResult result, ControllerBase controller)
	{
		ArgumentNullException.ThrowIfNull(result, "result");
		ArgumentNullException.ThrowIfNull(controller, "controller");
		if (result.IsSuccess)
		{
			return controller.Ok();
		}
		return CreateProblemResult(GetRequiredError(result), controller);
	}

	private static ServiceError GetRequiredError(ServiceResult result)
	{
		return result.Error ?? new ServiceError("unknown_error", "Request processing failed.");
	}

	private static IActionResult CreateProblemResult(ServiceError error, ControllerBase controller)
	{
		string code = error.Code;
		if (1 == 0)
		{
		}
		int num = code switch
		{
			"validation_error" => 400, 
			"installation_id_required" => 400, 
			"machine_fingerprint_required" => 400, 
			"protocol_version_required" => 400, 
			"worker_auth_token_required" => 400, 
			"not_found" => 404, 
			"conflict" => 409, 
			"installation_conflict" => 409, 
			"unauthorized" => 401, 
			_ => 500, 
		};
		if (1 == 0)
		{
		}
		int value = num;
		ProblemDetails problemDetails = new ProblemDetails
		{
			Title = "Request processing failed.",
			Detail = error.Message,
			Status = value,
			Instance = controller.HttpContext.Request.Path,
			Type = $"https://httpstatuses.com/{value}"
		};
		problemDetails.Extensions["errorCode"] = error.Code;
		problemDetails.Extensions["traceId"] = controller.HttpContext.TraceIdentifier;
		return new ObjectResult(problemDetails)
		{
			StatusCode = value
		};
	}
}
