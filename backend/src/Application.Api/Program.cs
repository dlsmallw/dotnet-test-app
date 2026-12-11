
using Application.Api.Extensions;
using Application.Auth.Extensions;
using Application.Core.Extensions;
using Application.Infrastructure.Extensions;
using Application.Plugins.Extensions;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
  .AddJsonFile("appsettings.json", optional: true)
  .AddEnvironmentVariables();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCoreServices(builder.Configuration);
builder.Services.AddAuthenticationServices(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddPluginsServices(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
  {
      Status = "Healthy"
  }
));

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.UseDeveloperExceptionPage();
  app.MapOpenApi();
}

app.UseHttpsRedirection();
// app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseRouting();

app.MapControllers();

await app.Services.InitializeApplicationAsync();

await app.RunAsync();

var server = app.Services.GetRequiredService<IServer>();
var addressFeature = server.Features.Get<IServerAddressesFeature>();
var address = addressFeature?.Addresses.FirstOrDefault();
if (address != null)
{
  var port = new Uri(address).Port;
  Console.WriteLine($"ELECTRON_API_PORT:{port}");
  Console.Out.Flush();
}

await app.WaitForShutdownAsync();
