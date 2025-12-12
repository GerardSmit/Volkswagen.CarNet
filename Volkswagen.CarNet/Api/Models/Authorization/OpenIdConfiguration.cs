using System.Text.Json.Serialization;

namespace Volkswagen.CarNet.Api.Models.Authorization;

internal class OpenIdConfiguration
{
    [JsonPropertyName("jwks_uri")]
    public string JwksUri { get; set; } = null!;

    [JsonPropertyName("issuer")]
    public string Issuer { get; set; } = null!;

    [JsonPropertyName("authorization_endpoint")]
    public string AuthorizationEndpoint { get; set; } = null!;

    [JsonPropertyName("token_endpoint")]
    public string TokenEndpoint { get; set; } = null!;

    [JsonPropertyName("revocation_endpoint")]
    public string RevocationEndpoint { get; set; } = null!;

    [JsonPropertyName("end_session_endpoint")]
    public string EndSessionEndpoint { get; set; } = null!;

    [JsonPropertyName("userinfo_endpoint")]
    public string UserinfoEndpoint { get; set; } = null!;

    [JsonPropertyName("response_types_supported")]
    public List<string> ResponseTypesSupported { get; set; } = null!;

    [JsonPropertyName("subject_types_supported")]
    public List<string> SubjectTypesSupported { get; set; } = null!;

    [JsonPropertyName("id_token_signing_alg_values_supported")]
    public List<string> IdTokenSigningAlgValuesSupported { get; set; } = null!;

    [JsonPropertyName("code_challenge_methods_supported")]
    public List<string> CodeChallengeMethodsSupported { get; set; } = null!;

    [JsonPropertyName("scopes_supported")]
    public List<string> ScopesSupported { get; set; } = null!;

    [JsonPropertyName("claims_supported")]
    public List<string> ClaimsSupported { get; set; } = null!;

    [JsonPropertyName("grant_types_supported")]
    public List<string> GrantTypesSupported { get; set; } = null!;

    [JsonPropertyName("ui_locales_supported")]
    public List<string> UiLocalesSupported { get; set; } = null!;

    [JsonPropertyName("acr_values_supported")]
    public List<string> AcrValuesSupported { get; set; } = null!;

    [JsonPropertyName("token_endpoint_auth_methods_supported")]
    public List<string> TokenEndpointAuthMethodsSupported { get; set; } = null!;
}