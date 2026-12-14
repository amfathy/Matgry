using Matgary.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matgary.Repository.Data.Configurations;

public class StockMovementConfig
    : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.Reference)
            .HasMaxLength(200);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId);

        builder.HasIndex(x => new
        {
            x.ProductId,
            x.CreatedAt
        });

        builder.ToTable(t =>
            t.HasCheckConstraint(
                "CK_StockMovement_Quantity",
                "[Quantity] > 0"));
    }
}