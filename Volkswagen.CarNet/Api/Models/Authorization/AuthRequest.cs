using System.Text.Json.Serialization;

namespace Volkswagen.CarNet.Api.Models.Authorization;

internal class AuthRequest
{
    [JsonPropertyName("redirect_uri")]
    public string? RedirectUri { get; set; }

    [JsonPropertyName("response_type")]
    public string? ResponseType { get; set; }

    [JsonPropertyName("client_id")]
    public string? ClientId { get; set; }

    [JsonPropertyName("scope")]
    public string? Scope { get; set; }
}