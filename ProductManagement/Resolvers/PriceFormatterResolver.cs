using System.Globalization;
using ProductManagement.DTOS;
using ProductManagement.Objects;

namespace ProductManagement.Resolvers;
using AutoMapper;

public class PriceFormatterResolver: IValueResolver<Product, ProductProfileDTO, string>
{
    public string Resolve(Product source, ProductProfileDTO destination, string destMember, ResolutionContext context)
    {
        return source.Price.ToString("C2", CultureInfo.CurrentCulture);
    }
}
