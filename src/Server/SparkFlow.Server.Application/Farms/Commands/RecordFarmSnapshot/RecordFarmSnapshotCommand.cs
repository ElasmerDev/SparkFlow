// -----------------------------------------------------------------------------
// File: RecordFarmSnapshotCommand.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/RecordFarmSnapshot/RecordFarmSnapshotCommand.cs
// Summary:
//   Command for recording the latest farm snapshot pushed by an agent.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Commands.RecordFarmSnapshot;

public sealed class RecordFarmSnapshotCommand : IRequest<ServiceResult<FarmSummaryDto>>
{
    public RecordFarmSnapshotCommand(
        Guid farmId,
        int? castleLevel,
        long? food,
        long? wood,
        long? stone,
        long? gold,
        int? troopCount,
        string? screenState,
        bool tutorialActive,
        string? rawStateJson)
    {
        FarmId = farmId;
        CastleLevel = castleLevel;
        Food = food;
        Wood = wood;
        Stone = stone;
        Gold = gold;
        TroopCount = troopCount;
        ScreenState = screenState;
        TutorialActive = tutorialActive;
        RawStateJson = rawStateJson;
    }

    public Guid FarmId { get; }

    public int? CastleLevel { get; }

    public long? Food { get; }

    public long? Wood { get; }

    public long? Stone { get; }

    public long? Gold { get; }

    public int? TroopCount { get; }

    public string? ScreenState { get; }

    public bool TutorialActive { get; }

    public string? RawStateJson { get; }
}
