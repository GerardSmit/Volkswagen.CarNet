using System.Net.Http.Headers;

namespace Volkswagen.CarNet.Models;

public class TokenInfo
{
    private AuthenticationHeaderValue? _header;

    public required string AccessToken
    {
        get => field;
        set
        {
            field = value;
            _header = null;
        }
    }

    public required string RefreshToken { get; set; }

    public required DateTime ExpiresAt { get; set; }

    public AuthenticationHeaderValue HeaderValue
        => _header ??= new AuthenticationHeaderValue("Bearer", AccessToken);
}
