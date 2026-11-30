using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace Matgry.APIs.Controller
{
    public class ProductController : ApiBaseController
    {
        // we will use object from GenericRepository

        private readonly IGenericRepository<Product> _productRepo;
        public ProductController(IGenericRepository<Product> ProductRepo)
        {
            _productRepo = ProductRepo;
        }

        // get element by id 
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsAsync()
        {
            var result = await _productRepo.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("id")]
        public async Task<ActionResult<Product>> GetProductAsync(int id)
        {
            var result = await _productRepo.GetByIdAsync(id);
            return Ok(result); 
        }

    }
}
    