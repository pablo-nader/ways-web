using FluentAssertions;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using WAIs.Modules.Catalog.Application;
using WAIs.Modules.Catalog.Application.Products;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;
using Xunit;

namespace WAIs.UnitTests.Catalog;

public class BarcodeUniquenessTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly CatalogDbContext _db;

    public BarcodeUniquenessTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        DbContextOptions<CatalogDbContext> opts = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseSqlite(_connection)
            .Options;
        _db = new CatalogDbContext(opts);
        _db.Database.EnsureCreated();
    }

    [Fact]
    public async Task AddBarcode_throws_when_barcode_already_assigned_to_other_product()
    {
        Guid otherProduct = Guid.NewGuid();
        Guid clientId = Guid.NewGuid();
        await SeedProductAsync(otherProduct, clientId, "AAA");
        Guid newProduct = Guid.NewGuid();
        await SeedProductAsync(newProduct, clientId, "BBB");

        _db.ProductBarcodes.Add(new ProductBarcode
        {
            Id = Guid.NewGuid(),
            ProductId = otherProduct,
            Barcode = "7790000000001",
            BarcodeType = BarcodeType.Ean13,
            CreatedAt = DateTime.UtcNow,
        });
        await _db.SaveChangesAsync();

        AddBarcodeHandler handler = new(_db, Substitute.For<ICurrentUserAccessor>());
        Func<Task> act = () => handler.Handle(new AddBarcodeCommand(newProduct, "7790000000001", BarcodeType.Ean13, true), default);
        await act.Should().ThrowAsync<CatalogException>().Where(e => e.Code == "barcode_in_use");
    }

    private async Task SeedProductAsync(Guid id, Guid clientId, string code)
    {
        _db.Products.Add(new Product
        {
            Id = id,
            ClientId = clientId,
            Code = code,
            Name = $"P-{code}",
            UnitOfMeasureId = Guid.NewGuid(),
            PresentationId = Guid.NewGuid(),
            QuantityPerPresentation = 1m,
            BusinessUnitId = Guid.NewGuid(),
            TaxRateId = Guid.NewGuid(),
            IsActive = true,
            TracksStock = true,
            CreatedAt = DateTime.UtcNow,
        });
        await _db.SaveChangesAsync();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
