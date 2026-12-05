using System.Collections.Concurrent;
using OAuthBackend.Models;

namespace OAuthBackend.Services;

public sealed class OAuthSessionStore
{
  private readonly ConcurrentDictionary<string, OAuthSession> _sessions = new();

  public OAuthSession Create(
    string provider,
    string state,
    string verifier
  )
  {
    var session = new OAuthSession
    {
      ID = Guid.NewGuid().ToString("N"),
      Provider = provider,
      State = state,
      Verifier = verifier,
      CreatedAt = DateTimeOffset.UtcNow.UtcDateTime
    };

    _sessions[session.ID] = session;

    return session;
  }

  public OAuthSession? Get(string id)
  {
    _sessions.TryGetValue(id, out var session);
    return session;
  }

  public void Delete(string id)
  {
    _sessions.TryRemove(id, out _);
  }


}
