using AutoMapper;
using Matgary.Core.Entities;
using Matgary.Service.DTOs;
using Matgary.Service.Interfaces;
using Matgry.APIs.DTOs;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductService( IProductRepository productRepository,IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<ProductToReturnDto?> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetProductWithDetailsAsync(id);

        if (product is null)
            return null;

        return _mapper.Map<ProductToReturnDto>(product);
    }

    public async Task<IEnumerable<ProductToReturnDto>> GetProductsAsync()
    {
        var products = await _productRepository.GetAllAsync();

        if (products is null)
            return null;

        return _mapper.Map<IEnumerable<ProductToReturnDto>>(products);
    }

    public async Task<PaginationDto<ProductToReturnDto>> GetProductsAsync(ProductParam productParam)
    {
        var products = await _productRepository.GetProductsWithDetailsAsync(productParam);

        if (products is null)
            return null;

        return new PaginationDto<ProductToReturnDto>
        {
            PageIndex = products.PageIndex,
            PageSize = products.PageSize,
            TotalCount = products.TotalCount,
            Data = _mapper.Map<IReadOnlyList<ProductToReturnDto>>(products.Data)
        };
    }
}