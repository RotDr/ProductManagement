using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.OpenApi.Validations;

namespace ProductManagement.Validators;

public class ValidSKUAttribute : ValidationAttribute,IClientModelValidator 
{
    private static readonly Regex SkuRegex = new(@"^[A-Za-z0-9-]{5,20}$", RegexOptions.Compiled);
    public override bool IsValid(object value)
    {
        if (value == null) return false; 
        var sku = value.ToString().Replace(" ", ""); 
        return SkuRegex.IsMatch(sku);
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes.Add("data-val", "true");
        context.Attributes.Add("data-val-regex", ErrorMessage ?? "Invalid SKU format");
        context.Attributes.Add("data-val-regex-pattern", @"^[A-Za-z0-9-]{5,20}$");

    }
}