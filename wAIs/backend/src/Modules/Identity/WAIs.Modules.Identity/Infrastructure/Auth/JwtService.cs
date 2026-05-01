using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WAIs.Modules.Identity.Domain;

namespace WAIs.Modules.Identity.Infrastructure.Auth;

internal interface IJwtService
{
    string CreateAccessToken(User user, Role primaryRole, Guid? branchId, Guid? adminClientId);

    (string Token, string Hash) CreateRefreshToken();

    string HashRefreshToken(string token);
}

internal sealed class JwtService(IOptions<JwtSettings> options) : IJwtService
{
    private readonly JwtSettings _settings = options.Value;

    public string CreateAccessToken(User user, Role primaryRole, Guid? branchId, Guid? adminClientId)
    {
        List<Claim> claims =
        [
            new(IdentityClaims.UserId, user.Id.ToString()),
            new(IdentityClaims.Email, user.Email),
            new(IdentityClaims.FullName, user.FullName),
            new(IdentityClaims.Role, primaryRole.ToString()),
        ];

        if (branchId.HasValue)
        {
            claims.Add(new Claim(IdentityClaims.BranchId, branchId.Value.ToString()));
        }

        if (adminClientId.HasValue)
        {
            claims.Add(new Claim(IdentityClaims.AdminClientId, adminClientId.Value.ToString()));
        }

        SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(_settings.Secret));
        SigningCredentials creds = new(key, SecurityAlgorithms.HmacSha256);

        JwtSecurityToken token = new(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenExpirationMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public (string Token, string Hash) CreateRefreshToken()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(64);
        string token = Convert.ToBase64String(bytes);
        return (token, HashRefreshToken(token));
    }

    public string HashRefreshToken(string token)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
