using Microsoft.Extensions.DependencyInjection;
using Volkswagen.CarNet.Models;
using Volkswagen.CarNet.Providers;

namespace Volkswagen.CarNet;

public class VolkswagenClient(
    string email,
    Api.CarNetApiClient apiClient,
    IVolkswagenCredentialsProvider credentialsProvider,
    IServiceProvider serviceProvider
) : IDisposable
{
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private bool _disposed;

    /// <summary>
    /// Gets or sets the access token for API requests.
    /// </summary>
    /// <remarks>
    /// It's possible that the token is expired. Always use <see cref="EnsureValidTokenAsync"/> to get a valid token.
    /// </remarks>
    public TokenInfo? Token { get; set; }

    /// <summary>
    /// Gets or sets the PIN used for certain operations.
    /// </summary>
    public string? Pin
    {
        get => field ?? credentialsProvider.GetPin(email);
        set;
    }

    /// <summary>
    /// Gets the email address associated with this client.
    /// </summary>
    public string Email => email;

    /// <summary>
    /// Ensures a valid access token is available, loading from storage or refreshing if necessary.
    /// </summary>
    /// <exception cref="InvalidOperationException">No stored token or password available for login.</exception>
    public async Task<TokenInfo> EnsureValidTokenAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var token = await LoadTokenAsync();

        if (DateTime.UtcNow < token.ExpiresAt.AddSeconds(-30))
        {
            return token;
        }

        return await RefreshCurrentTokenAsync();
    }

    /// <summary>
    /// Retrieves the list of vehicles associated with the authenticated user.
    /// </summary>
    /// <returns>List of vehicles.</returns>
    public async Task<IReadOnlyList<Vehicle>> GetVehiclesAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var response = await apiClient.GetVehiclesAsync(await EnsureValidTokenAsync());
        var result = new Vehicle[response.Data.Count];

        for (var i = 0; i < response.Data.Count; i++)
        {
            result[i] = ActivatorUtilities.CreateInstance<Vehicle>(
                serviceProvider,
                response.Data[i],
                this
            );
        }

        return result;
    }

    /// <summary>
    /// Logs in using the provided password and retrieves an access token.
    /// </summary>
    /// <param name="password">The user's password.</param>
    public Task<TokenInfo> LoginWithPasswordAsync(string password)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return LoginWithPasswordAsync(password, forceRefresh: true);
    }

    private async Task<TokenInfo> LoginWithPasswordAsync(string password, bool forceRefresh)
    {
        await _refreshLock.WaitAsync();
        try
        {
            var token = Token;

            if (!forceRefresh && token != null)
            {
                return token;
            }

            var authCode = await apiClient.GetAuthorizationCodeAsync(email, password);
            token = await apiClient.GetTokenAsync(authCode);

            Token = token;
            await credentialsProvider.StoreTokenAsync(email, token);
            return token;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private async Task<TokenInfo> LoadTokenAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        await _refreshLock.WaitAsync();

        string? password;

        try
        {
            // Double-check if token was loaded by another thread
            var token = Token;

            if (token != null)
            {
                return token;
            }

            token = await credentialsProvider.GetLastTokenAsync(email);

            if (token != null)
            {
                Token = token;
                return token;
            }

            password = credentialsProvider.GetPassword(email);
        }
        finally
        {
            _refreshLock.Release();
        }

        if (string.IsNullOrEmpty(password))
        {
            throw new InvalidOperationException("No stored token or password available for login.");
        }

        return await LoginWithPasswordAsync(password, forceRefresh: false);
    }

    private async Task<TokenInfo> RefreshCurrentTokenAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        await _refreshLock.WaitAsync();

        try
        {
            var token = Token;

            if (token == null)
            {
                throw new InvalidOperationException("No token available to refresh.");
            }

            if (DateTime.UtcNow < token.ExpiresAt.AddSeconds(-30))
            {
                return token;
            }

            token = await apiClient.RefreshTokenAsync(token.RefreshToken);
            Token = token;
            await credentialsProvider.StoreTokenAsync(email, token);
            return token;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _refreshLock.Dispose();
        _disposed = true;
    }
}

