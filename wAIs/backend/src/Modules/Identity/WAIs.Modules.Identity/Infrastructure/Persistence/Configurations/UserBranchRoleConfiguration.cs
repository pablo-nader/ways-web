using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Identity.Domain;

namespace WAIs.Modules.Identity.Infrastructure.Persistence.Configurations;

internal sealed class UserBranchRoleConfiguration : IEntityTypeConfiguration<UserBranchRole>
{
    public void Configure(EntityTypeBuilder<UserBranchRole> builder)
    {
        builder.ToTable("user_branch_roles");
        builder.HasKey(x => new { x.UserId, x.BranchId });
        builder.HasIndex(x => x.BranchId);
    }
}
