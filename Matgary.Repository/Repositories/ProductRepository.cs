using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgary.Repository.Data;
using Matgary.Repository.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Matgary.Repository;

public class ProductRepository
    : GenericRepository<Product>, IProductRepository
{
    private readonly StoreContext _context;

    public ProductRepository(StoreContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<Product?> GetProductWithDetailsAsync(int id)
    {
        return await _context.Products
            .Include(p => p.productBrand)
            .Include(p => p.productType)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IReadOnlyList<Product>> GetProductsWithDetailsAsync()
    {
        return await _context.Products
            .Include(p => p.productBrand)
            .Include(p => p.productType)
            .ToListAsync();
    }
}