using System.Collections.Concurrent;
using OAuthAPI.Models;

namespace OAuthAPI.Services;

// Manages OAuth sessions, allowing creation, retrieval, and deletion of sessions.
public sealed class OAuthSessionStore
{
  // The in-memory store for OAuth sessions, keyed by session ID.
  private readonly ConcurrentDictionary<string, OAuthSession> _sessions = new();

  // Creates a new OAuth session with the specified provider, state, and verifier.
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

  // Retrieves an OAuth session by its ID, or null if not found.
  public OAuthSession? Get(string id)
  {
    _sessions.TryGetValue(id, out var session);
    return session;
  }

  // Deletes an OAuth session by its ID.
  public void Delete(string id)
  {
    _sessions.TryRemove(id, out _);
  }
}
