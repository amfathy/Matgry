using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgary.Service.DTOs;
using Matgry.APIs.DTOs;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<Product?> GetProductWithDetailsAsync(int id);

    Task<IReadOnlyList<Product>> GetProductsWithDetailsAsync();

     Task<PaginationDto<Product>> GetProductsWithDetailsAsync(
     ProductParam productParam); 
}