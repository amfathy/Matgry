using AutoMapper;
using Matgary.Service.Interfaces;
using Matgry.APIs.DTOs;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductService(
        IProductRepository productRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<ProductToReturnDto?> GetProductByIdAsync(int id)
    {
        var product =
            await _productRepository.GetProductWithDetailsAsync(id);

        if (product is null)
            return null;

        return _mapper.Map<ProductToReturnDto>(product);
    }
}