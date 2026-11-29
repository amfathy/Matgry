using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Core.Entities
{
    internal class Product : BaseEntity
    {
        public string?  Name { get; set; }

        public string? Description { get; set; }

        public string? PictureURL { get; set; }

        public decimal Price { get; set; }

        public int BrandId { get; set; }

        public int TypeId { get; set; }

        public ProductBrand productBrand { get; set; } = null!;

        public ProductType productType { get; set; } = null!;
    }
}
