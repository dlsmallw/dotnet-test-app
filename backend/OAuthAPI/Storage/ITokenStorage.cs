using OAuthAPI.Models;

namespace OAuthAPI.Storage;

public interface ITokenStore
{
  Task SaveAsync(string providerID, string accountID, OAuthTokenResponse token);
  Task<OAuthTokenResponse?> GetAsync(string providerID, string accountID);
  Task DeleteAsync(string providerID, string accountID);
}
