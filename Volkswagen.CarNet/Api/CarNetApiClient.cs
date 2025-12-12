using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using Volkswagen.CarNet.Api.Models.Vehicles;
using Volkswagen.CarNet.Models;

namespace Volkswagen.CarNet.Api;

public partial class CarNetApiClient(
    IHttpClientFactory clientFactory,
    IOptions<CarNetOptions> options
)
{
    /// <summary>
    /// Retrieves the list of vehicles associated with the authenticated user.
    /// </summary>
    /// <param name="token">Valid access token for authentication.</param>
    /// <returns>Vehicle response containing the list of vehicles.</returns>
    public async Task<VehicleResponse> GetVehiclesAsync(TokenInfo token)
    {
        using var client = clientFactory.CreateClient("CarNet");

        client.DefaultRequestHeaders.Authorization = token.HeaderValue;

        return (await client.GetFromJsonAsync<VehicleResponse>(
            new Uri(options.Value.BaseUri, "vehicle/v2/vehicles"),
            CarNetJsonContext.Default.VehicleResponse
        ))!;
    }

    /// <summary>
    /// Retrieves the capabilities of a specific vehicle.
    /// </summary>
    /// <param name="token">Valid access token for authentication.</param>
    /// <param name="vin">Vehicle Identification Number (VIN) of the vehicle.</param>
    /// <returns>Vehicle capability response containing the vehicle's capabilities.</returns>
    public async Task<VehicleCapabilityResponse> GetVehicleCapabilitiesAsync(TokenInfo token, string vin)
    {
        using var client = clientFactory.CreateClient("CarNet");

        client.DefaultRequestHeaders.Authorization = token.HeaderValue;

        return (await client.GetFromJsonAsync<VehicleCapabilityResponse>(
            new Uri(options.Value.BaseUri, $"vehicle/v1/vehicles/{vin}/capabilities"),
            CarNetJsonContext.Default.VehicleCapabilityResponse
        ))!;
    }

    /// <summary>
    /// Retrieves the parking spot of a specific vehicle.
    /// </summary>
    /// <param name="token">Valid access token for authentication.</param>
    /// <param name="vin">Vehicle Identification Number (VIN) of the vehicle.</param>
    /// <returns>Vehicle parking spot response containing the vehicle's parking spot information.</returns>
    public async Task<VehicleParkingSpotResponse> GetVehicleParkingSpotAsync(TokenInfo token, string vin)
    {
        using var client = clientFactory.CreateClient("CarNet");

        client.DefaultRequestHeaders.Authorization = token.HeaderValue;

        return (await client.GetFromJsonAsync<VehicleParkingSpotResponse>(
            new Uri(options.Value.BaseUri, $"vehicle/v1/vehicles/{vin}/parking-spot"),
            CarNetJsonContext.Default.VehicleParkingSpotResponse
        ))!;
    }

    /// <summary>
    /// Sends a wake-up command to a specific vehicle.
    /// </summary>
    /// <param name="token">Valid access token for authentication.</param>
    /// <param name="vin">Vehicle Identification Number (VIN) of the vehicle.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task WakeAsync(TokenInfo token, string vin)
    {
        using var client = clientFactory.CreateClient("CarNet");

        client.DefaultRequestHeaders.Authorization = token.HeaderValue;

        var response = await client.PostAsync(
            new Uri(options.Value.BaseUri, $"vehicle/v1/vehicles/{vin}/vehiclewakeuptrigger"),
            null
        );

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Locks the doors of a specific vehicle.
    /// </summary>
    /// <param name="token">Valid access token for authentication.</param>
    /// <param name="vin">Vehicle Identification Number (VIN) of the vehicle.</param>
    /// <param name="pin">PIN code required for locking the vehicle.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task LockAsync(TokenInfo token, string vin, string pin)
    {
        using var client = clientFactory.CreateClient("CarNet");

        client.DefaultRequestHeaders.Authorization = token.HeaderValue;

        var response = await client.PostAsJsonAsync(
            new Uri(options.Value.BaseUri, $"vehicle/v1/vehicles/{vin}/doors/lock"),
            new LockRequest { Pin = pin },
            CarNetJsonContext.Default.LockRequest
        );

        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Unlocks the doors of a specific vehicle.
    /// </summary>
    /// <param name="token">Valid access token for authentication.</param>
    /// <param name="vin">Vehicle Identification Number (VIN) of the vehicle.</param>
    /// <param name="pin">PIN code required for unlocking the vehicle.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task UnlockAsync(TokenInfo token, string vin, string pin)
    {
        using var client = clientFactory.CreateClient("CarNet");

        client.DefaultRequestHeaders.Authorization = token.HeaderValue;

        var response = await client.PostAsJsonAsync(
            new Uri(options.Value.BaseUri, $"vehicle/v1/vehicles/{vin}/doors/unlock"),
            new UnlockRequest { Pin = pin },
            CarNetJsonContext.Default.UnlockRequest
        );

        response.EnsureSuccessStatusCode();
    }
}
