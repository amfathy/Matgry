using Matgary.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Matgary.Repository.Data.DataSeed
{
    public static class StoreContextSeed
    {
        public static async Task  SeedAsync (StoreContext DbContext)
        {
            if (!DbContext.ProductBrands.Any())
            {
                var BrandsData = File.ReadAllText("../Matgary.Repository/Data/DataSeed/brands.json");
                var Brands = JsonSerializer.Deserialize<List<ProductBrand>>(BrandsData);

                if (Brands?.Count > 0)
                {
                    foreach (var brand in Brands)
                        await DbContext.Set<ProductBrand>().AddAsync(brand);
                    await DbContext.SaveChangesAsync();
                }

            }

            if (!DbContext.ProductTypes.Any())
            {
                var TypesData = File.ReadAllText("../Matgary.Repository/Data/DataSeed/types.json");
                var types = JsonSerializer.Deserialize<List<ProductType>>(TypesData);
                if (types?.Count > 0)
                {
                    foreach (var type in types)
                        await DbContext.Set<ProductType>().AddAsync(type);
                    await DbContext.SaveChangesAsync();
                }

            }
            if (!DbContext.Products.Any())
            {
                var ProductsData = File.ReadAllText("../Matgary.Repository/Data/DataSeed/products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(ProductsData);
                if (products?.Count > 0)
                {
                    foreach (var product in products)
                        await DbContext.Set<Product>().AddAsync(product);
                    await DbContext.SaveChangesAsync();
                }
            }

            if (!DbContext.DeliveryMethods.Any())
            {
                var DeliveryMethodData = File.ReadAllText("../Matgary.Repository/Data/DataSeed/DeliveryMethod.json");
                var DelMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(DeliveryMethodData);

                if(DelMethods?.Count > 0)
                {
                    foreach (var DeliveryMethod in DelMethods)
                        await DbContext.Set<DeliveryMethod>().AddAsync(DeliveryMethod); 
                    await DbContext.SaveChangesAsync();
                }
            }
           
        }
    }
}
