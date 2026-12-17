namespace SmartTaskAI.API.Configurations;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string SecretKey { get; set; } = string.Empty;

    public string Issuer { get; set; } = "SmartTaskAI.API";

    public string Audience { get; set; } = "SmartTaskAI.Client";

    public int ExpirationMinutes { get; set; } = 60;
}
