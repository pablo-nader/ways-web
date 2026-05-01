using FluentAssertions;
using WAIs.Modules.Catalog.Application;
using Xunit;

namespace WAIs.UnitTests.Catalog;

public class PriceRoundingTests
{
    [Theory]
    [InlineData(99.5, 1.0, 100.0)]
    [InlineData(101.0, 5.0, 105.0)]
    [InlineData(100.0, 5.0, 100.0)]
    [InlineData(123.45, 0.5, 123.5)]
    [InlineData(123.4, 10.0, 130.0)]
    public void RoundUp_rounds_to_next_multiple(double price, double rounding, double expected)
    {
        decimal actual = PriceRounding.RoundUp((decimal)price, (decimal)rounding);
        actual.Should().Be((decimal)expected);
    }

    [Fact]
    public void RoundUp_returns_input_when_rounding_is_null()
    {
        PriceRounding.RoundUp(123.45m, null).Should().Be(123.45m);
    }

    [Fact]
    public void RoundUp_returns_input_when_rounding_is_zero()
    {
        PriceRounding.RoundUp(123.45m, 0m).Should().Be(123.45m);
    }
}
