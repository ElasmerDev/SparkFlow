// -----------------------------------------------------------------------------
// File: IServerClock.cs
// Path: ./src/Server/SparkFlow.Server.Application/Common/Abstractions/IServerClock.cs
// Summary:
//   Implements the IServerClock component.
//
// Responsibilities:
//   - Provide the implementation for IServerClock
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;

namespace SparkFlow.Server.Application.Common.Abstractions;

public interface IServerClock
{
	DateTimeOffset UtcNow { get; }
}
