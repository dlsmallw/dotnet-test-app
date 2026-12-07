using OAuthAPI.Configuration;
using OAuthAPI.Models;

namespace OAuthAPI.Providers;

public interface IOAuthProvider
{
  // The unique identifier for the OAuth provider.
  string ID { get; }

  // The configuration options for the OAuth provider.
  OAuthProviderOptions Options { get; }

  // Builds the authorization URL for the OAuth provider with the specified parameters.
  string BuildAuthorizationUrl(
    string redirectUri,
    string state,
    string codeChallenge
  );

  // Exchanges the authorization code for an access token.
  Task<OAuthTokenResponse> ExchangeCodeAsync(
    HttpClient httpClient,
    string code,
    string redirectUri,
    string codeVerifier,
    CancellationToken cancellationToken
  );

  // Retrieves the user's profile information using the access token.
  Task<OAuthUserProfile> GetProfileAsync(
    HttpClient httpClient,
    string accessToken,
    CancellationToken cancellationToken
  );
}
