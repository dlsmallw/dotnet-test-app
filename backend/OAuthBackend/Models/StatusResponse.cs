namespace OAuthBackend.Models;

public sealed record OAuthStatusResponse(
    string SessionId,
    string Status,
    OAuthUserProfile? Profile,
    string? Error
);
