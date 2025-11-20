using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.OpenApi.Validations;

namespace ProductManagement.Validators;

public class ValidSKUAttribute : ValidationAttribute,IClientModelValidator  // WE ALREADY USE FLUENT FOR VALIDATION!!!!!!
{
    public override bool IsValid(object value)
    {
        if (value == null) return false; 
        var sku = value.ToString().Replace(" ", ""); 
        var regex = new Regex(@"^[A-Za-z0-9-]{5,20}$");

        return regex.IsMatch(sku);
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes.Add("data-val", "true");
        context.Attributes.Add("data-val-sku", ErrorMessage ?? "Invalid SKU format");
        context.Attributes.Add("data-val-sku-pattern", @"^[A-Za-z0-9-]{5,20}$");

    }
}