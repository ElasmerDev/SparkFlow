// -----------------------------------------------------------------------------
// File: RegisterAgentValidator.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Commands/RegisterAgent/RegisterAgentValidator.cs
// Summary:
//   Implements the RegisterAgentValidator component.
//
// Responsibilities:
//   - Provide the implementation for RegisterAgentValidator
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using FluentValidation;

namespace SparkFlow.Server.Application.Agents.Commands.RegisterAgent;

public sealed class RegisterAgentValidator : AbstractValidator<RegisterAgentCommand>
{
	public RegisterAgentValidator()
	{
		RuleFor((RegisterAgentCommand x) => x.InstallationId).NotEmpty().WithMessage("InstallationId is required.").MaximumLength(128)
			.WithMessage("InstallationId must not exceed 128 characters.");
		RuleFor((RegisterAgentCommand x) => x.MachineFingerprint).NotEmpty().WithMessage("MachineFingerprint is required.").MaximumLength(256)
			.WithMessage("MachineFingerprint must not exceed 256 characters.");
		RuleFor((RegisterAgentCommand x) => x.ProtocolVersion).NotEmpty().WithMessage("ProtocolVersion is required.").MaximumLength(32)
			.WithMessage("ProtocolVersion must not exceed 32 characters.");
		RuleFor((RegisterAgentCommand x) => x.DisplayName).MaximumLength(128).WithMessage("DisplayName must not exceed 128 characters.");
		RuleFor((RegisterAgentCommand x) => x.HostName).MaximumLength(128).WithMessage("HostName must not exceed 128 characters.");
	}
}
