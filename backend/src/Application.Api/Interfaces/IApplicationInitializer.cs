namespace Application.Api.Interfaces;

public interface IApplicationInitializer
{
  Task InitializeAsync(
      CancellationToken cancellationToken);
}
