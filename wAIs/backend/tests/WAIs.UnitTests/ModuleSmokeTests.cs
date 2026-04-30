using FluentAssertions;
using WAIs.Modules.Catalog;
using WAIs.Modules.Identity;
using WAIs.Modules.Sales;
using Xunit;

namespace WAIs.UnitTests;

public class ModuleSmokeTests
{
    [Fact]
    public void Identity_module_exposes_expected_name()
    {
        new IdentityModule().Name.Should().Be("identity");
    }

    [Fact]
    public void Catalog_module_exposes_expected_name()
    {
        new CatalogModule().Name.Should().Be("catalog");
    }

    [Fact]
    public void Sales_module_exposes_expected_name()
    {
        new SalesModule().Name.Should().Be("sales");
    }
}
