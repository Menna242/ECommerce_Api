using AutoMapper;
using ECommerce.Apis.Dtos;
using ECommerce.Domain.Entities;

namespace ECommerce.Apis.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductToReturnDtos>()
                .ForMember(b => b.Brand, O => O.MapFrom(s => s.Brand.Name))
                .ForMember(b => b.Type, O => O.MapFrom(s => s.Type.Name));
        }

        
    }
}
