using System.Net;
using System.Net.Http.Json;
using System.Security.Authentication;
using System.Text.RegularExpressions;
using System.Web;
using Volkswagen.CarNet.Api.Models.Authorization;
using Volkswagen.CarNet.Models;

namespace Volkswagen.CarNet.Api;

public partial class CarNetApiClient
{
    [GeneratedRegex("""<input[^>]+name=["']?state["']?[^>]+value=["']?(?<state>[^"'>\s]+)["']?[^>]*>""", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex StateInputRegex { get; }

    private OpenIdConfiguration? _configuration;

    private async Task LoadOpenIdConfigurationAsync(HttpClient client)
    {
        _configuration ??= await client.GetFromJsonAsync<OpenIdConfiguration>(
            new Uri(options.Value.BaseUri, "login/v1/idk/openid-configuration"),
            CarNetJsonContext.Default.OpenIdConfiguration
        );
    }

    /// <summary>
    /// Retrieves the authorization code by simulating the login process.
    /// </summary>
    /// <param name="username">Username for authentication.</param>
    /// <param name="password">Password for authentication.</param>
    /// <returns>Authorization code as a string.</returns>
    /// <exception cref="AuthenticationException">Thrown when the authorization code cannot be retrieved.</exception>
    public async Task<string> GetAuthorizationCodeAsync(string username, string password)
    {
        // Fetch the OpenID configuration
        using var client = clientFactory.CreateClient("CarNet");

        await LoadOpenIdConfigurationAsync(client);

        var authEndpoint = _configuration?.AuthorizationEndpoint;
        var issuer = _configuration?.Issuer;

        if (string.IsNullOrEmpty(authEndpoint))
        {
            throw new AuthenticationException("Authorization endpoint is missing in OpenID configuration.");
        }

        if (string.IsNullOrEmpty(issuer))
        {
            throw new AuthenticationException("Issuer is missing in OpenID configuration.");
        }

        // Append query parameters
        authEndpoint += $"?redirect_uri={HttpUtility.UrlEncode(options.Value.AuthorizationRedirectUri)}&&response_type=code&client_id={options.Value.ClientId}&scope={HttpUtility.UrlEncode(options.Value.Scope)}";

        var response = await client.GetAsync(authEndpoint);

        if (!response.IsSuccessStatusCode)
        {
            throw new AuthenticationException("Invalid response while retrieving OpenID configuration.");
        }

        // The HttpClient follows redirects automatically, so we're at the login page.
        // Extract the state input field.
        var content = await response.Content.ReadAsStringAsync();
        var stateGroup = StateInputRegex.Match(content).Groups["state"];

        if (!stateGroup.Success)
        {
            throw new AuthenticationException("Failed to extract state parameter from authorization page.");
        }

        // Login with the state, username and password
        var state = stateGroup.Value;

        var loginData = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("state", state),
            new KeyValuePair<string, string>("username", username),
            new KeyValuePair<string, string>("password", password)
        ]);

        var loginResponse = await client.PostAsync($"{issuer}/u/login?state={HttpUtility.UrlEncode(state)}", loginData);

        // We expect a redirect to the authorization redirect URI
        // Because this is not an HTTPS URI, HttpClient will not follow the redirect automatically, so we can inspect it here.
        if (loginResponse.StatusCode is not (HttpStatusCode.Found or HttpStatusCode.SeeOther or HttpStatusCode.TemporaryRedirect or HttpStatusCode.PermanentRedirect))
        {
            var responseContent = await loginResponse.Content.ReadAsStringAsync();

            if (responseContent.Contains("data-error-code=\"wrong-email-credentials\""))
            {
                throw new AuthenticationException("Invalid username or password.");
            }

            throw new AuthenticationException("Expected redirect after login, but did not receive one.");
        }

        var redirectUri = loginResponse.Headers.Location;

        if (redirectUri is null)
        {
            throw new AuthenticationException("Redirect URI is missing in login response.");
        }

        // Check if we've been redirected to the authorization redirect URI
        if (!redirectUri.AbsoluteUri.StartsWith(options.Value.AuthorizationRedirectUri, StringComparison.OrdinalIgnoreCase))
        {
            throw new AuthenticationException("Failed to retrieve authorization code after multiple attempts.");
        }

        // Extract the authorization code from the query parameters
        var queryParams = HttpUtility.ParseQueryString(redirectUri.Query);
        var code = queryParams["code"];

        return string.IsNullOrEmpty(code)
            ? throw new AuthenticationException("Authorization code is missing in redirect URI.")
            : code;
    }

    /// <summary>
    /// Exchanges the authorization code for an access token.
    /// </summary>
    /// <param name="authorizationCode">Authorization code received from the authorization endpoint.</param>
    /// <returns>Token response containing the access token.</returns>
    /// <exception cref="AuthenticationException">Thrown when the token exchange fails.</exception>
    public async Task<TokenInfo> GetTokenAsync(string authorizationCode)
    {
        using var client = clientFactory.CreateClient("CarNet");

        await LoadOpenIdConfigurationAsync(client);

        var tokenEndpoint = _configuration?.TokenEndpoint;

        if (string.IsNullOrEmpty(tokenEndpoint))
        {
            throw new AuthenticationException("Token endpoint is missing in OpenID configuration.");
        }

        var tokenRequestData = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("grant_type", "authorization_code"),
            new KeyValuePair<string, string>("code", authorizationCode),
            new KeyValuePair<string, string>("redirect_uri", options.Value.AuthorizationRedirectUri),
            new KeyValuePair<string, string>("client_id", options.Value.ClientId)
        ]);

        var tokenResponse = await client.PostAsync(tokenEndpoint, tokenRequestData);

        if (!tokenResponse.IsSuccessStatusCode)
        {
            throw new AuthenticationException("Failed to retrieve access token.");
        }

        var response = await tokenResponse.Content.ReadFromJsonAsync<TokenResponse>(CarNetJsonContext.Default.TokenResponse);

        if (response == null)
        {
            throw new AuthenticationException("Failed to deserialize token response.");
        }

        return new TokenInfo
        {
            AccessToken = response.AccessToken,
            RefreshToken = response.RefreshToken,
            ExpiresAt = DateTime.UtcNow.AddSeconds(response.ExpiresIn)
        };
    }

    /// <summary>
    /// Refreshes the access token using the provided refresh token.
    /// </summary>
    /// <param name="refreshToken">Refresh token received from the initial token request.</param>
    /// <returns>New token response containing the refreshed access token.</returns>
    /// <exception cref="AuthenticationException">Thrown when the token refresh fails.</exception>
    public async Task<TokenInfo> RefreshTokenAsync(string refreshToken)
    {
        using var client = clientFactory.CreateClient("CarNet");

        await LoadOpenIdConfigurationAsync(client);

        var tokenEndpoint = _configuration?.TokenEndpoint;

        if (string.IsNullOrEmpty(tokenEndpoint))
        {
            throw new AuthenticationException("Token endpoint is missing in OpenID configuration.");
        }

        var tokenRequestData = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("grant_type", "refresh_token"),
            new KeyValuePair<string, string>("refresh_token", refreshToken),
            new KeyValuePair<string, string>("client_id", options.Value.ClientId)
        ]);

        var tokenResponse = await client.PostAsync(tokenEndpoint, tokenRequestData);

        if (!tokenResponse.IsSuccessStatusCode)
        {
            throw new AuthenticationException("Failed to refresh access token.");
        }

        var response = await tokenResponse.Content.ReadFromJsonAsync<TokenResponse>(CarNetJsonContext.Default.TokenResponse);

        if (response == null)
        {
            throw new AuthenticationException("Failed to deserialize token response.");
        }

        return new TokenInfo
        {
            AccessToken = response.AccessToken,
            RefreshToken = response.RefreshToken,
            ExpiresAt = DateTime.UtcNow.AddSeconds(response.ExpiresIn)
        };
    }
}
