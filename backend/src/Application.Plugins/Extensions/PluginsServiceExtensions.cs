using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Plugins.Extensions;

public static class PluginsExtensions
{
  public static IServiceCollection AddPluginsServices(
    this IServiceCollection services,
    IConfiguration configuration)
  {
      // Plugins service registration logic here
      return services;
  }
}
