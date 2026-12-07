using OAuthAPI.Configuration;
using OAuthAPI.Providers;
using OAuthAPI.Services;
using OAuthAPI.Storage;

using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:0");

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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(
  new { status = "Healthy" }
));

// TODO: Implement method for fetching Electron app api token for more secure communication with the backend

await app.StartAsync();

var server = app.Services.GetRequiredService<IServer>();
var addressFeature = server.Features.Get<IServerAddressesFeature>();
var address = addressFeature?.Addresses.FirstOrDefault();
if (address != null)
{
  var port = new Uri(address).Port;
  Console.WriteLine($"ELECTRON_OAUTH_API_PORT:{port}");
  Console.Out.Flush();
}

app.MapControllers();


await app.WaitForShutdownAsync();
