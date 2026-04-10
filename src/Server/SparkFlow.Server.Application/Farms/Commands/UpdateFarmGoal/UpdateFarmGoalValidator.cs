// -----------------------------------------------------------------------------
// File: UpdateFarmGoalValidator.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/UpdateFarmGoal/UpdateFarmGoalValidator.cs
// Summary:
//   Validates goal replacement requests for farms.
// -----------------------------------------------------------------------------
using FluentValidation;

namespace SparkFlow.Server.Application.Farms.Commands.UpdateFarmGoal;

public sealed class UpdateFarmGoalValidator : AbstractValidator<UpdateFarmGoalCommand>
{
    public UpdateFarmGoalValidator()
    {
        RuleFor(x => x.FarmId)
            .NotEmpty()
            .WithMessage("FarmId is required.");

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
