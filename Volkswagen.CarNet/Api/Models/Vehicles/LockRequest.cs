using System.Text.Json.Serialization;

namespace Volkswagen.CarNet.Api.Models.Vehicles;

public class LockRequest
{
    [JsonPropertyName("spin")]
    public required string Pin { get; set; }
}

public class UnlockRequest
{
    [JsonPropertyName("spin")]
    public required string Pin { get; set; }
}