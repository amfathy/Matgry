using Matgary.Core.Entities;
using System.Text.Json.Serialization;

namespace Matgry.APIs.DTOs
{
    public class ProductToReturnDto 
    {
        public string? Name { get; set; }

        public string? Description { get; set; }

        [JsonPropertyName("PictureUrl")]
        public string? PictureURL { get; set; }

        public decimal Price { get; set; }

        [JsonPropertyName("ProductBrandId")]
        public int BrandId { get; set; }

        [JsonPropertyName("ProductTypeId")]
        public int TypeId { get; set; }

        public string productBrand { get; set; }

        public string productType { get; set; }
    }
}
