// -----------------------------------------------------------------------------
// File: CreateFarmValidator.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/CreateFarm/CreateFarmValidator.cs
// Summary:
//   Validates create-farm requests before handler execution.
// -----------------------------------------------------------------------------
using FluentValidation;

namespace SparkFlow.Server.Application.Farms.Commands.CreateFarm;

public sealed class CreateFarmValidator : AbstractValidator<CreateFarmCommand>
{
    public CreateFarmValidator()
    {
        RuleFor(x => x.AgentId)
            .NotEmpty()
            .WithMessage("AgentId is required.");

        RuleFor(x => x.ProfileId)
            .NotEmpty()
            .WithMessage("ProfileId is required.")
            .MaximumLength(128)
            .WithMessage("ProfileId must not exceed 128 characters.");

        RuleFor(x => x.GameId)
            .NotEmpty()
            .WithMessage("GameId is required.")
            .MaximumLength(64)
            .WithMessage("GameId must not exceed 64 characters.");

        RuleFor(x => x.DisplayName)
            .MaximumLength(128)
            .WithMessage("DisplayName must not exceed 128 characters.");

        RuleFor(x => x.GoalKind)
            .NotEmpty()
            .WithMessage("GoalKind is required.")
            .MaximumLength(64)
            .WithMessage("GoalKind must not exceed 64 characters.");

        RuleFor(x => x.TargetCastleLevel)
            .GreaterThan(0)
            .When(x => x.TargetCastleLevel.HasValue)
            .WithMessage("TargetCastleLevel must be greater than 0.");

        RuleFor(x => x.Priority)
            .InclusiveBetween(0, 1000)
            .WithMessage("Priority must be between 0 and 1000.");
    }
}
