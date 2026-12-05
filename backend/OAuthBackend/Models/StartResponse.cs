namespace OAuthBackend.Models;

public sealed record OAuthStartResponse(
    string SessionId,
    string AuthorizationUrl
);
