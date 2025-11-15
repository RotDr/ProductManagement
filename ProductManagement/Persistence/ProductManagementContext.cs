using ProductManagement.Objects;

namespace ProductManagement.Persistence;
using Microsoft.EntityFrameworkCore;

/*
 * Make these custom resolvers:
 *     ○ [ ] CategoryDisplayResolver for category display names
    ○ [ ] PriceFormatterResolver for currency formatting
    ○ [ ] ProductAgeResolver for human-readable product age
    ○ [ ] BrandInitialsResolver for brand initials
    ○ [ ] AvailabilityStatusResolver for stock status
 */
public class ProductManagementContext(DbContextOptions<ProductManagementContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
}