using System.Text.Json.Serialization;

namespace Volkswagen.CarNet.Api.Models.Vehicles;

public class VehicleParkingSpotResponse
{
     [JsonPropertyName("data")]
     public VehicleParkingSpot Data { get; set; } = null!;
}

public class VehicleParkingSpot
{
     [JsonPropertyName("lon")]
     public double Longitude { get; set; }

     [JsonPropertyName("lat")]
     public double Latitude { get; set; }

     [JsonPropertyName("carCapturedTimestamp")]
     public DateTimeOffset CarCapturedTimestamp { get; set; }
}
