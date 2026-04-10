// -----------------------------------------------------------------------------
// File: CorrelationContext.cs
// Path: ./src/Server/SparkFlow.Server.Api/Common/CorrelationContext.cs
// Summary:
//   Implements the CorrelationContext component.
//
// Responsibilities:
//   - Provide the implementation for CorrelationContext
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Microsoft.AspNetCore.Http;
using SparkFlow.Server.Application.Common.Abstractions;

namespace SparkFlow.Server.Api.Common;

public sealed class CorrelationContext : ICorrelationContextAccessor
{
	private readonly IHttpContextAccessor _httpContextAccessor;

	public string? CorrelationId => _httpContextAccessor.HttpContext?.Items["X-Correlation-Id"]?.ToString();

	public CorrelationContext(IHttpContextAccessor httpContextAccessor)
	{
		_httpContextAccessor = httpContextAccessor;
	}
}
