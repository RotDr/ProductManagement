using ProductManagement.Objects;
using ProductManagement.Validators;

namespace ProductManagement.Features;
public record CreateProductProfileRequest
(
    string Name,
    string Brand,
    [ValidSKU()]
    string SKU,
    [ProductCategory(ProductCategory.Electronics,ProductCategory.Books,ProductCategory.Clothing,ProductCategory.Home)]
    ProductCategory Category,
    [PriceRange(1,9999)]
    decimal Price,
    DateTime ReleaseDate,
    string? ImageUrl,
    int StockQuantity = 1
);