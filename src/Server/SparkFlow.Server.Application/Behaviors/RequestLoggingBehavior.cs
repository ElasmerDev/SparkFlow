// -----------------------------------------------------------------------------
// File: RequestLoggingBehavior.cs
// Path: ./src/Server/SparkFlow.Server.Application/Behaviors/RequestLoggingBehavior.cs
// Summary:
//   Implements the RequestLoggingBehavior component.
//
// Responsibilities:
//   - Provide the implementation for RequestLoggingBehavior
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using SparkFlow.Server.Application.Common.Abstractions;

namespace SparkFlow.Server.Application.Behaviors;

public sealed class RequestLoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
	private readonly ILogger<RequestLoggingBehavior<TRequest, TResponse>> _logger;

	private readonly ICorrelationContextAccessor _correlationContextAccessor;

	public RequestLoggingBehavior(ILogger<RequestLoggingBehavior<TRequest, TResponse>> logger, ICorrelationContextAccessor correlationContextAccessor)
	{
		_logger = logger;
		_correlationContextAccessor = correlationContextAccessor;
	}

	public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
	{
		string requestName = typeof(TRequest).Name;
		string correlationId = _correlationContextAccessor.CorrelationId ?? string.Empty;
		Stopwatch stopwatch = Stopwatch.StartNew();
		_logger.LogInformation("Handling MediatR request: {RequestName}. CorrelationId: {CorrelationId}", requestName, correlationId);
		try
		{
			TResponse? response = await next();
			stopwatch.Stop();
			_logger.LogInformation("Handled MediatR request successfully: {RequestName} in {ElapsedMilliseconds} ms. CorrelationId: {CorrelationId}", requestName, stopwatch.ElapsedMilliseconds, correlationId);
			return response!;
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			stopwatch.Stop();
			_logger.LogError(exception, "Unhandled exception while handling MediatR request: {RequestName} after {ElapsedMilliseconds} ms. CorrelationId: {CorrelationId}", requestName, stopwatch.ElapsedMilliseconds, correlationId);
			throw;
		}
	}
}
