using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using WAIs.Modules.Contacts.Application;
using WAIs.Modules.Contacts.Application.Contacts;
using WAIs.Modules.Contacts.Domain;
using WAIs.Modules.Contacts.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;
using Xunit;

namespace WAIs.UnitTests.Contacts;

public class ContactQueryFilterTests
{
    private static (ContactsDbContext Db, SqliteConnection Conn) NewDb()
    {
        SqliteConnection conn = new("Filename=:memory:");
        conn.Open();
        DbContextOptionsBuilder<ContactsDbContext> opts = new();
        opts.UseSqlite(conn);
        ContactsDbContext db = new(opts.Options);
        db.Database.EnsureCreated();
        return (db, conn);
    }

    [Fact]
    public async Task IsCustomer_filter_returns_only_customers()
    {
        (ContactsDbContext db, SqliteConnection conn) = NewDb();
        using SqliteConnection _ = conn;
        Guid clientId = Guid.NewGuid();
        db.Contacts.AddRange(
            new Contact { Id = Guid.NewGuid(), ClientId = clientId, Code = "C1", Name = "Cliente 1", IsCustomer = true, IsSupplier = false, CreatedAt = DateTime.UtcNow },
            new Contact { Id = Guid.NewGuid(), ClientId = clientId, Code = "P1", Name = "Proveedor 1", IsCustomer = false, IsSupplier = true, CreatedAt = DateTime.UtcNow },
            new Contact { Id = Guid.NewGuid(), ClientId = clientId, Code = "M1", Name = "Mixto", IsCustomer = true, IsSupplier = true, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        ListContactsHandler handler = new(db);
        PagedResult<ContactSummaryDto> result = await handler.Handle(
            new ListContactsQuery(clientId, null, IsCustomer: true, IsSupplier: null, IncludeInactive: false, 1, 50),
            CancellationToken.None);

        result.Total.Should().Be(2);
        result.Items.Should().OnlyContain(x => x.IsCustomer);
    }

    [Fact]
    public async Task IsSupplier_filter_returns_only_suppliers()
    {
        (ContactsDbContext db, SqliteConnection conn) = NewDb();
        using SqliteConnection _ = conn;
        Guid clientId = Guid.NewGuid();
        db.Contacts.AddRange(
            new Contact { Id = Guid.NewGuid(), ClientId = clientId, Code = "C1", Name = "Cliente 1", IsCustomer = true, IsSupplier = false, CreatedAt = DateTime.UtcNow },
            new Contact { Id = Guid.NewGuid(), ClientId = clientId, Code = "P1", Name = "Proveedor 1", IsCustomer = false, IsSupplier = true, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        ListContactsHandler handler = new(db);
        PagedResult<ContactSummaryDto> result = await handler.Handle(
            new ListContactsQuery(clientId, null, IsCustomer: null, IsSupplier: true, IncludeInactive: false, 1, 50),
            CancellationToken.None);

        result.Total.Should().Be(1);
        result.Items.Single().Code.Should().Be("P1");
    }

    [Fact]
    public async Task Soft_deleted_contacts_are_excluded()
    {
        (ContactsDbContext db, SqliteConnection conn) = NewDb();
        using SqliteConnection _ = conn;
        Guid clientId = Guid.NewGuid();
        ICurrentUserAccessor user = Substitute.For<ICurrentUserAccessor>();
        user.UserId.Returns(Guid.NewGuid());

        Contact a = new() { Id = Guid.NewGuid(), ClientId = clientId, Code = "A", Name = "A", IsCustomer = true, CreatedAt = DateTime.UtcNow };
        Contact b = new() { Id = Guid.NewGuid(), ClientId = clientId, Code = "B", Name = "B", IsCustomer = true, CreatedAt = DateTime.UtcNow };
        db.Contacts.AddRange(a, b);
        await db.SaveChangesAsync();

        await new DeleteContactHandler(db, user).Handle(new DeleteContactCommand(a.Id), CancellationToken.None);

        PagedResult<ContactSummaryDto> result = await new ListContactsHandler(db).Handle(
            new ListContactsQuery(clientId, null, null, null, IncludeInactive: false, 1, 50),
            CancellationToken.None);
        result.Total.Should().Be(1);
        result.Items.Single().Code.Should().Be("B");
    }
}
