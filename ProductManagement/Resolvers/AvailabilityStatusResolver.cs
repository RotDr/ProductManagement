using AutoMapper;
using ProductManagement.DTOS;
using ProductManagement.Objects;

namespace ProductManagement.Resolvers;

public class AvailabilityStatusResolver:IValueResolver<Product, ProductProfileDTO, string>
{
    public string Resolve(Product source, ProductProfileDTO destination, string destMember, ResolutionContext context)
    {
        var stock = source.StockQuantity;
        if (stock == 0)
        {
            return "Out of stock";
        }

        if (stock == 1)
        {
            return "Last item";
        }

        if (stock <= 5)
        {
            return "Limited Stock";
        }

        return "In Stock";
    }
}