using AutoMapper;
using ProductManagement.Objects;

namespace ProductManagement.Resolvers;

public class AvailabilityStatusResolver:IValueResolver<Product, ProductProfileDTO, string>
{
    public string Resolve(Product source, ProductProfileDTO destination, string destMember, ResolutionContext context)
    {
        var stock = source.StockQuantity;
        var isAvailable = source.IsAvailable;
        if (!isAvailable)
        {
            return "Out of stock";
        }

        if (stock == 0)
        {
            return "Unavailable";
        }

        if (stock == 1)
        {
            return "Last Item";
        }
        if (stock <= 5)
        {
            return "Limited Stock";
        }
        return "In Stock";
    }
}