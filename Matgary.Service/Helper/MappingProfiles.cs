using AutoMapper;
using Matgary.Core.Entities;
using Matgry.APIs.DTOs;

namespace Matgry.APIs.Helper
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductToReturnDto>()
                .ForMember(x => x.productType, o => o.MapFrom(s => s.productType.Name))
                .ForMember(x => x.productBrand, o => o.MapFrom(s => s.productBrand.Name))
                .ForMember(x => x.PictureURL, o => o.MapFrom<ProductURLResolver>());
        }
    }
}
