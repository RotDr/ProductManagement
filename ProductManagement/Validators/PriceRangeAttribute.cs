using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Validators;

public class PriceRangeAttribute : ValidationAttribute
{
    private readonly decimal minPrice;
    private readonly decimal maxPrice;

    public PriceRangeAttribute(double minPrice, double maxPrice)
    {
        this.maxPrice=(decimal)maxPrice;
        this.minPrice=(decimal)minPrice;
    }

    protected override ValidationResult IsValid(object? value, ValidationContext? context)
    {
        if (value == null)
            return ValidationResult.Success;
        if (value is decimal dec)
        {
            if (dec < minPrice || dec > maxPrice)
            {
                return new ValidationResult("Product price must be between " + minPrice.ToString("C") + " and " + maxPrice.ToString("C"));
            }
            return ValidationResult.Success;
        }
        else
        {
            return new ValidationResult("Product price must be a decimal value.");
        }
    }
}