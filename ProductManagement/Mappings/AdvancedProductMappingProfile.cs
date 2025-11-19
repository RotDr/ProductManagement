
using AutoMapper;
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
        CreateMap<Product, ProductProfileDTO>().ForCtorParam(nameof(ProductProfileDTO.CategoryDisplayName),
            opt => opt.MapFrom((src, ctx) =>
                        new CategoryDisplayResolver()
                            .Resolve(src, null, null, ctx)))
            .ForCtorParam(nameof(ProductProfileDTO.FormattedPrice),
                opt => opt.MapFrom((src, ctx) =>
                    new PriceFormatterResolver()
                        .Resolve(src, null, null, ctx)))
            .ForCtorParam(nameof(ProductProfileDTO.AvailabilityStatus),
                opt => opt.MapFrom((src, ctx) =>
                    new AvailabilityStatusResolver()
                        .Resolve(src, null, null, ctx)))
            .ForCtorParam(nameof(ProductProfileDTO.BrandInitials),
                opt => opt.MapFrom((src, ctx) =>
                    new BrandInitialsResolver()
                        .Resolve(src, null, null, ctx)))
            .ForCtorParam(nameof(ProductProfileDTO.ProductAge),
                opt => opt.MapFrom((src, ctx) =>
                    new ProductAgeResolver()
                        .Resolve(src, null, null, ctx)))
            .ForCtorParam(nameof(ProductProfileDTO.ImageUrl),
                opt => opt.MapFrom(src => src.Category != ProductCategory.Home ? src.ImageUrl : null))
            .ForCtorParam(nameof(ProductProfileDTO.Price), opt
                => opt.MapFrom(src => src.Category != ProductCategory.Home ? src.Price : src.Price * (0.9m)))
            .ForCtorParam(nameof(ProductProfileDTO.ReleaseDate), opt => opt.MapFrom(src => src.ReleaseDate))
            .ForCtorParam(nameof(ProductProfileDTO.StockQuantity), opt => opt.MapFrom(src => src.StockQuantity))
            .ForCtorParam(nameof(ProductProfileDTO.Id), opt => opt.MapFrom(src => src.Id))
            .ForCtorParam(nameof(ProductProfileDTO.ImageUrl), opt => opt.MapFrom(src => src.ImageUrl))
            .ForCtorParam(nameof(ProductProfileDTO.Name), opt => opt.MapFrom(src => src.Name))
            .ForCtorParam(nameof(ProductProfileDTO.Brand), opt => opt.MapFrom(src => src.Brand))
            .ForCtorParam(nameof(ProductProfileDTO.ReleaseDate), opt => opt.MapFrom(src => src.ReleaseDate))
            .ForCtorParam(nameof(ProductProfileDTO.Price), opt => opt.MapFrom(src => src.Price))
            .ForCtorParam(nameof(ProductProfileDTO.CreatedAt), opt => opt.MapFrom(src => src.CreatedAt))
            .ForCtorParam(nameof(ProductProfileDTO.IsAvailable), opt => opt.MapFrom(src => src.IsAvailable))
            .ForCtorParam(nameof(ProductProfileDTO.SKU), opt => opt.MapFrom(src => src.SKU));
    }
}

