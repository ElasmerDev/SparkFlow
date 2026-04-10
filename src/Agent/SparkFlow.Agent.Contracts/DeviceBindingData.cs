using System.Text.Json.Serialization;

namespace SparkFlow.Agent.Contracts;

public sealed class DeviceBindingData
{
    [JsonPropertyName("boundGuid")]
    public string? BoundGuid { get; set; }

    [JsonPropertyName("androidId")]
    public string? AndroidId { get; set; }

    [JsonPropertyName("lastKnownAdbSerial")]
    public string? LastKnownAdbSerial { get; set; }
}
