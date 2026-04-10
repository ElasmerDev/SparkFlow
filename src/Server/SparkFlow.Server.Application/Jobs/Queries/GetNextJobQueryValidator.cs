// -----------------------------------------------------------------------------
// File: GetNextJobQueryValidator.cs
// Path: ./src/Server/SparkFlow.Server.Application/Jobs/Queries/GetNextJobQueryValidator.cs
// Summary:
//   Implements the GetNextJobQueryValidator component.
//
// Responsibilities:
//   - Provide the implementation for GetNextJobQueryValidator
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using FluentValidation;

namespace SparkFlow.Server.Application.Jobs.Queries;

public sealed class GetNextJobQueryValidator : AbstractValidator<GetNextJobQuery>
{
    public GetNextJobQueryValidator()
    {
        RuleFor(x => x.AuthenticatedAgentId)
            .NotEmpty()
            .WithMessage("The authenticated Agent identifier is required.");

        RuleFor(x => x.Request.AgentVersion)
            .MaximumLength(32)
            .WithMessage("AgentVersion must not exceed 32 characters.");

        RuleFor(x => x.Request.HostName)
            .MaximumLength(128)
            .WithMessage("HostName must not exceed 128 characters.");
    }
}
