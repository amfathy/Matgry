using Matgary.Core.Entities;
using Matgary.Core.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<Product?> GetProductWithDetailsAsync(int id);

    Task<IReadOnlyList<Product>> GetProductsWithDetailsAsync();
}