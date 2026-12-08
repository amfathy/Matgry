using AutoMapper;
using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgary.Core.Specification;
using Matgary.Repository.Data;
using Matgry.APIs.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace Matgry.APIs.Controller
{
    public class ProductController : ApiBaseController
    {
        // we will use object from GenericRepository

        private readonly IGenericRepository<Product> _productRepo;
        private readonly IMapper _mapper;

        public ProductController(IGenericRepository<Product> ProductRepo , IMapper mapper )
        {
            _productRepo = ProductRepo;
            _mapper = mapper;   
            
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsAsync()
        {
            var spec = new ProductWithTypeAndBrandSpecification();
            var result = await _productRepo.GetAllAsyncspec(spec);

             var output = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductToReturnDto>>(result); 
            return Ok(output);
        }

        // get element by id 
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProductAsync(int id)
        {
            var spec = new ProductWithTypeAndBrandSpecification(id); 
            var result = await _productRepo.Getbyspec(spec);

            var output = _mapper.Map<Product, ProductToReturnDto>(result);
            return Ok(output);
        }

        [HttpGet("by-price")]
        public async Task<ActionResult<IEnumerable<Product>>> GetByPrice(int price)
        {
            var spec = new ProductWithTypeAndBrandSpecification(p => p.Price == price);

            var result = await _productRepo.GetAllAsyncspec(spec); 
              
            var output = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductToReturnDto>>(result);
            return Ok(output);
        }
    }
}
    