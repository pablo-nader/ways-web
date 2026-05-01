using FluentAssertions;
using WAIs.Modules.Identity.Infrastructure.Auth;
using Xunit;

namespace WAIs.UnitTests.Identity;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_then_Verify_returns_true()
    {
        PasswordHasher hasher = new();
        string hash = hasher.Hash("S3cret-password!");
        hasher.Verify("S3cret-password!", hash).Should().BeTrue();
    }

    [Fact]
    public void Verify_returns_false_for_wrong_password()
    {
        PasswordHasher hasher = new();
        string hash = hasher.Hash("S3cret-password!");
        hasher.Verify("wrong", hash).Should().BeFalse();
    }

    [Fact]
    public void Hash_produces_unique_outputs_for_same_input()
    {
        PasswordHasher hasher = new();
        string a = hasher.Hash("same");
        string b = hasher.Hash("same");
        a.Should().NotBe(b);
    }
}
