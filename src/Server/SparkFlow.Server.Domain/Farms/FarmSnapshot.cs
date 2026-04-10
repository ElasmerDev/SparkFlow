// -----------------------------------------------------------------------------
// File: FarmSnapshot.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Farms/FarmSnapshot.cs
// Summary:
//   Represents the latest observed game state for a farm at a point in time.
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Domain.Farms;

public class FarmSnapshot
{
    private FarmSnapshot()
    {
    }

    public FarmSnapshot(
        Guid farmId,
        int? castleLevel,
        long? food,
        long? wood,
        long? stone,
        long? gold,
        int? troopCount,
        string? screenState,
        bool tutorialActive,
        string? rawStateJson,
        DateTimeOffset capturedAtUtc)
    {
        if (farmId == Guid.Empty)
        {
            throw new ArgumentException("FarmId is required.", nameof(farmId));
        }

        FarmSnapshotId = Guid.NewGuid();
        FarmId = farmId;
        CastleLevel = castleLevel;
        Food = food;
        Wood = wood;
        Stone = stone;
        Gold = gold;
        TroopCount = troopCount;
        ScreenState = string.IsNullOrWhiteSpace(screenState) ? null : screenState.Trim();
        TutorialActive = tutorialActive;
        RawStateJson = string.IsNullOrWhiteSpace(rawStateJson) ? "{}" : rawStateJson;
        CapturedAtUtc = capturedAtUtc;
    }

    public Guid FarmSnapshotId { get; private set; }

    public Guid FarmId { get; private set; }

    public int? CastleLevel { get; private set; }

    public long? Food { get; private set; }

    public long? Wood { get; private set; }

    public long? Stone { get; private set; }

    public long? Gold { get; private set; }

    public int? TroopCount { get; private set; }

    public string? ScreenState { get; private set; }

    public bool TutorialActive { get; private set; }

    public string RawStateJson { get; private set; } = "{}";

    public DateTimeOffset CapturedAtUtc { get; private set; }
}
