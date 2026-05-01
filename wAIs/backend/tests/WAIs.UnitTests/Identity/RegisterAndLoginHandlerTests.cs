using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WAIs.Modules.Identity.Application;
using WAIs.Modules.Identity.Application.Auth;
using WAIs.Modules.Identity.Application.Auth.Login;
using WAIs.Modules.Identity.Application.Auth.Register;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;
using Xunit;

namespace WAIs.UnitTests.Identity;

public class RegisterAndLoginHandlerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly IdentityDbContext _db;
    private readonly JwtService _jwt;
    private readonly PasswordHasher _hasher = new();

    public RegisterAndLoginHandlerTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        DbContextOptions<IdentityDbContext> options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseSqlite(_connection)
            .Options;
        _db = new IdentityDbContext(options);
        _db.Database.EnsureCreated();

        _jwt = new JwtService(Options.Create(new JwtSettings
        {
            Secret = "unit-test-secret-which-must-be-32-or-more-chars-long",
            Issuer = "wais-test",
            Audience = "wais-test-aud",
            AccessTokenExpirationMinutes = 5,
            RefreshTokenExpirationDays = 1,
        }));
    }

    [Fact]
    public async Task Register_creates_user_with_hashed_password()
    {
        RegisterHandler handler = new(_db, _hasher);
        var me = await handler.Handle(new RegisterCommand("New@Mail.com", "Sup3rSecret!", "New User"), default);
        me.Email.Should().Be("new@mail.com");

        User stored = await _db.Users.SingleAsync();
        stored.PasswordHash.Should().NotBe("Sup3rSecret!");
        _hasher.Verify("Sup3rSecret!", stored.PasswordHash).Should().BeTrue();
    }

    [Fact]
    public async Task Register_with_existing_email_throws()
    {
        RegisterHandler handler = new(_db, _hasher);
        await handler.Handle(new RegisterCommand("dup@mail.com", "Sup3rSecret!", "Dup"), default);

        Func<Task> act = async () =>
            await handler.Handle(new RegisterCommand("dup@mail.com", "Other!12345", "Dup2"), default);
        await act.Should().ThrowAsync<IdentityException>().Where(e => e.Code == "auth.email_exists");
    }

    [Fact]
    public async Task Login_with_correct_password_returns_token()
    {
        await new RegisterHandler(_db, _hasher)
            .Handle(new RegisterCommand("login@mail.com", "Sup3rSecret!", "L"), default);

        IUserContextQueryService context = new UserContextQueryService(_db);
        IOptions<JwtSettings> opts = Options.Create(new JwtSettings
        {
            Secret = "unit-test-secret-which-must-be-32-or-more-chars-long",
            Issuer = "wais-test",
            Audience = "wais-test-aud",
            AccessTokenExpirationMinutes = 5,
            RefreshTokenExpirationDays = 1,
        });
        LoginHandler handler = new(_db, _hasher, _jwt, context, opts);

        var result = await handler.Handle(new LoginCommand("login@mail.com", "Sup3rSecret!"), default);
        result.Response.AccessToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBeNullOrEmpty();
        (await _db.RefreshTokens.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Login_with_wrong_password_throws_invalid_credentials()
    {
        await new RegisterHandler(_db, _hasher)
            .Handle(new RegisterCommand("bad@mail.com", "Sup3rSecret!", "L"), default);

        IUserContextQueryService context = new UserContextQueryService(_db);
        IOptions<JwtSettings> opts = Options.Create(new JwtSettings
        {
            Secret = "unit-test-secret-which-must-be-32-or-more-chars-long",
            Issuer = "wais-test",
            Audience = "wais-test-aud",
        });
        LoginHandler handler = new(_db, _hasher, _jwt, context, opts);

        Func<Task> act = async () =>
            await handler.Handle(new LoginCommand("bad@mail.com", "WRONG"), default);
        await act.Should().ThrowAsync<IdentityException>().Where(e => e.Code == "auth.invalid_credentials");
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
