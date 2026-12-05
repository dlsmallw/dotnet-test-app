using System.Security.Cryptography;
using System.Text;

namespace OAuthBackend.Services;

public sealed class PKCEService
{
  // Converts a byte array to a Base64 URL-encoded string without padding.
  private static string Base64Url(byte[] bytes)
  {
    return Convert.ToBase64String(bytes)
      .TrimEnd('=')
      .Replace('+', '-')
      .Replace('/', '_');
  }

  // Generates a cryptographically secure code verifier.
  public string GenerateCodeVerifier()
  {
    return Base64Url(RandomNumberGenerator.GetBytes(32));
  }

  // Generates a code challenge from the given code verifier using SHA-256.
  public string GenerateCodeChallenge(string codeVerifier)
  {
    var hash = SHA256.HashData(
      Encoding.ASCII.GetBytes(codeVerifier)
    );

    return Base64Url(hash);
  }

  // Creates a cryptographically secure state parameter for OAuth requests.
  public string CreateState()
  {
      return Base64Url(RandomNumberGenerator.GetBytes(32));
  }
}
