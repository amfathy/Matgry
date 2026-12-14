using AutoMapper;
using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgary.Core.Specification;
using Matgary.Repository.Data;
using Matgary.Service.Interfaces;
using Matgry.APIs.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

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
    }



}
    