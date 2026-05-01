using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace WAIs.IntegrationTests;

[Collection("postgres")]
public class AuthFlowTests(PostgresFixture fixture) : IClassFixture<PostgresFixture>, IDisposable
{
    private readonly PostgresFixture _fixture = fixture;
    private IdentityWebAppFactory? _factory;

    private IdentityWebAppFactory Factory => _factory ??= new IdentityWebAppFactory(_fixture);

    public void Dispose()
    {
        _factory?.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task Register_then_login_then_me_returns_user()
    {
        if (!_fixture.IsAvailable)
        {
            return;
        }

        HttpClient client = Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
        });

        HttpResponseMessage register = await client.PostAsJsonAsync("/api/identity/auth/register", new
        {
            email = "flow@example.com",
            password = "Sup3rSecret!",
            fullName = "Flow User",
        });
        register.StatusCode.Should().Be(HttpStatusCode.Created);

        HttpResponseMessage login = await client.PostAsJsonAsync("/api/identity/auth/login", new
        {
            email = "flow@example.com",
            password = "Sup3rSecret!",
        });
        login.EnsureSuccessStatusCode();
        LoginResponseDto? body = await login.Content.ReadFromJsonAsync<LoginResponseDto>();
        body.Should().NotBeNull();
        body!.AccessToken.Should().NotBeNullOrWhiteSpace();

        client.DefaultRequestHeaders.Authorization = new("Bearer", body.AccessToken);
        HttpResponseMessage me = await client.GetAsync("/api/identity/me");
        me.EnsureSuccessStatusCode();

        HttpResponseMessage dashboard = await client.GetAsync("/api/dashboard");
        dashboard.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Login_with_wrong_password_returns_401()
    {
        if (!_fixture.IsAvailable)
        {
            return;
        }

        HttpClient client = Factory.CreateClient();
        await client.PostAsJsonAsync("/api/identity/auth/register", new
        {
            email = "bad@example.com",
            password = "Sup3rSecret!",
            fullName = "Bad",
        });

        HttpResponseMessage login = await client.PostAsJsonAsync("/api/identity/auth/login", new
        {
            email = "bad@example.com",
            password = "wrong-password",
        });
        login.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Dashboard_without_token_returns_401()
    {
        if (!_fixture.IsAvailable)
        {
            return;
        }

        HttpClient client = Factory.CreateClient();
        HttpResponseMessage response = await client.GetAsync("/api/dashboard");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private sealed record LoginResponseDto(string AccessToken, int ExpiresInSeconds, MeDto User);
    private sealed record MeDto(Guid UserId, string Email, string FullName, string PrimaryRole);
}

[CollectionDefinition("postgres")]
public sealed class PostgresTestGroup : ICollectionFixture<PostgresFixture>;
