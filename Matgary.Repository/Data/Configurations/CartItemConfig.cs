
using Matgary.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matgary.Repository.Data.Configurations;

public class CartItemConfig
    : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.HasOne(x => x.ShoppingCart)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.ShoppingCartId);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId);

        builder.HasIndex(x => new
        {
            x.ShoppingCartId,
            x.ProductId
        }).IsUnique();

        builder.ToTable(t =>
            t.HasCheckConstraint(
                "CK_CartItem_Quantity",
                "[Quantity] > 0"));
    }
}
