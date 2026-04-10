// -----------------------------------------------------------------------------
// File: ServiceError.cs
// Path: ./src/Shared/SparkFlow.Shared.Core/Results/ServiceError.cs
// Summary:
//   Implements the ServiceError component.
//
// Responsibilities:
//   - Provide the implementation for ServiceError
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Shared.Core.Results;

public sealed record ServiceError(string Code, string Message)
{
	public static ServiceError Validation(string message)
	{
		return new ServiceError("validation_error", message);
	}

	public static ServiceError NotFound(string message)
	{
		return new ServiceError("not_found", message);
	}

	public static ServiceError Conflict(string message)
	{
		return new ServiceError("conflict", message);
	}

	public static ServiceError Unauthorized(string message)
	{
		return new ServiceError("unauthorized", message);
	}

	public static ServiceError Internal(string message)
	{
		return new ServiceError("internal_error", message);
	}
}
