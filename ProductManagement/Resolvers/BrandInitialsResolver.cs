using System.Text.RegularExpressions;
using ProductManagement.DTOS;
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
            for (int i=0;i<brandWords.Length;i++)
            {
                result += brandWords[i][0];
                result += brandWords[i][brandWords[i].Length - 1];
            }
        }
        else
        {
            result=$"{brand[0]}";
        }
        return result;
    }
}