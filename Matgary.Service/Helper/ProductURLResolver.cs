using AutoMapper;
using Matgary.Core.Entities;
using Matgry.APIs.DTOs;
using Microsoft.Extensions.Configuration;

namespace Matgry.APIs.Helper
{
    public class ProductURLResolver
        : IValueResolver<Product, ProductToReturnDto, string?>
    {
        private readonly IConfiguration _configuration;

        public ProductURLResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string? Resolve(
            Product source,
            ProductToReturnDto destination,
            string? destMember,
            ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureURL))
                return null;

            return $"{_configuration["ApiBaseUrl"]}/{source.PictureURL}";
        }
    }
}
