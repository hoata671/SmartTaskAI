using System.Security.Claims;
using SmartTaskAI.API.DTOs.Auth;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Interfaces;

public interface ITokenService
{
    AuthResponse CreateToken(User user);

    string? GetJti(ClaimsPrincipal principal);

    DateTime? GetExpirationUtc(ClaimsPrincipal principal);
}
