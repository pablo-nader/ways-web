using FluentAssertions;
using WAIs.Modules.Contacts.Application;
using Xunit;

namespace WAIs.UnitTests.Contacts;

public class FiscalIdentifierValidationTests
{
    [Theory]
    [InlineData("20-12345678-6")]
    [InlineData("20123456786")]
    [InlineData("30-50001091-2")]
    [InlineData("30500010912")]
    public void Valid_cuits_are_accepted(string value)
    {
        FiscalIdentifier.IsValid(value).Should().BeTrue();
    }

    [Theory]
    [InlineData("20-12345678-9")] // wrong check digit
    [InlineData("12345678901")]   // bad check digit
    [InlineData("123")]            // too short
    [InlineData("abcdefghijk")]    // letters
    [InlineData("")]                // empty
    [InlineData(null)]              // null
    public void Invalid_inputs_are_rejected(string? value)
    {
        FiscalIdentifier.IsValid(value).Should().BeFalse();
    }

    [Fact]
    public void Normalize_strips_separators_and_returns_canonical_form()
    {
        FiscalIdentifier.Normalize("20-12345678-6").Should().Be("20123456786");
    }

    [Fact]
    public void Normalize_returns_null_for_invalid_check_digit()
    {
        FiscalIdentifier.Normalize("20-12345678-9").Should().BeNull();
    }
}
