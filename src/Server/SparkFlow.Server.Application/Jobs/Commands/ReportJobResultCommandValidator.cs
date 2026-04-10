// -----------------------------------------------------------------------------
// File: ReportJobResultCommandValidator.cs
// Path: ./src/Server/SparkFlow.Server.Application/Jobs/Commands/ReportJobResultCommandValidator.cs
// Summary:
//   Implements the ReportJobResultCommandValidator component.
//
// Responsibilities:
//   - Provide the implementation for ReportJobResultCommandValidator
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using FluentValidation;

namespace SparkFlow.Server.Application.Jobs.Commands;

public sealed class ReportJobResultCommandValidator : AbstractValidator<ReportJobResultCommand>
{
    public ReportJobResultCommandValidator()
    {
        RuleFor(x => x.AuthenticatedAgentId)
            .NotEmpty()
            .WithMessage("The authenticated Agent identifier is required.");

        RuleFor(x => x.Request.JobId)
            .NotEmpty()
            .WithMessage("JobId is required.");

        RuleFor(x => x.Request.Status)
            .NotEmpty()
            .WithMessage("Status is required.")
            .MaximumLength(32)
            .WithMessage("Status must not exceed 32 characters.");

        RuleFor(x => x.Request.StartedAtUtc)
            .NotEqual(default(DateTime))
            .WithMessage("StartedAtUtc is required.");

        RuleFor(x => x.Request.CompletedAtUtc)
            .NotEqual(default(DateTime))
            .WithMessage("CompletedAtUtc is required.")
            .GreaterThanOrEqualTo(x => x.Request.StartedAtUtc)
            .WithMessage("CompletedAtUtc must be greater than or equal to StartedAtUtc.");

        RuleFor(x => x.Request.ErrorMessage)
            .MaximumLength(2048)
            .WithMessage("ErrorMessage must not exceed 2048 characters.");

        RuleFor(x => x.Request.OutputJson)
            .MaximumLength(32768)
            .WithMessage("OutputJson must not exceed 32768 characters.");
    }
}
