namespace OAuthBackend.Configuration;

public sealed class OAuthOptions
{
  public Dictionary<string, OAuthProviderOptions> Providers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class OAuthProviderOptions
{
  public string ProviderID { get; set; } = "";
  public string ClientID { get; set; } = "";
  public string AuthorizationEndpoint { get; set; } = "";
  public string TokenEndpoint { get; set; } = "";
  public string UserEndpoint { get; set; } = "";
  public string[] Scopes { get; set; } = [];
  public bool SupportsPKCE { get; set; } = false;
  public bool SupportsRefreshToken { get; set; } = false;
}
