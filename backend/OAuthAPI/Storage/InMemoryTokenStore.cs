using System.Collections.Concurrent;
using OAuthAPI.Models;

namespace OAuthAPI.Storage;

public sealed class InMemoryTokenStore : ITokenStore
{
  private readonly ConcurrentDictionary<string, OAuthTokenResponse> _tokenStore = new();

  private static string Key(string providerID, string accountID) => $"{providerID}:{accountID}";

  public Task SaveAsync(
    string providerID,
    string accountID,
    OAuthTokenResponse token
  )
  {
    _tokenStore[Key(providerID, accountID)] = token;
    return Task.CompletedTask;
  }

  public Task<OAuthTokenResponse?> GetAsync(
    string providerID,
    string accountID
  )
  {
    _tokenStore.TryGetValue(Key(providerID, accountID), out var token);
    return Task.FromResult(token);
  }

  public Task DeleteAsync(string providerID, string accountID)
  {
    _tokenStore.TryRemove(Key(providerID, accountID), out _);
    return Task.CompletedTask;
  }
}
