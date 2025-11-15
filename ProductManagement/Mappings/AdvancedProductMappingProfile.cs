
using AutoMapper;
using ProductManagement.DTOS;
using ProductManagement.Features;
using ProductManagement.Objects;
using ProductManagement.Resolvers;

namespace ProductManagement.Mappings;
/*

    ● [ ] Map Product to ProductProfileDto using custom resolvers:
    ○ [ ] CategoryDisplayResolver for category display names done 
    ○ [ ] PriceFormatterResolver for currency formatting done
    ○ [ ] ProductAgeResolver for human-readable product age done
    ○ [ ] BrandInitialsResolver for brand initials done
    ○ [ ] AvailabilityStatusResolver for stock status done 
  *
  */
public class AdvancedProductMappingProfile : Profile
{
    public AdvancedProductMappingProfile()
    {
        CreateMap<Product, CreateProductProfileRequest>();

        CreateMap<CreateProductProfileRequest, Product>()
            .ConstructUsing(src => new Product(
                Guid.NewGuid(),
                src.Name,
                src.SKU,
                src.Category,
                src.Brand,
                src.ReleaseDate,
                DateTime.UtcNow,
                null,
                src.ImageUrl,
                src.StockQuantity,
                src.StockQuantity>0));
        CreateMap<Product, ProductProfileDTO>().ForMember(dest => dest.CategoryDisplayName,
                opt => opt.MapFrom<CategoryDisplayResolver>())
            .ForMember(dest => dest.FormattedPrice,
                opt => opt.MapFrom<PriceFormatterResolver>())
            .ForMember(dest => dest.AvailabilityStatus,
                opt => opt.MapFrom<AvailabilityStatusResolver>())
            .ForMember(dest => dest.BrandInitials,
                opt => opt.MapFrom<BrandInitialsResolver>())
            .ForMember(dest => dest.ProductAge,
                opt => opt.MapFrom<ProductAgeResolver>())
            .ForMember(dest => dest.ImageUrl,
                opt => opt.MapFrom(src => src.Category != ProductCategory.Home ? src.ImageUrl : null))
            .ForMember(dest => dest.Price, opt
                => opt.MapFrom(src => src.Category != ProductCategory.Home ? src.Price : src.Price * (0.9m)));


    }
}

