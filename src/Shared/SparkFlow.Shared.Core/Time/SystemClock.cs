// -----------------------------------------------------------------------------
// File: SystemClock.cs
// Path: ./src/Shared/SparkFlow.Shared.Core/Time/SystemClock.cs
// Summary:
//   Implements the SystemClock component.
//
// Responsibilities:
//   - Provide the implementation for SystemClock
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Shared.Core.Time;

public sealed class SystemClock : IClock
{
	public DateTime UtcNow => DateTime.UtcNow;

	public DateTimeOffset UtcNowOffset => DateTimeOffset.UtcNow;
}
