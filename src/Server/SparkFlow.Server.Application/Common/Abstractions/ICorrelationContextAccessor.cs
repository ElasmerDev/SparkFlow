// -----------------------------------------------------------------------------
// File: ICorrelationContextAccessor.cs
// Path: ./src/Server/SparkFlow.Server.Application/Common/Abstractions/ICorrelationContextAccessor.cs
// Summary:
//   Implements the ICorrelationContextAccessor component.
//
// Responsibilities:
//   - Provide the implementation for ICorrelationContextAccessor
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Application.Common.Abstractions;

public interface ICorrelationContextAccessor
{
	string? CorrelationId { get; }
}
