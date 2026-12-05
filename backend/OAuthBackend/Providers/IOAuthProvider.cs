using OAuthBackend.Configuration;
using OAuthBackend.Models;

namespace OAuthBackend.Providers;

public interface IOAuthProvider
{
  string ID { get; }

  OAuthProviderOptions Options { get; }

  string BuildAuthorizationUrl(
    string redirectUri,
    string state,
    string codeChallenge
  );

  Task<OAuthTokenResponse> ExchangeCodeAsync(
    HttpClient httpClient,
    string code,
    string redirectUri,
    string codeVerifier,
    CancellationToken cancellationToken
  );

  Task<OAuthUserProfile> GetProfileAsync(
    HttpClient httpClient,
    string accessToken,
    CancellationToken cancellationToken
  );
}
