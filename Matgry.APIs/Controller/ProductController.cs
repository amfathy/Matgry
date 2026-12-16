using Matgary.Service.DTOs;
using Matgary.Service.Interfaces;
using Matgry.APIs.DTOs;
using Microsoft.AspNetCore.Mvc;


namespace Matgry.APIs.Controller
{
    public class ProductController : ApiBaseController
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductToReturnDto>> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product is null)
                return NotFound();

            return Ok(product);
        }




        /// <summary>
        ///  used to filter based on brand id , type id , sort , pagination 
        /// </summary>
        /// <param name="productParam"></param>
        /// <returns></returns>

        [HttpGet]
        //GET /api/product?brandId=1&typeId=2sort=priceAsc&
        public async Task<ActionResult<PaginationDto<ProductToReturnDto>>> GetProducts([FromQuery] ProductParam productParam)
        {
            var products = await _productService.GetProductsAsync(productParam);

            return Ok(products);

        }


    }

}
    