// -----------------------------------------------------------------------------
// File: CorrelationMiddleware.cs
// Path: ./src/Server/SparkFlow.Server.Api/Middlewares/CorrelationMiddleware.cs
// Summary:
//   Implements the CorrelationMiddleware component.
//
// Responsibilities:
//   - Provide the implementation for CorrelationMiddleware
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace SparkFlow.Server.Api.Middlewares;

public sealed class CorrelationMiddleware
{
	private const string HeaderName = "X-Correlation-Id";

	private readonly RequestDelegate _next;

	private readonly ILogger<CorrelationMiddleware> _logger;

	public CorrelationMiddleware(RequestDelegate next, ILogger<CorrelationMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		string correlationId = GetOrCreateCorrelationId(context);
		context.Items["X-Correlation-Id"] = correlationId;
		context.TraceIdentifier = correlationId;
		context.Response.Headers["X-Correlation-Id"] = correlationId;
		using (_logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
		{
			await _next(context);
		}
	}

	private static string GetOrCreateCorrelationId(HttpContext context)
	{
		if (context.Request.Headers.TryGetValue("X-Correlation-Id", out var value) && !string.IsNullOrWhiteSpace(value))
		{
			return value.ToString();
		}
		return Activity.Current?.Id ?? Guid.NewGuid().ToString("N");
	}
}
