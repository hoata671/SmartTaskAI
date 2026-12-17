using System.Security.Claims;
using SmartTaskAI.API.DTOs.Auth;

namespace SmartTaskAI.API.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<bool> LogoutAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
}
