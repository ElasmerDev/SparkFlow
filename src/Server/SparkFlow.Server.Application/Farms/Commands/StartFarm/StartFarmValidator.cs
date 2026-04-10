// -----------------------------------------------------------------------------
// File: StartFarmValidator.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/StartFarm/StartFarmValidator.cs
// Summary:
//   Validates start-farm requests.
// -----------------------------------------------------------------------------
using FluentValidation;

namespace SparkFlow.Server.Application.Farms.Commands.StartFarm;

public sealed class StartFarmValidator : AbstractValidator<StartFarmCommand>
{
    public StartFarmValidator()
    {
        RuleFor(x => x.FarmId)
            .NotEmpty()
            .WithMessage("FarmId is required.");
    }
}
