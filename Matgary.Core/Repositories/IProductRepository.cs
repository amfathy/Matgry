using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgry.APIs.DTOs;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<Product?> GetProductWithDetailsAsync(int id);

    Task<IReadOnlyList<Product>> GetProductsWithDetailsAsync();

    Task<IReadOnlyList<Product>> GetProductsWithDetailsAsync(ProductParam productParam); 
}