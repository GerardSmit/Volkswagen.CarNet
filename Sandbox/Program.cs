using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Volkswagen.CarNet;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddCarNetClient();

var host = builder.Build();
var logger = host.Services.GetRequiredService<ILogger<Program>>();

var factory = host.Services.GetRequiredService<VolkswagenClientFactory>();

foreach (var email in factory.Emails)
{
    try
    {
        var client = factory.GetClient(email);

        await client.LoginWithPasswordAsync("YourPasswordHere");

        Console.WriteLine((await client.EnsureValidTokenAsync()).AccessToken);

        var vehicles = await client.GetVehiclesAsync();

        foreach (var vehicle in vehicles)
        {
            logger.LogInformation("Vehicle: {Vehicle} ({Vin})", vehicle.Model, vehicle.Vin);
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error retrieving vehicles for {Email}", email);
    }
}