// -----------------------------------------------------------------------------
// File: LoggerExtensions.cs
// Path: ./src/Shared/SparkFlow.Shared.Logging/Extensions/LoggerExtensions.cs
// Summary:
//   Implements the LoggerExtensions component.
//
// Responsibilities:
//   - Provide the implementation for LoggerExtensions
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace SparkFlow.Shared.Logging.Extensions;

public static class LoggerExtensions
{
	private sealed class NullScope : IDisposable
	{
		public static readonly NullScope Instance = new NullScope();

		private NullScope()
		{
		}

		public void Dispose()
		{
		}
	}

	public static IDisposable BeginCorrelationScope(this ILogger logger, string correlationId)
	{
		ArgumentNullException.ThrowIfNull(logger, "logger");
		return logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }) ?? NullScope.Instance;
	}

	public static IDisposable BeginWorkerScope(this ILogger logger, string? workerId, string? installationId)
	{
		ArgumentNullException.ThrowIfNull(logger, "logger");
		return logger.BeginScope(new Dictionary<string, object>
		{
			["WorkerId"] = workerId,
			["InstallationId"] = installationId
		}) ?? NullScope.Instance;
	}
}
