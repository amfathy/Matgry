using Matgry.APIs.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Service.Interfaces
{
    public interface IProductService
    {
        Task<ProductToReturnDto?> GetProductByIdAsync(int id);
    }
}
