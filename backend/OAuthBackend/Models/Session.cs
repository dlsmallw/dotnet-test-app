
namespace OAuthBackend.Models;

public sealed class OAuthSession
{
    public required string Id { get; init; }
    public required string Provider { get; init; }
    public required string State { get; init; }
    public required string Verifier { get; init; }
    public required DateTime CreatedAt { get; init; }
    public string Status { get; set; } = "pending";
    public OAuthUserProfile? Profile { get; set; }
    public string? Error { get; set; }
    public CancellationTokenSource Cancellation { get; } = new();
    public object SyncRoot { get; } = new();
    public Task? Worker { get; set; }
}
