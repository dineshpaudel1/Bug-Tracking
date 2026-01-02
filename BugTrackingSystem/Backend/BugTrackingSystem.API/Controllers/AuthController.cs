using BugTrackingSystem.Core.DTOs.Auth;
using BugTrackingSystem.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BugTrackingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto registerDto)
    {
        _logger.LogInformation("User registration attempt for email: {Email}", registerDto.Email);
        var result = await _authService.RegisterAsync(registerDto);
        _logger.LogInformation("User registered successfully: {Email}", registerDto.Email);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto loginDto)
    {
        _logger.LogInformation("User login attempt for email: {Email}", loginDto.Email);
        var result = await _authService.LoginAsync(loginDto);
        _logger.LogInformation("User logged in successfully: {Email}", loginDto.Email);
        return Ok(result);
    }
}
