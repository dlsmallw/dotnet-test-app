
using Microsoft.AspNetCore.Mvc;
using OAuthAPI.Models;
using OAuthAPI.Services;

namespace OAuthAPI.Controllers;

[ApiController]
[Route("api/oauth")]
public class OAuthController(OAuthCoordinator coordinator) : ControllerBase
{
  private readonly OAuthCoordinator _coordinator = coordinator;

  [HttpPost("{providerID}/start")]
  public async Task<ActionResult<OAuthStartResponse>> Start(string providerID)
  {
    try
    {
      var result = await _coordinator.StartAsync(providerID);
      return Ok(result);
    }
    catch (KeyNotFoundException)
    {
      return NotFound($"Provider with ID '{providerID}' not found.");
    }
    catch (NotSupportedException)
    {
      return NotFound($"Provider with ID '{providerID}' is not supported.");
    }
  }

  [HttpGet("sessions/{sessionID}")]
  public ActionResult<OAuthStatusResponse> Status(string sessionID)
  {
    var result = _coordinator.GetStatus(sessionID);
    return result is null
      ? NotFound($"Session with ID '{sessionID}' not found.")
      : Ok(result);
  }

  [HttpDelete("sessions/{sessionID}")]
  public IActionResult Cancel(string sessionID)
  {
    return _coordinator.Cancel(sessionID)
      ? Accepted()
      : NotFound($"Session with ID '{sessionID}' not found.");
  }
}

