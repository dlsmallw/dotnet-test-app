using System.Text.Json.Serialization;

namespace OAuthBackend.Models;

public sealed class OAuthTokenResponse
{
  [JsonPropertyName("access_token")]
  public string AccessToken { get; set; } = "";

  [JsonPropertyName("token_type")]
  public string TokenType { get; set; } = "";

  [JsonPropertyName("expires_in")]
  public int ExpiresIn { get; set; } = 0;

  [JsonPropertyName("refresh_token")]
  public string RefreshToken { get; set; } = "";

  [JsonPropertyName("scope")]
  public string Scope { get; set; } = "";

  [JsonPropertyName("error")]
  public string Error { get; set; } = "";

  [JsonPropertyName("error_description")]
  public string ErrorDescription { get; set; } = "";
}
