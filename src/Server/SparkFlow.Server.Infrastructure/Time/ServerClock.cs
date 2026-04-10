// -----------------------------------------------------------------------------
// File: ServerClock.cs
// Path: ./src/Server/SparkFlow.Server.Infrastructure/Time/ServerClock.cs
// Summary:
//   Implements the ServerClock component.
//
// Responsibilities:
//   - Provide the implementation for ServerClock
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System;
using SparkFlow.Server.Application.Common.Abstractions;

namespace SparkFlow.Server.Infrastructure.Time;

public sealed class ServerClock : IServerClock
{
	public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
