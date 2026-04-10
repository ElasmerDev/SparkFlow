// -----------------------------------------------------------------------------
// File: RecordFarmSnapshotValidator.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/RecordFarmSnapshot/RecordFarmSnapshotValidator.cs
// Summary:
//   Validates farm snapshot submissions from agents.
// -----------------------------------------------------------------------------
using FluentValidation;

namespace SparkFlow.Server.Application.Farms.Commands.RecordFarmSnapshot;

public sealed class RecordFarmSnapshotValidator : AbstractValidator<RecordFarmSnapshotCommand>
{
    public RecordFarmSnapshotValidator()
    {
        RuleFor(x => x.FarmId)
            .NotEmpty()
            .WithMessage("FarmId is required.");

        RuleFor(x => x.CastleLevel)
            .GreaterThanOrEqualTo(0)
            .When(x => x.CastleLevel.HasValue)
            .WithMessage("CastleLevel must be greater than or equal to 0.");

        RuleFor(x => x.Food)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Food.HasValue)
            .WithMessage("Food must be greater than or equal to 0.");

        RuleFor(x => x.Wood)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Wood.HasValue)
            .WithMessage("Wood must be greater than or equal to 0.");

        RuleFor(x => x.Stone)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Stone.HasValue)
            .WithMessage("Stone must be greater than or equal to 0.");

        RuleFor(x => x.Gold)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Gold.HasValue)
            .WithMessage("Gold must be greater than or equal to 0.");

        RuleFor(x => x.TroopCount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.TroopCount.HasValue)
            .WithMessage("TroopCount must be greater than or equal to 0.");

        RuleFor(x => x.ScreenState)
            .MaximumLength(128)
            .WithMessage("ScreenState must not exceed 128 characters.");
    }
}
