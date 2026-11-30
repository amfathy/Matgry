using Matgary.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Repository.Data.Configurations
{
    internal class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(50); 

            builder.Property(x =>x.Description).IsRequired().HasMaxLength(500); 

            builder.Property(x => x.PictureURL).IsRequired().HasMaxLength(250);

            builder.Property(x => x.Price).HasColumnType("decimal(18,2)");

            builder.HasOne(x => x.productBrand).WithMany().HasForeignKey(x => x.BrandId);

            builder.HasOne(x => x.productType).WithMany().HasForeignKey(x => x.TypeId);
        }
    }
}
