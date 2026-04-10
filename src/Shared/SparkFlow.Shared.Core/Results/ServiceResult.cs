// -----------------------------------------------------------------------------
// File: ServiceResult.cs
// Path: ./src/Shared/SparkFlow.Shared.Core/Results/ServiceResult.cs
// Summary:
//   Implements the ServiceResult component.
//
// Responsibilities:
//   - Provide the implementation for ServiceResult
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Shared.Core.Results;

public class ServiceResult
{
	public bool IsSuccess { get; }

	public bool IsFailure => !IsSuccess;

	public ServiceError? Error { get; }

	protected ServiceResult(bool isSuccess, ServiceError? error)
	{
		if (isSuccess && (object)error != null)
		{
			throw new InvalidOperationException("A successful result cannot contain an error.");
		}
		if (!isSuccess && (object)error == null)
		{
			throw new InvalidOperationException("A failed result must contain an error.");
		}
		IsSuccess = isSuccess;
		Error = error;
	}

	public static ServiceResult Success()
	{
		return new ServiceResult(isSuccess: true, null);
	}

	public static ServiceResult Failure(ServiceError error)
	{
		return new ServiceResult(isSuccess: false, error);
	}

	public static ServiceResult Failure(string code, string message)
	{
		return new ServiceResult(isSuccess: false, new ServiceError(code, message));
	}

	public static ServiceResult<T> Success<T>(T value)
	{
		return ServiceResult<T>.Success(value);
	}

	public ServiceResult<T> ToFailure<T>()
	{
		if (IsSuccess)
		{
			throw new InvalidOperationException("Cannot convert a successful result into a failure result.");
		}
		return ServiceResult<T>.Failure(Error);
	}
}
public sealed class ServiceResult<T> : ServiceResult
{
	public T? Value { get; }

	private ServiceResult(T? value, bool isSuccess, ServiceError? error)
		: base(isSuccess, error)
	{
		Value = value;
	}

	public static ServiceResult<T> Success(T value)
	{
		return new ServiceResult<T>(value, isSuccess: true, null);
	}

	public new static ServiceResult<T> Failure(ServiceError error)
	{
		return new ServiceResult<T>(default(T), isSuccess: false, error);
	}

	public new static ServiceResult<T> Failure(string code, string message)
	{
		return new ServiceResult<T>(default(T), isSuccess: false, new ServiceError(code, message));
	}

	public T EnsureValue()
	{
		if (base.IsFailure)
		{
			throw new InvalidOperationException($"Cannot access {"Value"} on a failed result. Error: {base.Error?.Code} - {base.Error?.Message}");
		}
		return Value;
	}

	public ServiceResult<TTarget> Map<TTarget>(Func<T, TTarget> mapper)
	{
		ArgumentNullException.ThrowIfNull(mapper, "mapper");
		if (base.IsFailure)
		{
			return ServiceResult<TTarget>.Failure(base.Error);
		}
		return ServiceResult<TTarget>.Success(mapper(Value));
	}
}
