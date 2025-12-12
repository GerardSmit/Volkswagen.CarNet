using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Volkswagen.CarNet.Providers;

namespace Volkswagen.CarNet;

public static class ServiceExtensions
{
    public static IServiceCollection AddCarNetClient(this IServiceCollection services)
    {
        // Add HttpClient with auto gzip and deflate decompression and custom headers
        services.AddHttpClient("CarNet")
            .ConfigureHttpClient((provider, client) =>
            {
                var options = provider.GetRequiredService<IOptions<CarNetOptions>>().Value;

                client.BaseAddress = options.BaseUri;
                client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
                client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("deflate"));
                client.DefaultRequestHeaders.Connection.Add("keep-alive");
                if (!client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", options.UserAgent))
                {
                    throw new InvalidOperationException("Failed to set User-Agent header.");
                }
                client.DefaultRequestHeaders.Add("x-android-package-name", options.AndroidPackageName);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate,
                AllowAutoRedirect = true,
                MaxAutomaticRedirections = 10
            });

        services.TryAddSingleton<VolkswagenClientFactory>();
        services.TryAddSingleton<Api.CarNetApiClient>();
        services.TryAddSingleton<IVolkswagenCredentialsProvider, DefaultVolkswagenCredentialsProvider>();

        return services;
    }
}
