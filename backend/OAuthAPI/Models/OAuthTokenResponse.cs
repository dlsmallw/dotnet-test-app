using System.Text.Json.Serialization;

namespace OAuthAPI.Models;

public sealed class OAuthTokenResponse
{
  // Represents the response from an OAuth token request.
  [JsonPropertyName("access_token")]
  public string AccessToken { get; set; } = "";

  // The access token issued by the OAuth provider.
  [JsonPropertyName("token_type")]
  public string TokenType { get; set; } = "";

  // The lifetime of the access token in seconds.
  [JsonPropertyName("expires_in")]
  public int ExpiresIn { get; set; } = 0;

  // The refresh token issued by the OAuth provider, if any.
  [JsonPropertyName("refresh_token")]
  public string RefreshToken { get; set; } = "";

  // The scopes associated with the access token.
  [JsonPropertyName("scope")]
  public string Scope { get; set; } = "";

  // The error code, if the token request failed.
  [JsonPropertyName("error")]
  public string Error { get; set; } = "";

  // The error description, if the token request failed.
  [JsonPropertyName("error_description")]
  public string ErrorDescription { get; set; } = "";
}
