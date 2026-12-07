using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:0");

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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

await app.StartAsync();

var server = app.Services.GetRequiredService<IServer>();
var addressFeature = server.Features.Get<IServerAddressesFeature>();
var address = addressFeature?.Addresses.FirstOrDefault();
if (address != null)
{
  var port = new Uri(address).Port;
  Console.WriteLine($"ELECTRON_CORE_API_PORT:{port}");
  Console.Out.Flush();
}

await app.WaitForShutdownAsync();
