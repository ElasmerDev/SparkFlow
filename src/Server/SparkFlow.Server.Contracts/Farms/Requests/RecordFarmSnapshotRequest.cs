// -----------------------------------------------------------------------------
// File: RecordFarmSnapshotRequest.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Farms/Requests/RecordFarmSnapshotRequest.cs
// Summary:
//   Request payload for recording the latest observed state of a farm.
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Contracts.Farms.Requests;

public sealed class RecordFarmSnapshotRequest
{
    public int? CastleLevel { get; set; }

    public long? Food { get; set; }

    public long? Wood { get; set; }

    public long? Stone { get; set; }

    public long? Gold { get; set; }

    public int? TroopCount { get; set; }

    public string? ScreenState { get; set; }

    public bool TutorialActive { get; set; }

    public string? RawStateJson { get; set; }
}
