using System.Security.Claims;
using SmartTaskAI.API.DTOs.Auth;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRevokedTokenRepository _revokedTokenRepository;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUserRepository userRepository,
        IRevokedTokenRepository revokedTokenRepository,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _revokedTokenRepository = revokedTokenRepository;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse?> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var existingUser = await _userRepository.GetByEmailAsync(email, cancellationToken);

        if (existingUser is not null)
        {
            return null;
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        var createdUser = await _userRepository.CreateAsync(user, cancellationToken);

        return _tokenService.CreateToken(createdUser);
    }

    public async Task<AuthResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return null;
        }

        return _tokenService.CreateToken(user);
    }

    public async Task<bool> LogoutAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        var jti = _tokenService.GetJti(user);
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var expiresAt = _tokenService.GetExpirationUtc(user);

        if (string.IsNullOrWhiteSpace(jti) ||
            string.IsNullOrWhiteSpace(userId) ||
            expiresAt is null)
        {
            return false;
        }

        var existingRevokedToken = await _revokedTokenRepository.GetByJtiAsync(jti, cancellationToken);

        if (existingRevokedToken is not null)
        {
            return true;
        }

        await _revokedTokenRepository.CreateAsync(
            new RevokedToken
            {
                Jti = jti,
                UserId = userId,
                ExpiresAt = expiresAt.Value
            },
            cancellationToken);

        return true;
    }
}
