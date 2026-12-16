using Matgary.Service.DTOs;
using Matgry.APIs.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Service.Interfaces
{
    public interface IProductService
    {
        Task<ProductToReturnDto?> GetProductByIdAsync(int id);

        Task<IEnumerable<ProductToReturnDto>> GetProductsAsync();

        Task<PaginationDto<ProductToReturnDto>> GetProductsAsync(ProductParam productParam);
    }
}
