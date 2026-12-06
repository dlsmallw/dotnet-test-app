using System.Security.Cryptography;
using System.Text;

using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

namespace OAuthBackend.Services;

public sealed record OAuthCallbackResult(
  string Code,
  string State
);

public sealed class OAuthCallbackListener : IAsyncDisposable
{
  private WebApplication? _app;

  private readonly TaskCompletionSource<OAuthCallbackResult> _completion = new(
    TaskCreationOptions.RunContinuationsAsynchronously
  );

  public string RedirectURI { get; private set; } = "";

  public async Task StartAsync(
    string expectedState,
    CancellationToken cancellationToken
  )
  {
    var builder = WebApplication.CreateSlimBuilder();
    builder.WebHost.UseUrls("http://127.0.0.1:0");

    _app = builder.Build();
    _app.MapGet("/callback", (
      string? code,
      string? state,
      string? error
    ) =>
    {
      if (
        state is null ||
        !CryptographicOperations.FixedTimeEquals(
          Encoding.UTF8.GetBytes(state),
          Encoding.UTF8.GetBytes(expectedState)
        )
      )
      {
        return Results.BadRequest("Invalid OAuth State");
      }

      if (!string.IsNullOrEmpty(error))
      {
        _completion.TrySetException(
          new InvalidOperationException(
            $"OAuth authorization failed: {error}"
          )
        );

        return Results.Content(
          "<h2>Authorization failed.</h2>",
          "text/html"
        );
      }

      if (string.IsNullOrWhiteSpace(code))
      {
        _completion.TrySetException(
          new InvalidOperationException(
            "OAuth authorization failed: Missing code"
          )
        );

        return Results.Content(
          "<h2>Authorization failed.</h2>",
          "text/html"
        );
      }

      _completion.TrySetResult(new OAuthCallbackResult(code, state));
      return Results.Content(
        "<h2>Authorization succeeded. You may close this window.</h2>",
        "text/html"
      );
    });

    await _app.StartAsync(cancellationToken);

    var server = _app.Services.GetRequiredService<IServer>();
    var adresses = server.Features.Get<IServerAddressesFeature>()!.Addresses;
    var adress = adresses.Single();
    RedirectURI = new Uri(new Uri(adress), "/callback").ToString();
  }

  public Task<OAuthCallbackResult> WaitAsync(
    TimeSpan timeout,
    CancellationToken cancellationToken
  )
  {
    return _completion.Task.WaitAsync(
      timeout,
      cancellationToken
    );
  }

    public async ValueTask DisposeAsync()
    {
      if (_app is not null)
      {
        await _app.StopAsync();
        await _app.DisposeAsync();
      }
    }
}
