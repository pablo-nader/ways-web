using System.IdentityModel.Tokens.Jwt;
using FluentAssertions;
using Microsoft.Extensions.Options;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using Xunit;

namespace WAIs.UnitTests.Identity;

public class JwtServiceTests
{
    private static JwtService CreateService(JwtSettings? overrideSettings = null)
    {
        JwtSettings settings = overrideSettings ?? new JwtSettings
        {
            Secret = "unit-test-secret-which-must-be-32-or-more-chars",
            Issuer = "wais-test",
            Audience = "wais-test-aud",
            AccessTokenExpirationMinutes = 5,
            RefreshTokenExpirationDays = 1,
        };
        return new JwtService(Options.Create(settings));
    }

    [Fact]
    public void CreateAccessToken_includes_user_claims()
    {
        JwtService svc = CreateService();
        User user = new()
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            FullName = "User Example",
            PasswordHash = "x",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        Guid branchId = Guid.NewGuid();
        string token = svc.CreateAccessToken(user, Role.Cashier, branchId, adminClientId: null);

        JwtSecurityToken parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
        parsed.Claims.Should().Contain(c => c.Type == IdentityClaims.UserId && c.Value == user.Id.ToString());
        parsed.Claims.Should().Contain(c => c.Type == IdentityClaims.Email && c.Value == user.Email);
        parsed.Claims.Should().Contain(c => c.Type == IdentityClaims.Role && c.Value == nameof(Role.Cashier));
        parsed.Claims.Should().Contain(c => c.Type == IdentityClaims.BranchId && c.Value == branchId.ToString());
        parsed.Claims.Should().NotContain(c => c.Type == IdentityClaims.AdminClientId);
    }

    [Fact]
    public void CreateRefreshToken_returns_different_token_and_hash()
    {
        JwtService svc = CreateService();
        (string a, string aHash) = svc.CreateRefreshToken();
        (string b, string bHash) = svc.CreateRefreshToken();

        a.Should().NotBeNullOrEmpty();
        a.Should().NotBe(b);
        aHash.Should().NotBe(bHash);
        svc.HashRefreshToken(a).Should().Be(aHash);
    }
}
