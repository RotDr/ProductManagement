using System.Runtime.InteropServices.JavaScript;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Features;
using ProductManagement.Helpers;
using ProductManagement.Persistence;

namespace ProductManagement.Validators;
using FluentValidation;

public class CreateProductValidator :AbstractValidator<CreateProductProfileRequest>
{
    public CreateProductValidator(ProductManagementContext context, ILogger<CreateProductValidator> logger)
    {
        RuleFor(x => x.StockQuantity).NotNull().Must(x => x >= 0).WithMessage("StockQuantity must non negative.");
        RuleFor(x => x.SKU).NotNull().MinimumLength(3).WithMessage("SKU must be at least 3 characters long.");
        RuleFor(x => x.SKU).MustAsync(async (sku, ct) => !await context.Products.AnyAsync(x => x.SKU == sku, ct));
        RuleFor(x => x.Name).NotNull().MinimumLength(2).WithMessage("Product Name must be at least 2 characters long.");
        RuleFor(x => x.Price).NotNull().Must(x => x > 0).WithMessage("Price must be positive.");
        RuleFor(x => x.Brand).NotNull().NotEmpty().WithMessage("Brand must not be empty.");
        RuleFor(x => x.ReleaseDate).NotNull().Must(x => x.Year >=1900).Must(x => x <= DateTime.UtcNow)
            .WithMessage("Release Date must not be empty,from this or last century and released in the past.");
    }
}