using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Matgary.Core.Entities
{
    public class Product : BaseEntity
    {
        public string?  Name { get; set; }

        public string? Description { get; set; }
       
        [JsonPropertyName("PictureUrl")]
        public string? PictureURL { get; set; }

        public decimal Price { get; set; }
        
        [JsonPropertyName("ProductBrandId")]
        public int BrandId { get; set; }
       
        [JsonPropertyName("ProductTypeId")]
        public int TypeId { get; set; }

        public ProductBrand productBrand { get; set; } 

        public ProductType productType { get; set; } 
    }
}
