using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgary.Repository.Data;
using Matgary.Repository.Repositories;
using Matgry.APIs.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Matgary.Repository;

public class ProductRepository: GenericRepository<Product>, IProductRepository
{
    private readonly StoreContext _context;

    public ProductRepository(StoreContext context): base(context)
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


    public async Task<IReadOnlyList<Product>> GetProductsWithDetailsAsync(ProductParam productParam)
    {
        var query = _context.Products.Include(p => p.productBrand).Include(p => p.productType).AsQueryable();

        if(productParam.brandId != null)
            query = query.Where(x => x.BrandId ==  productParam.brandId);
        if(productParam.typeId != null)
            query = query.Where(x=> x.TypeId == productParam.typeId);

        query = productParam.sort switch
        {
            "priceAsc" => query.OrderBy(x => x.Price),
            "priceDesc" => query.OrderByDescending(x => x.Price),
            "nameAsc" => query.OrderBy(x => x.Name),
            "nameDesc" => query.OrderByDescending(x => x.Name),
            _ => query.OrderBy(x => x.Id)
        }; 

        return await query.ToListAsync();
    }
}