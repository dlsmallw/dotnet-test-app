
namespace OAuthAPI.Models;

public sealed class OAuthUserProfile
{
  public string ProviderID { get; set; } = "";  // The ID of the OAuth provider.
  public string ID { get; set; } = "";  // The unique identifier for the user within the provider.
  public string Username { get; set; } = "";  // The username of the user.
  public string? DisplayName { get; set; } = null;  // The display name of the user, if available.
  public string? Email { get; set; } = null;  // The email address of the user, if available.
  public string? AvatarUrl { get; set; } = null;  // The URL of the user's avatar, if available.
}
