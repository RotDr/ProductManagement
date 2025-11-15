using ProductManagement.DTOS;
using ProductManagement.Objects;


namespace ProductManagement.Resolvers;
using AutoMapper;
public class CategoryDisplayResolver :IValueResolver<Product, ProductProfileDTO, string>
{
    public string Resolve(Product source, ProductProfileDTO destination, string destMember, ResolutionContext context)
    {
        switch (source.Category)
        {
            case ProductCategory.Electronics:
                return "Electronics & Technology";
            case ProductCategory.Clothing:
                return "Clothing & Fashion";
            case ProductCategory.Books:
                return "Books & Media";
            case ProductCategory.Home:
                return "Home & Garden";
        }
        return "Uncategorized";
    }
}