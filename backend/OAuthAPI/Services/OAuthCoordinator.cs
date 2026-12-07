using System.Collections.Concurrent;
using OAuthAPI.Models;
using OAuthAPI.Providers;
using OAuthAPI.Storage;

namespace OAuthAPI.Services;

public sealed class OAuthCoordinator(
  OAuthProviderRegistry providerRegistry,
  OAuthSessionStore sessionStore,
  PKCEService pkce,
  IHttpClientFactory httpClientFactory,
  ITokenStore tokenStore
  )
{
  private readonly OAuthProviderRegistry _providerRegistry = providerRegistry;
  private readonly OAuthSessionStore _sessionStore = sessionStore;
  private readonly PKCEService _pkce = pkce;
  private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
  private readonly ITokenStore _tokenStore = tokenStore;

  private readonly ConcurrentDictionary<string, OAuthCallbackListener> _callbackListeners = new();

  public async Task<OAuthStartResponse> StartAsync(
    string providerID
  )
  {
    var provider = _providerRegistry.Get(providerID);
    var verifier = _pkce.GenerateCodeVerifier();
    var challenge = _pkce.GenerateCodeChallenge(verifier);
    var state = _pkce.CreateState();
    var session = _sessionStore.Create(provider.ID, state, verifier);
    var listener = new OAuthCallbackListener();

    try
    {
      await listener.StartAsync(
        state,
        session.Cancellation.Token
      );

      _callbackListeners[state] = listener;
      var authorizationURL = provider.BuildAuthorizationUrl(
        listener.RedirectURI,
        state,
        challenge
      );

      session.Worker = ProcessAuthorizationAsync(
        session,
        provider,
        listener
      );

      return new OAuthStartResponse(
        session.ID,
        authorizationURL
      );
    }
    catch (Exception)
    {
      await listener.DisposeAsync();
      _sessionStore.Delete(session.ID);
      throw;
    }
  }

  private async Task ProcessAuthorizationAsync(
    OAuthSession session,
    IOAuthProvider provider,
    OAuthCallbackListener listener
  )
  {
    try
    {
      lock (session.SyncRoot) session.Status = "waiting";
      using var timeout = CancellationTokenSource
        .CreateLinkedTokenSource(session.Cancellation.Token);

      timeout.CancelAfter(TimeSpan.FromMinutes(3)); // TODO: Make the timeout duration configurable

      var callback = await listener.WaitAsync(TimeSpan.FromMinutes(3), timeout.Token); // TODO: Make the timeout duration configurable

      if (callback.State != session.State)
        throw new InvalidOperationException("Invalid state returned in OAuth callback.");

      lock (session.SyncRoot) session.Status = "exchanging";
      var http = _httpClientFactory.CreateClient("OAuth");

      var token = await provider.ExchangeCodeAsync(
        http,
        callback.Code,
        listener.RedirectURI,
        session.Verifier,
        timeout.Token
      );

      var profile = await provider.GetProfileAsync(
        http,
        token.AccessToken,
        timeout.Token
      );

      await _tokenStore.SaveAsync(
        provider.ID,
        profile.ID,
        token
      );

      lock (session.SyncRoot)
      {
        session.Profile = profile;
        session.Status = "completed";
      }
    }
    catch (OperationCanceledException)
    {
      lock (session.SyncRoot) session.Status = "cancelled";
    }
    catch (Exception e)
    {
      lock (session.SyncRoot)
      {
        session.Status = "failed";
        session.Error = e.Message;
      }
    }
    finally
    {
      _callbackListeners.TryRemove(session.ID, out _);
      await listener.DisposeAsync();
    }
  }

  public OAuthStatusResponse? GetStatus(string sessionID)
  {
    var session = _sessionStore.Get(sessionID);
    if (session == null) return null;

    lock (session.SyncRoot)
    {
      return new OAuthStatusResponse(
        session.ID,
        session.Status,
        session.Profile,
        session.Error
      );
    }
  }

  public bool Cancel(string SessionID)
  {
    var session = _sessionStore.Get(SessionID);

    if (session == null) return false;
    session.Cancellation.Cancel();
    return true;
  }
}
