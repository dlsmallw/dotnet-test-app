using Microsoft.Extensions.Options;
using OAuthAPI.Configuration;

namespace OAuthAPI.Providers;

public class OAuthProviderRegistry(IOptions<OAuthOptions> options)
{
  // The configuration options for all OAuth providers, obtained from IOptions<OAuthOptions>.
  private readonly OAuthOptions _options = options.Value;

  // Retrieves an OAuth provider instance by its ID. Throws if the provider is not found or not supported.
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
