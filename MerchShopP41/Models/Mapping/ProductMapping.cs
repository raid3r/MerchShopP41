using AutoMapper;
using MerchShopP41.Models;
using MerchShopP41.Models.DTO;

namespace MerchShopP41.Models.Mapping;

public class ProductMapping: Profile
{
    public ProductMapping()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price));
    }
}
