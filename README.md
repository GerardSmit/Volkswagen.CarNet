# Volkswagen.CarNet
C# library for accessing the Volkswagen Car-Net (unofficial/undocumented) API.

> [!NOTE]
> Not all functionality is implemented yet, since Car-Net is horrible/unstable for my car and I can't test everything (even broke connectivity since I reset my S-PIN 🙂). Until this has been fixed, you can only authorize and get your vehicles.

## Example
Register the client:
```csharp
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddCarNetClient();
```

By default, the client will use the `Volkswagen` section of your `appsettings.json` file for configuration.
```json
{
  "Volkswagen": {
    "account@example.com": {
      "Password": "example",
      "Pin": "0000"
    }
  }
}
```

It's also possible to configure the client manually (see next section).

> [!NOTE]
> The pin is optional and only required for locking/unlocking the car.  
> If you don't know this pin, you can reset it via the Volkswagen app under "My profile" (user icon bottom right) -> "S-PIN" -> "Forgot S-PIN?".  
> **PLEASE NOTE**: When I did this, I had to re-add my car to the app and after that, some features (like battery status) didn't work anymore. Do this at your own risk!

Get the client factory from DI and get the client for your account:
```csharp
var factory = host.Services.GetRequiredService<VolkswagenClientFactory>();

var client = factory.GetClient("account@example.com");
```

If you configured the password in `appsettings.json`, you can use the API without providing the password. Otherwise, login with your password:
```csharp
await client.LoginWithPasswordAsync("example");
```

After that, you can use the client to access your vehicles:
```csharp
var vehicles = await client.GetVehiclesAsync();

foreach (var vehicle in vehicles)
{
    Console.WriteLine($"Vehicle: {vehicle.Model} ({vehicle.Vin})");
}
```