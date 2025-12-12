using System.Text.Json.Serialization;
using Volkswagen.CarNet.Api.Models.Authorization;
using Volkswagen.CarNet.Api.Models.Vehicles;

namespace Volkswagen.CarNet.Api;

[JsonSerializable(typeof(OpenIdConfiguration))]
[JsonSerializable(typeof(AuthRequest))]
[JsonSerializable(typeof(TokenResponse))]
[JsonSerializable(typeof(VehicleResponse))]
[JsonSerializable(typeof(VehicleCapabilityResponse))]
[JsonSerializable(typeof(VehicleParkingSpotResponse))]
[JsonSerializable(typeof(LockRequest))]
[JsonSerializable(typeof(UnlockRequest))]
internal partial class CarNetJsonContext : JsonSerializerContext;