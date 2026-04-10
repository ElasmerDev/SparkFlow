// -----------------------------------------------------------------------------
// File: FakeClock.cs
// Path: ./src/Shared/SparkFlow.Shared.Core/Time/FakeClock.cs
// Summary:
//   Implements the FakeClock component.
//
// Responsibilities:
//   - Provide the implementation for FakeClock
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Shared.Core.Time;

public sealed class FakeClock : IClock
{
	public DateTimeOffset CurrentUtc { get; private set; }

	public DateTime UtcNow => CurrentUtc.UtcDateTime;

	public DateTimeOffset UtcNowOffset => CurrentUtc;

	public FakeClock(DateTimeOffset initialUtc)
	{
		CurrentUtc = initialUtc.ToUniversalTime();
	}

	public void Advance(TimeSpan timeSpan)
	{
		CurrentUtc = CurrentUtc.Add(timeSpan);
	}

	public void Set(DateTimeOffset utcDateTime)
	{
		CurrentUtc = utcDateTime.ToUniversalTime();
	}
}
