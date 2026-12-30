using Matgary.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matgary.Repository.Data.Configurations;

public class ProductReviewConfig : IEntityTypeConfiguration<ProductReview>
{
    public void Configure(EntityTypeBuilder<ProductReview> builder)
    {
        builder.Property(review => review.Rating)
            .IsRequired();

        builder.ToTable(table => table.HasCheckConstraint(
            "CK_ProductReview_Rating",
            "[Rating] >= 1 AND [Rating] <= 5"));

        builder.Property(review => review.Comment)
            .HasMaxLength(1000);

        builder.HasOne(review => review.Product)
            .WithMany()
            .HasForeignKey(review => review.ProductId);

        builder.HasIndex(review => new
        {
            review.UserId,
            review.ProductId
        }).IsUnique();
    }
}
