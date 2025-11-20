using System.Text.RegularExpressions;
using ProductManagement.Objects;

namespace ProductManagement.Resolvers;
using AutoMapper;
public class BrandInitialsResolver:IValueResolver<Product, ProductProfileDTO, string>
{
    public string Resolve(Product source, ProductProfileDTO destination, string destMember, ResolutionContext context)
    {
        string brand = source.Brand;
        if (string.IsNullOrWhiteSpace(brand))
            return "?";
        brand = Regex.Replace(brand, @"[\W_]+", " ");
        var result = "";
        var brandWords = brand.Split(" ");
        if (brandWords.Length > 1)
        {
            result+=brandWords[0][0];
            result +=brandWords.Last()[0];
        }
        else
        {
            result=$"{brand[0]}";
        }
        return result.ToUpper();
    }
}