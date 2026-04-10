// -----------------------------------------------------------------------------
// File: ExceptionHandlingMiddleware.cs
// Path: ./src/Server/SparkFlow.Server.Api/Middlewares/ExceptionHandlingMiddleware.cs
// Summary:
//   Implements the ExceptionHandlingMiddleware component.
//
// Responsibilities:
//   - Provide the implementation for ExceptionHandlingMiddleware
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SparkFlow.Server.Application.Common.Exceptions;

namespace SparkFlow.Server.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
	private readonly RequestDelegate _next;

	private readonly ILogger<ExceptionHandlingMiddleware> _logger;

	public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		try
		{
			await _next(context);
		}
		catch (RequestValidationException ex)
		{
			_logger.LogWarning(ex, "Validation error occurred while processing request. CorrelationId: {CorrelationId}, Path: {Path}", context.TraceIdentifier, context.Request.Path);
			if (context.Response.HasStarted)
			{
				throw;
			}
			context.Response.Clear();
			context.Response.StatusCode = 400;
			context.Response.ContentType = "application/problem+json";
			ProblemDetails problemDetails = new ProblemDetails
			{
				Title = "One or more validation errors occurred.",
				Detail = "The request payload did not pass validation.",
				Status = 400,
				Instance = context.Request.Path,
				Type = "https://httpstatuses.com/400"
			};
			problemDetails.Extensions["traceId"] = context.TraceIdentifier;
			problemDetails.Extensions["errors"] = ex.Errors;
			await context.Response.WriteAsJsonAsync(problemDetails);
		}
		catch (UnauthorizedAccessException exception)
		{
			_logger.LogWarning(exception, "Unauthorized request. CorrelationId: {CorrelationId}, Path: {Path}", context.TraceIdentifier, context.Request.Path);
			if (context.Response.HasStarted)
			{
				throw;
			}
			context.Response.Clear();
			context.Response.StatusCode = 401;
			context.Response.ContentType = "application/problem+json";
			ProblemDetails problemDetails2 = new ProblemDetails
			{
				Title = "The request is not authorized.",
				Detail = "The current request does not have valid authorization.",
				Status = 401,
				Instance = context.Request.Path,
				Type = "https://httpstatuses.com/401"
			};
			problemDetails2.Extensions["traceId"] = context.TraceIdentifier;
			await context.Response.WriteAsJsonAsync(problemDetails2);
		}
		catch (InvalidOperationException ex2)
		{
			_logger.LogWarning(ex2, "Invalid operation while processing request. CorrelationId: {CorrelationId}, Path: {Path}", context.TraceIdentifier, context.Request.Path);
			if (context.Response.HasStarted)
			{
				throw;
			}
			context.Response.Clear();
			context.Response.StatusCode = 400;
			context.Response.ContentType = "application/problem+json";
			ProblemDetails problemDetails3 = new ProblemDetails
			{
				Title = "The request could not be completed.",
				Detail = ex2.Message,
				Status = 400,
				Instance = context.Request.Path,
				Type = "https://httpstatuses.com/400"
			};
			problemDetails3.Extensions["traceId"] = context.TraceIdentifier;
			await context.Response.WriteAsJsonAsync(problemDetails3);
		}
		catch (Exception exception2)
		{
			_logger.LogError(exception2, "Unhandled exception occurred while processing request. CorrelationId: {CorrelationId}, Path: {Path}", context.TraceIdentifier, context.Request.Path);
			if (context.Response.HasStarted)
			{
				throw;
			}
			context.Response.Clear();
			context.Response.StatusCode = 500;
			context.Response.ContentType = "application/problem+json";
			ProblemDetails problemDetails4 = new ProblemDetails
			{
				Title = "An unexpected server error occurred.",
				Detail = "The request could not be completed because an internal server error occurred.",
				Status = 500,
				Instance = context.Request.Path,
				Type = "https://httpstatuses.com/500"
			};
			problemDetails4.Extensions["traceId"] = context.TraceIdentifier;
			await context.Response.WriteAsJsonAsync(problemDetails4);
		}
	}
}
