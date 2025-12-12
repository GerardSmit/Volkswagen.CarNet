using Microsoft.Extensions.Configuration;
using Volkswagen.CarNet.Models;

namespace Volkswagen.CarNet.Providers;

/// <summary>
/// Default implementation of <see cref="IVolkswagenCredentialsProvider"/> that retrieves passwords from configuration.
/// </summary>
/// <remarks>
/// The configuration should have a section "Volkswagen:Passwords" with email-password pairs. For example in appsettings.json (when using JSON configuration):
/// <code>
/// {
///     "Volkswagen":
///     {
///         "Passwords":
///         {
///             "user@example.com": "your_password_here"
///         }
///     }
/// }
/// </code>
/// </remarks>
/// <param name="configuration">The application configuration.</param>
public class DefaultVolkswagenCredentialsProvider(
    IConfiguration configuration
) : IVolkswagenCredentialsProvider
{
    public IEnumerable<string> GetStoredEmails()
    {
        var section = configuration.GetSection("Volkswagen");
        return section.GetChildren().Select(c => c.Key);
    }

    public string? GetPassword(string email)
    {
        return configuration[$"Volkswagen:{email}:Password"];
    }

    public string? GetPin(string email)
    {
        return configuration[$"Volkswagen:{email}:Pin"];
    }

    public Task<TokenInfo?> GetLastTokenAsync(string email)
    {
        return Task.FromResult<TokenInfo?>(null);
    }

    public Task StoreTokenAsync(string email, TokenInfo token)
    {
        return Task.CompletedTask;
    }
}
