// -----------------------------------------------------------------------------
// File: HeartbeatValidator.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Commands/Heartbeat/HeartbeatValidator.cs
// Summary:
//   Implements the HeartbeatValidator component.
//
// Responsibilities:
//   - Provide the implementation for HeartbeatValidator
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using FluentValidation;

namespace SparkFlow.Server.Application.Agents.Commands.Heartbeat;

public sealed class HeartbeatValidator : AbstractValidator<HeartbeatCommand>
{
	public HeartbeatValidator()
	{
		RuleFor((HeartbeatCommand x) => x.WorkerAuthToken).NotEmpty().WithMessage("WorkerAuthToken is required.");
	}
}
