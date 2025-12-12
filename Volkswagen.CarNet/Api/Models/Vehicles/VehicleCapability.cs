using System.Text.Json.Serialization;

namespace Volkswagen.CarNet.Api.Models.Vehicles;

public class VehicleCapabilityResponse
{
    [JsonPropertyName("vin")]
    public string Vin { get; set; }

    [JsonPropertyName("capabilities")]
    public Dictionary<string, CapabilityModel> Capabilities { get; set; } = [];

    [JsonPropertyName("parameters")]
    public List<ParameterModel> Parameters { get; set; } = [];
}

public class CapabilityModel
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("expirationDate")]
    public DateTime ExpirationDate { get; set; }

    [JsonPropertyName("userDisablingAllowed")]
    public bool UserDisablingAllowed { get; set; }

    [JsonPropertyName("endpoint")]
    public string Endpoint { get; set; }

    [JsonPropertyName("isEnabled")]
    public bool IsEnabled { get; set; }

    [JsonPropertyName("status")]
    public List<string> Status { get; set; } = [];

    [JsonPropertyName("operations")]
    public Dictionary<string, OperationModel> Operations { get; set; }

    [JsonPropertyName("parameters")]
    public List<ParameterModel> Parameters { get; set; } = [];
}

public class OperationModel
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("scopes")]
    public List<string> Scopes { get; set; } = [];
}

public class ParameterModel
{
    [JsonPropertyName("key")]
    public string Key { get; set; }

    [JsonPropertyName("value")]
    public string Value { get; set; }
}
