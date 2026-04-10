// -----------------------------------------------------------------------------
// File: RequestValidationException.cs
// Path: ./src/Server/SparkFlow.Server.Application/Common/Exceptions/RequestValidationException.cs
// Summary:
//   Implements the RequestValidationException component.
//
// Responsibilities:
//   - Provide the implementation for RequestValidationException
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using System.Collections.Generic;

namespace SparkFlow.Server.Application.Common.Exceptions;

public sealed class RequestValidationException : Exception
{
	public IReadOnlyDictionary<string, string[]> Errors { get; }

	public RequestValidationException(IReadOnlyDictionary<string, string[]> errors)
		: base("One or more validation errors occurred.")
	{
		Errors = errors;
	}
}
