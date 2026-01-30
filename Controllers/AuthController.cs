using LogoAdapter.Api.Application.DTOs;
using LogoAdapter.Api.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LogoAdapter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ILogoSession _logoSession;
    private readonly ILogger<AuthController> _logger;

    public AuthController(ILogoSession logoSession, ILogger<AuthController> logger)
    {
        _logoSession = logoSession;
        _logger = logger;
    }

    /// <summary>
    /// Tests Logo connection with provided credentials
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            _logger.LogInformation("Login attempt for firm {FirmNo}, period {Period}", 
                request.FirmNo, request.Period);

            var success = await _logoSession.TestConnectionAsync(request);

            if (success)
            {
                return Ok(ApiResponse.CreateSuccess("Logo session başarılı"));
            }

            return BadRequest(ApiResponse.CreateError("LG-401", "Logo oturum açma başarısız"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed");
            return StatusCode(500, ApiResponse.CreateError("LG-500", ex.Message));
        }
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}
