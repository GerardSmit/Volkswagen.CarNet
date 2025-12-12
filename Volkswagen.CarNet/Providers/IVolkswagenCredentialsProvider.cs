using Volkswagen.CarNet.Models;

namespace Volkswagen.CarNet.Providers;

public interface IVolkswagenCredentialsProvider
{
    /// <summary>
    /// Gets all stored user emails.
    /// </summary>
    /// <returns>A collection of stored user emails. If this provider does not store any emails, returns null.</returns>
    IEnumerable<string>? GetStoredEmails();

    /// <summary>
    /// Gets the password for the specified email.
    /// </summary>
    /// <param name="email">The user's email.</param>
    /// <returns>The password if available; otherwise, null.</returns>
    string? GetPassword(string email);

    /// <summary>
    /// Gets the PIN for the specified email.
    /// </summary>
    /// <param name="email">The user's email.</param>
    /// <returns>The PIN if available; otherwise, null.</returns>
    string? GetPin(string email);

    /// <summary>
    /// Retrieves the last stored token for the specified email.
    /// </summary>
    /// <param name="email">The user's email.</param>
    /// <returns>The last stored token if available; otherwise, null.</returns>
    Task<TokenInfo?> GetLastTokenAsync(string email);

    /// <summary>
    /// Stores the token for the specified email.
    /// </summary>
    /// <param name="email">The user's email.</param>
    /// <param name="token">The token to store.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task StoreTokenAsync(string email, TokenInfo token);
}