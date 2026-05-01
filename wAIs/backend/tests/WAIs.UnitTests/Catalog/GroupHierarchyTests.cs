using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using WAIs.Modules.Catalog.Application;
using WAIs.Modules.Catalog.Application.ClientPadrones;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;
using Xunit;

namespace WAIs.UnitTests.Catalog;

public class GroupHierarchyTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly CatalogDbContext _db;
    private readonly Guid _clientId = Guid.NewGuid();

    public GroupHierarchyTests()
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
    public async Task UpdateGroup_rejects_self_as_parent()
    {
        Group g = new() { Id = Guid.NewGuid(), ClientId = _clientId, Code = "A", Name = "A", IsActive = true, CreatedAt = DateTime.UtcNow };
        _db.Groups.Add(g);
        await _db.SaveChangesAsync();

        UpdateGroupHandler handler = new(_db);
        Func<Task> act = () => handler.Handle(new UpdateGroupCommand(g.Id, g.Id, "A", true), default);
        await act.Should().ThrowAsync<CatalogException>().Where(e => e.Code == "cycle");
    }

    [Fact]
    public async Task UpdateGroup_rejects_cycle_through_descendant()
    {
        // root -> child; trying to set root.parent = child must fail.
        Group root = new() { Id = Guid.NewGuid(), ClientId = _clientId, Code = "R", Name = "R", IsActive = true, CreatedAt = DateTime.UtcNow };
        Group child = new() { Id = Guid.NewGuid(), ClientId = _clientId, ParentGroupId = root.Id, Code = "C", Name = "C", IsActive = true, CreatedAt = DateTime.UtcNow };
        _db.Groups.AddRange(root, child);
        await _db.SaveChangesAsync();

        UpdateGroupHandler handler = new(_db);
        Func<Task> act = () => handler.Handle(new UpdateGroupCommand(root.Id, child.Id, "R", true), default);
        await act.Should().ThrowAsync<CatalogException>().Where(e => e.Code == "cycle");
    }

    [Fact]
    public async Task DeleteGroup_with_children_is_rejected()
    {
        Group root = new() { Id = Guid.NewGuid(), ClientId = _clientId, Code = "R", Name = "R", IsActive = true, CreatedAt = DateTime.UtcNow };
        Group child = new() { Id = Guid.NewGuid(), ClientId = _clientId, ParentGroupId = root.Id, Code = "C", Name = "C", IsActive = true, CreatedAt = DateTime.UtcNow };
        _db.Groups.AddRange(root, child);
        await _db.SaveChangesAsync();

        DeleteGroupHandler handler = new(_db, Substitute.For<ICurrentUserAccessor>());
        Func<Task> act = () => handler.Handle(new DeleteGroupCommand(root.Id), default);
        await act.Should().ThrowAsync<CatalogException>().Where(e => e.Code == "conflict");
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
