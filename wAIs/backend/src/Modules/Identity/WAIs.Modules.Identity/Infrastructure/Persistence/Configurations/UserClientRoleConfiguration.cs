using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Identity.Domain;

namespace WAIs.Modules.Identity.Infrastructure.Persistence.Configurations;

internal sealed class UserClientRoleConfiguration : IEntityTypeConfiguration<UserClientRole>
{
    public void Configure(EntityTypeBuilder<UserClientRole> builder)
    {
        builder.ToTable("user_client_roles");
        builder.HasKey(x => new { x.UserId, x.ClientId });
        builder.HasIndex(x => x.ClientId);
    }
}
