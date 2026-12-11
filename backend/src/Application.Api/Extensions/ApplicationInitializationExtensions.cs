using Application.Api.Interfaces;

namespace Application.Api.Extensions;

public static class ApplicationExtensions
{
  public static async Task InitializeApplicationAsync(
        this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();

        var initializer = scope.ServiceProvider
            .GetRequiredService<IApplicationInitializer>();

        await initializer.InitializeAsync(
            CancellationToken.None);
    }
}

