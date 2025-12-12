using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volkswagen.CarNet.Providers;

namespace Volkswagen.CarNet;

public class VolkswagenClientFactory(
    IServiceProvider services,
    IVolkswagenCredentialsProvider credentialsProvider
)
{
    private readonly ConcurrentDictionary<string, VolkswagenClient> _clients = new();

    public IEnumerable<string> Emails => credentialsProvider.GetStoredEmails() ?? _clients.Keys;

    /// <summary>
    /// Gets or creates a VolkswagenClient for the specified email.
    /// </summary>
    /// <param name="email">The email associated with the VolkswagenClient.</param>
    /// <returns>A VolkswagenClient instance.</returns>
    public VolkswagenClient GetClient(string email)
    {
        return _clients.TryGetValue(email, out var client)
            ? client
            : CreateClient(email);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private VolkswagenClient CreateClient(string email)
    {
        return _clients.GetOrAdd(email, ActivatorUtilities.CreateInstance<VolkswagenClient>(services, email));
    }
}
