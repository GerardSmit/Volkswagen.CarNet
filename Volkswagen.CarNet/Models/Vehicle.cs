using Volkswagen.CarNet.Api.Models.Vehicles;

namespace Volkswagen.CarNet.Models;

public class Vehicle(
    VehicleModel raw,
    VolkswagenClient client,
    Api.CarNetApiClient apiClient
)
{
    public VehicleModel Raw { get; } = raw;

    public string Vin => raw.Vin;

    public string Model => raw.Model;

    public string Nickname => raw.Nickname;

    public VolkswagenClient Client => client;

    public override string ToString() => $"{Model} ({Vin})";

    /// <summary>
    /// Sends a wake-up command to a specific vehicle.
    /// </summary>
    public async Task WakeAsync()
    {
        await apiClient.WakeAsync(await client.EnsureValidTokenAsync(), Vin);
    }

    public async Task LockAsync()
    {
        if (string.IsNullOrEmpty(client.Pin))
        {
            throw new InvalidOperationException("PIN is required to lock the vehicle.");
        }

        await apiClient.LockAsync(await client.EnsureValidTokenAsync(), Vin, client.Pin);
    }
}
