using OAuthAPI.Configuration;
using OAuthAPI.Providers;
using OAuthAPI.Services;
using OAuthAPI.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<OAuthOptions>(
  builder.Configuration.GetSection("OAuth")
);

builder.Services.AddControllers();
builder.Services
  .AddSingleton<PKCEService>()
  .AddSingleton<OAuthSessionStore>()
  .AddSingleton<OAuthProviderRegistry>()
  .AddSingleton<OAuthCoordinator>()
  .AddSingleton<ITokenStore, InMemoryTokenStore>();

builder.Services.AddHttpClient("OAuth", client =>
{
  client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

// TODO: Implement method for fetching Electron app api token for more secure communication with the backend

app.MapControllers();
app.MapGet("/health", () => Results.Ok(
  new { status = "Healthy" }
));

app.Run();
