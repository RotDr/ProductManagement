using System.ComponentModel.DataAnnotations;
using ProductManagement.Objects;

namespace ProductManagement.Validators;

public class ProductCategoryAttribute : ValidationAttribute
{
    private readonly ProductCategory[] _allowedCategories;

    public ProductCategoryAttribute(params ProductCategory[] allowedCategories)
    {
        if (_allowedCategories == null || allowedCategories.Length == 0)
        {
            throw new ArgumentException("AllowedCategories must not be null or empty.");
        }
        _allowedCategories = allowedCategories;
    }

    protected override ValidationResult IsValid(object? value, ValidationContext? context)
    {
        if (value == null)
            return ValidationResult.Success;
        if (value is ProductCategory category)
        {
            if (_allowedCategories.Contains(category))
            {
                return ValidationResult.Success;
            }
            var allowedNames = string.Join(", ", _allowedCategories);
            return new ValidationResult($"Category must be one of: {allowedNames}.");
        }
        return new ValidationResult("Invalid category type.");
    }
}