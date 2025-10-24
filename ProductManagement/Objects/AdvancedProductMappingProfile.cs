namespace ProductManagement.Objects;

public class AdvancedProductMappingProfile : Profile 
{
    /*
     * ] Map CreateProductProfileRequest to Product with:
       ○ [ ] Auto-generated Id (Guid.NewGuid())
       ○ [ ] Auto-generated CreatedAt (DateTime.UtcNow)
       ○ [ ] Auto-set IsAvailable based on StockQuantity > 0
       ○ [ ] Ignore UpdatedAt
       ● [ ] Map Product to ProductProfileDto using custom resolvers:
       ○ [ ] CategoryDisplayResolver for category display names
       ○ [ ] PriceFormatterResolver for currency formatting
       ○ [ ] ProductAgeResolver for human-readable product age
       ○ [ ] BrandInitialsResolver for brand initials
       ○ [ ] AvailabilityStatusResolver for stock statu
     * 
     */
}