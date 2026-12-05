
namespace OAuthBackend.Models;

public sealed class OAuthUserProfile
{
  public string ProviderID { get; set; } = "";
  public string Id { get; set; } = "";
  public string Username { get; set; } = "";
  public string? DisplayName { get; set; } = null;
  public string? Email { get; set; } = null;
  public string? AvatarUrl { get; set; } = null;
}
