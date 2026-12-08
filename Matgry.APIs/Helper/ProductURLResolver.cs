using AutoMapper;
using Matgary.Core.Entities;
using Matgry.APIs.DTOs;
using Microsoft.IdentityModel.Tokens;

namespace Matgry.APIs.Helper
{
    public class ProductURLResolver : IValueResolver< Product, ProductToReturnDto, string>
    {
        private IConfiguration _configuration;

        public ProductURLResolver(IConfiguration configuration)
        {
            _configuration = configuration; 
        }
        public string Resolve(Product source, ProductToReturnDto destination, string destMember, ResolutionContext context)
        {
            if (source.PictureURL.IsNullOrEmpty())
                return "";

            return $"{_configuration["ApiBaseUrl"]}/{source.PictureURL}";
        }
    }
}
