using Matgary.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProductReviewConfig
    : IEntityTypeConfiguration<ProductReview>
{
    public void Configure(EntityTypeBuilder<ProductReview> builder)
    {
        builder.Property(x => x.Rating)
            .IsRequired();

        builder.ToTable(t =>
            t.HasCheckConstraint(
                "CK_ProductReview_Rating",
                "[Rating] >= 1 AND [Rating] <= 5"));

        builder.Property(x => x.Comment)
            .HasMaxLength(1000);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.ProductId
        }).IsUnique();
    }
}