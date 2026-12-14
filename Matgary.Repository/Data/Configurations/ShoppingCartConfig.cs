
using Matgary.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matgary.Repository.Data.Configurations;

public class ShoppingCartConfig
    : IEntityTypeConfiguration<ShoppingCart>
{
    public void Configure(EntityTypeBuilder<ShoppingCart> builder)
    {
        builder.HasOne(x => x.User)
            .WithOne()
            .HasForeignKey<ShoppingCart>(x => x.UserId);

        builder.HasIndex(x => x.UserId)
            .IsUnique();
    }
}
