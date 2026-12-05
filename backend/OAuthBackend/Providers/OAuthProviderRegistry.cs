using Microsoft.Extensions.Options;
using OAuthBackend.Configuration;

namespace OAuthBackend.Providers;

public class OAuthProviderRegistry(IOptions<OAuthOptions> options)
{
  private readonly OAuthOptions _options = options.Value;

  public IOAuthProvider Get(string providerID)
  {
    if (!_options.Providers.TryGetValue(
      providerID, out var config
    ))
    {
      throw new KeyNotFoundException(
        $"Provider with ID '{providerID}' not found."
      );
    }

    return providerID.ToLowerInvariant() switch
    {
      // Add supported providers here, for example:
      // "google" => new GoogleOAuthProvider(config),

      _ => throw new NotSupportedException(
        $"Provider with ID '{providerID}' is not supported."
      )
    }
    ;
  }
}
