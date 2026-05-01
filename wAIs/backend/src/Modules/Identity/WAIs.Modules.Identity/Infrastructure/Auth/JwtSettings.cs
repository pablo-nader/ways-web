namespace WAIs.Modules.Identity.Infrastructure.Auth;

internal sealed class JwtSettings
{
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "wais-api";
    public string Audience { get; set; } = "wais-web";
    public int AccessTokenExpirationMinutes { get; set; } = 15;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
