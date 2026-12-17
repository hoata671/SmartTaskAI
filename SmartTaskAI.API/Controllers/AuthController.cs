using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartTaskAI.API.DTOs.Auth;
using SmartTaskAI.API.Helpers;
using SmartTaskAI.API.Interfaces;

namespace SmartTaskAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _authService.RegisterAsync(request, cancellationToken);

        if (response is null)
        {
            return Conflict(ApiResponse<AuthResponse>.Fail("Email is already registered."));
        }

        return Created(string.Empty, ApiResponse<AuthResponse>.Ok(response, "Registration successful."));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _authService.LoginAsync(request, cancellationToken);

        if (response is null)
        {
            return Unauthorized(ApiResponse<AuthResponse>.Fail("Invalid email or password."));
        }

        return Ok(ApiResponse<AuthResponse>.Ok(response, "Login successful."));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<object>>> Logout(CancellationToken cancellationToken)
    {
        var loggedOut = await _authService.LogoutAsync(User, cancellationToken);

        if (!loggedOut)
        {
            return BadRequest(ApiResponse<object>.Fail("Unable to logout with the current token."));
        }

        return Ok(ApiResponse<object>.Ok(new { }, "Logout successful."));
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<ApiResponse<UserResponse>> Me()
    {
        var user = new UserResponse
        {
            Id = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty,
            FullName = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty
        };

        return Ok(ApiResponse<UserResponse>.Ok(user));
    }
}
