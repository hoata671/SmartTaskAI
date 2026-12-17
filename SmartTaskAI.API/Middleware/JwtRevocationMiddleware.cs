using System.IdentityModel.Tokens.Jwt;
using SmartTaskAI.API.Helpers;
using SmartTaskAI.API.Interfaces;

namespace SmartTaskAI.API.Middleware;

public sealed class JwtRevocationMiddleware
{
    private readonly RequestDelegate _next;

    public JwtRevocationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var jti = context.User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

            if (!string.IsNullOrWhiteSpace(jti))
            {
                var revokedTokenRepository =
                    context.RequestServices.GetRequiredService<IRevokedTokenRepository>();

                if (await revokedTokenRepository.IsRevokedAsync(jti, context.RequestAborted))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(
                        ApiResponse<object>.Fail("Token has been revoked."),
                        context.RequestAborted);
                    return;
                }
            }
        }

        await _next(context);
    }
}
