namespace SmartTaskAI.API.DTOs.Auth;

public sealed class AuthResponse
{
    public string Token { get; init; } = string.Empty;

    public DateTime ExpiresAt { get; init; }

    public UserResponse User { get; init; } = new();
}
