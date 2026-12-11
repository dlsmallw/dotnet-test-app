using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Core.Extensions;

public static class CoreServiceExtensions
{
  public static IServiceCollection AddCoreServices(
    this IServiceCollection services,
    IConfiguration configuration)
  {
      // Core service registration logic here
      return services;
  }
}
