using Matgary.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matgary.Repository.Data.Configurations;

public class OrderConfig : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(x => x.SubTotal)
            .HasColumnType("decimal(18,2)");


        builder.HasOne(x => x.DeliveryMethod)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.DeliveryMethodId);

        builder.OwnsOne(o => o.ShippingAddress);
       
    }
}