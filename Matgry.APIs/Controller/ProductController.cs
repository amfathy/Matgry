using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgary.Core.Specification;
using Matgary.Repository.Data;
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
        public StoreContext _storeContext { get; set; }

        public ProductController(IGenericRepository<Product> ProductRepo , StoreContext storeContext)
        {
            _productRepo = ProductRepo;
            _storeContext = storeContext;   
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsAsync()
        {
            var spec = new ProductWithTypeAndBrandSpecification();
            var result = await _productRepo.GetAllAsyncspec(spec);
            return Ok(result);
        }

        // get element by id 
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProductAsync(int id)
        {
            var spec = new ProductWithTypeAndBrandSpecification(id); 
            var result = await _productRepo.GetbyIdspec(spec);
            return Ok(result); 
        }

        [HttpGet("by-price")]
        public async Task<ActionResult<IEnumerable<Product>>> GetByPrice(int price)
        {
            var result = await _productRepo.GetAllQuerable()
                .Where(x => x.Price == price).Include(x => x.productBrand).Include(x => x.productType)
                .ToListAsync();

            return Ok(result);
        }
    }
}
    