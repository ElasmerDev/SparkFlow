// -----------------------------------------------------------------------------
// File: HttpCorrelationContextAccessor.cs
// Path: ./src/Server/SparkFlow.Server.Api/Infrastructure/Correlation/HttpCorrelationContextAccessor.cs
// Summary:
//   Implements the HttpCorrelationContextAccessor component.
//
// Responsibilities:
//   - Provide the implementation for HttpCorrelationContextAccessor
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Microsoft.AspNetCore.Http;
using SparkFlow.Server.Application.Common.Abstractions;

namespace SparkFlow.Server.Api.Infrastructure.Correlation;

public sealed class HttpCorrelationContextAccessor : ICorrelationContextAccessor
{
	private readonly IHttpContextAccessor _httpContextAccessor;

	public string CorrelationId => _httpContextAccessor.HttpContext?.TraceIdentifier ?? string.Empty;

	public HttpCorrelationContextAccessor(IHttpContextAccessor httpContextAccessor)
	{
		_httpContextAccessor = httpContextAccessor;
	}
}
