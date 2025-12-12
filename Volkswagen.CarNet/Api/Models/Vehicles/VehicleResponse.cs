using System.Text.Json.Serialization;

namespace Volkswagen.CarNet.Api.Models.Vehicles;

public class VehicleModel
{
    [JsonPropertyName("vin")]
    public string Vin { get; set; } = null!;

    [JsonPropertyName("userRole")]
    public string UserRole { get; set; } = null!;

    [JsonPropertyName("userRoleStatus")]
    public string UserRoleStatus { get; set; } = null!;

    [JsonPropertyName("enrollmentStatus")]
    public string EnrollmentStatus { get; set; } = null!;

    [JsonPropertyName("brandCode")]
    public string BrandCode { get; set; } = null!;

    [JsonPropertyName("model")]
    public string Model { get; set; } = null!;

    [JsonPropertyName("nickname")]
    public string Nickname { get; set; } = null!;

    [JsonPropertyName("devicePlatform")]
    public string DevicePlatform { get; set; } = null!;

    [JsonPropertyName("fleetVehicle")]
    public bool? FleetVehicle { get; set; }

    [JsonPropertyName("engineType")]
    public VehcileEngineTypeModel EngineType { get; set; } = null!;

    [JsonPropertyName("carType")]
    public string CarType { get; set; } = null!;
}

public class VehcileEngineTypeModel
{
    [JsonPropertyName("primaryEngineType")]
    public string PrimaryEngineType { get; set; } = null!;

    [JsonPropertyName("secondaryEngineType")]
    public string? SecondaryEngineType { get; set; }
}

public class VehicleResponse
{
    [JsonPropertyName("data")]
    public List<VehicleModel> Data { get; set; } = null!;
}