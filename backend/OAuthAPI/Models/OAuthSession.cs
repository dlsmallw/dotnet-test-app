
namespace OAuthAPI.Models;

public sealed class OAuthSession
{
  public required string ID { get; init; }  // The unique identifier for the OAuth session.
  public required string Provider { get; init; }  // The OAuth provider associated with the session.
  public required string State { get; init; }  // The state parameter used in the OAuth flow.
  public required string Verifier { get; init; }  // The code verifier used in the OAuth PKCE flow.
  public required DateTime CreatedAt { get; init; }  // The timestamp when the session was created.
  public string Status { get; set; } = "pending";  // The current status of the session (e.g., pending, completed, failed).
  public OAuthUserProfile? Profile { get; set; }  // The user's profile information retrieved from the OAuth provider.
  public string? Error { get; set; }  // Any error message associated with the session.
  public CancellationTokenSource Cancellation { get; } = new();  // The cancellation token source for the session's asynchronous operations.
  public object SyncRoot { get; } = new();  // An object used for synchronizing access to the session.
  public Task? Worker { get; set; }  // The task representing the session's ongoing work, if any.
}
