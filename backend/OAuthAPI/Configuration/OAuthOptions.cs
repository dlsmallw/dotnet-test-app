namespace OAuthAPI.Configuration;

public sealed class OAuthOptions
{
  public Dictionary<string, OAuthProviderOptions> Providers { get; set; } = [with(StringComparer.OrdinalIgnoreCase)];  // The collection of OAuth provider options, keyed by provider ID.
}

public sealed class OAuthProviderOptions
{
  public string ProviderID { get; set; } = "";  // The ID of the OAuth provider.
  public string ClientID { get; set; } = "";  // The client ID issued by the OAuth provider.
  public string AuthorizationEndpoint { get; set; } = "";  // The URL of the authorization endpoint.
  public string TokenEndpoint { get; set; } = "";  // The URL of the token endpoint.
  public string UserEndpoint { get; set; } = "";  // The URL of the user info endpoint.
  public string[] Scopes { get; set; } = [];  // The scopes requested by the client.
  public bool SupportsPKCE { get; set; } = false;  // Indicates if the provider supports PKCE.
  public bool SupportsRefreshToken { get; set; } = false;  // Indicates if the provider supports refresh tokens.
}
