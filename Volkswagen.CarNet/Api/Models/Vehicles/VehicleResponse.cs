using System.Text.Json.Serialization;

namespace Volkswagen.CarNet.Api.Models.Vehicles;

public class VehicleModel
{
    [JsonPropertyName("vin")]
    public string Vin { get; set; }

    [JsonPropertyName("userRole")]
    public string UserRole { get; set; }

    [JsonPropertyName("userRoleStatus")]
    public string UserRoleStatus { get; set; }

    [JsonPropertyName("enrollmentStatus")]
    public string EnrollmentStatus { get; set; }

    [JsonPropertyName("brandCode")]
    public string BrandCode { get; set; }

    [JsonPropertyName("model")]
    public string Model { get; set; }

    [JsonPropertyName("nickname")]
    public string Nickname { get; set; }

    [JsonPropertyName("devicePlatform")]
    public string DevicePlatform { get; set; }

    [JsonPropertyName("fleetVehicle")]
    public bool? FleetVehicle { get; set; }

    [JsonPropertyName("engineType")]
    public VehcileEngineTypeModel EngineType { get; set; }

    [JsonPropertyName("carType")]
    public string CarType { get; set; }
}

public class VehcileEngineTypeModel
{
    [JsonPropertyName("primaryEngineType")]
    public string PrimaryEngineType { get; set; }

    [JsonPropertyName("secondaryEngineType")]
    public string SecondaryEngineType { get; set; }
}

public class VehicleResponse
{
    [JsonPropertyName("data")]
    public List<VehicleModel> Data { get; set; }
}