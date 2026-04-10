// -----------------------------------------------------------------------------
// File: IClock.cs
// Path: ./src/Shared/SparkFlow.Shared.Core/Time/IClock.cs
// Summary:
//   Implements the IClock component.
//
// Responsibilities:
//   - Provide the implementation for IClock
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Shared.Core.Time;

public interface IClock
{
	DateTime UtcNow { get; }

	DateTimeOffset UtcNowOffset { get; }
}
