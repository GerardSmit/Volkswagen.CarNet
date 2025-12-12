namespace Volkswagen.CarNet;

/// <summary>
/// Configuration options for the Volkswagen CarNet/We Connect API client.
/// These options are used to configure HttpClient communication with the Volkswagen Connect backend services.
/// </summary>
public class CarNetOptions
{
    /// <summary>
    /// Gets or sets the base URI for the Volkswagen CarNet API endpoint.
    /// <para>This is the root URL for all API requests to the Volkswagen backend.</para>
    /// </summary>
    /// <remarks>
    /// Default: "https://emea.bff.cariad.digital" (EMEA region backend)
    /// </remarks>
    public Uri BaseUri { get; set; } = new("https://emea.bff.cariad.digital");

    /// <summary>
    /// Gets or sets the User-Agent header value sent with all API requests.
    /// <para>This identifies the client application to the Volkswagen backend.</para>
    /// <para>The value must match the format expected by the Volkswagen API: "Volkswagen/[version]-[platform]/[api_level]"</para>
    /// </summary>
    /// <remarks>
    /// Default: "Volkswagen/3.51.1-android/14" (Android app version 3.51.1 with API level 14)
    /// </remarks>
    public string UserAgent { get; set; } = "Volkswagen/3.51.1-android/14";

    /// <summary>
    /// Gets or sets the Android package name identifier.
    /// <para>This is used to identify the application in the x-android-package-name HTTP header sent to the backend.</para>
    /// </summary>
    /// <remarks>
    /// Default: "com.volkswagen.weconnect" (Official Volkswagen We Connect Android application)
    /// </remarks>
    public string AndroidPackageName { get; set; } = "com.volkswagen.weconnect";

    /// <summary>
    /// Gets or sets the OAuth2 authorization redirect URI.
    /// <para>This is the callback URI used after successful authentication during the OAuth2 authorization code flow.</para>
    /// <para>The Volkswagen backend will redirect to this URI with the authorization code parameter.</para>
    /// </summary>
    /// <remarks>
    /// Default: "weconnect://authenticated" (Custom scheme URI for the We Connect app)
    /// </remarks>
    public string AuthorizationRedirectUri { get; set; } = "weconnect://authenticated";

    /// <summary>
    /// Gets or sets the OAuth2 client ID for the Volkswagen CarNet API.
    /// <para>This is the unique identifier for this client application registered with the Volkswagen OAuth2 provider.</para>
    /// </summary>
    /// <remarks>
    /// Default: "a24fba63-34b3-4d43-b181-942111e6bda8@apps_vw-dilab_com" (Official We Connect client ID)
    /// </remarks>
    public string ClientId { get; set; } = "a24fba63-34b3-4d43-b181-942111e6bda8@apps_vw-dilab_com";

    /// <summary>
    /// Gets or sets the OAuth2 scope string for authorization requests.
    /// </summary>
    /// <remarks>
    /// <para>This defines the permissions/data access requested from the Volkswagen API:</para>
    /// <list type="bullet">
    /// <item><description>openid: OpenID Connect authentication</description></item>
    /// <item><description>profile: User profile information</description></item>
    /// <item><description>badge: User badge/status information</description></item>
    /// <item><description>cars: Vehicle/car data access</description></item>
    /// <item><description>dealers: Dealer information access</description></item>
    /// <item><description>vin: Vehicle Identification Number access</description></item>
    /// </list>
    /// <para>Default: openid profile badge cars dealers vin</para>
    /// </remarks>
    public string Scope { get; set; } = "openid profile badge cars dealers vin";
}
