using Microsoft.AspNetCore.Mvc;
using ProductManagement.DTOS;
using ProductManagement.Objects;

namespace ProductManagement.Resolvers;
using AutoMapper;

public class ProductAgeResolver:IValueResolver<Product, ProductProfileDTO, string>
{
    public string Resolve(Product source, ProductProfileDTO destination, string destMember, ResolutionContext context)
    {
        var age = (DateTime.UtcNow-source.CreatedAt);
        var result = "";
        var days= age.TotalDays;
        if (days < 30)
        {
            return "New Release";
        }

        if (days < 365)
        {
            return $"{days/30} months old"; 
        }

        if (days < 1825)
        {
            return $"{days/365} months old"; 
        }

        return "Classic";
    }
}