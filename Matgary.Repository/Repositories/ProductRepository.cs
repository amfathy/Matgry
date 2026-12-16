using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgary.Repository.Data;
using Matgary.Repository.Repositories;
using Matgary.Service.DTOs;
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


    public async Task<PaginationDto<Product>> GetProductsWithDetailsAsync(
     ProductParam productParam)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.productBrand)
            .Include(p => p.productType)
            .AsQueryable();

        // Filtering
        if (productParam.Id.HasValue)
            query = query.Where(x => x.Id == productParam.Id.Value);

        if (productParam.brandId.HasValue)
            query = query.Where(x => x.BrandId == productParam.brandId.Value);

        if (productParam.typeId.HasValue)
            query = query.Where(x => x.TypeId == productParam.typeId.Value);

        // Sorting
        query = productParam.sort switch
        {
            "priceAsc" => query.OrderBy(x => x.Price).ThenBy(x => x.Id),
            "priceDesc" => query.OrderByDescending(x => x.Price).ThenBy(x => x.Id),
            "nameAsc" => query.OrderBy(x => x.Name).ThenBy(x => x.Id),
            "nameDesc" => query.OrderByDescending(x => x.Name).ThenBy(x => x.Id),
            _ => query.OrderBy(x => x.Id)
        };

        var totalCount = await query.CountAsync();

        // Pagination
        var skip = (productParam.PageIndex - 1) * productParam.PageSize;

        var data =  await query
            .Skip(skip)
            .Take(productParam.PageSize)
            .ToListAsync();

        return new PaginationDto<Product>
        {
            PageIndex = productParam.PageIndex,
            PageSize = productParam.PageSize,
            TotalCount = totalCount,
            Data = data
        };
    }
}