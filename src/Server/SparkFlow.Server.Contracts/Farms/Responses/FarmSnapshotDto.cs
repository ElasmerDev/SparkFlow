// -----------------------------------------------------------------------------
// File: FarmSnapshotDto.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Farms/Responses/FarmSnapshotDto.cs
// Summary:
//   Response model for the latest known farm snapshot.
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Contracts.Farms.Responses;

public sealed class FarmSnapshotDto
{
    public Guid FarmSnapshotId { get; set; }

    public int? CastleLevel { get; set; }

    public long? Food { get; set; }

    public long? Wood { get; set; }

    public long? Stone { get; set; }

    public long? Gold { get; set; }

    public int? TroopCount { get; set; }

    public string? ScreenState { get; set; }

    public bool TutorialActive { get; set; }

    public string RawStateJson { get; set; } = "{}";

    public DateTimeOffset CapturedAtUtc { get; set; }
}
