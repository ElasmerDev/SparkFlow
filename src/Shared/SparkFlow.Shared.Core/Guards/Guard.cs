// -----------------------------------------------------------------------------
// File: Guard.cs
// Path: ./src/Shared/SparkFlow.Shared.Core/Guards/Guard.cs
// Summary:
//   Implements the Guard component.
//
// Responsibilities:
//   - Provide the implementation for Guard
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Shared.Core.Guards;

public static class Guard
{
	public static T AgainstNull<T>(T? value, string paramName) where T : class
	{
		if (value == null)
		{
			throw new ArgumentNullException(paramName);
		}
		return value;
	}

	public static string AgainstNullOrWhiteSpace(string? value, string paramName)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("Value cannot be null, empty, or whitespace.", paramName);
		}
		return value;
	}

	public static int AgainstOutOfRange(int value, int minimum, int maximum, string paramName)
	{
		if (value < minimum || value > maximum)
		{
			throw new ArgumentOutOfRangeException(paramName, value, $"Value must be between {minimum} and {maximum}.");
		}
		return value;
	}

	public static int AgainstLessThan(int value, int minimum, string paramName)
	{
		if (value < minimum)
		{
			throw new ArgumentOutOfRangeException(paramName, value, $"Value must be greater than or equal to {minimum}.");
		}
		return value;
	}

	public static void AgainstInvalidState(bool invalidCondition, string message)
	{
		if (invalidCondition)
		{
			throw new InvalidOperationException(message);
		}
	}
}
