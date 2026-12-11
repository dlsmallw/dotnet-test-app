using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Auth.Extensions;

public static class AuthenticationExtensions
{
  public static IServiceCollection AddAuthenticationServices(
    this IServiceCollection services,
    IConfiguration configuration)
  {
      // Authentication service registration logic here
      return services;
  }
}
