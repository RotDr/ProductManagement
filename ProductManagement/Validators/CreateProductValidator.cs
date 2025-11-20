using System.Globalization;
using System.Net;

using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Features;
using ProductManagement.Helpers;
using ProductManagement.Objects;
using ProductManagement.Persistence;

namespace ProductManagement.Validators;
using FluentValidation;

public class CreateProductValidator :AbstractValidator<CreateProductProfileRequest>
{
  private readonly ProductManagementContext _context;
  private readonly ILogger<CreateProductValidator> _logger;
    public CreateProductValidator(ProductManagementContext context, ILogger<CreateProductValidator> logger)
    {
        _context = context;
        _logger = logger;
        RuleFor(x => x.StockQuantity).NotNull().Must(x => x >= 0 && x<100000).WithMessage("StockQuantity must non negative and less than 100000.");
      //  RuleFor(x => x.SKU).NotNull().NotEmpty().WithMessage("SKU must not be empty") useless with Attribute
      //    .MinimumLength(5).MaximumLength(20).Matches(@"^[A-Za-z0-9-]+$")
      //    .WithMessage("SKU must be at least 5 characters long, at most 20  characters long and only have alphanumeric characters with hyphens,.");
        RuleFor(x => x.SKU).MustAsync(async (sku, ct) => !await context.Products.AnyAsync(x => x.SKU == sku, ct));
        RuleFor(x => x.Name).NotNull().NotEmpty().WithMessage("Product Name must not be empty.")
          .MinimumLength(1).MaximumLength(200).WithMessage("Product Name must have between 1 and 200 characters.")
          .Must(x => TokenChecker.BeAppropriateForHome(x)).WithMessage("Product Name must be SFW.");
        RuleFor(x=>x).MustAsync(async (x, ct) => !await context.Products.AnyAsync(y => y.Name == x.Name && x.Brand==y.Brand, ct))
          .WithMessage("Product Name must be unique within a brand.");
        RuleFor(x => x.Category).NotNull()
          .WithMessage("Category must not be null.");
        //RuleFor(x => x.Price).NotNull().Must(x => (x > 0 && x<10000) ).WithMessage("Price must be positive.");
        RuleFor(x => x.Brand).NotNull().NotEmpty().WithMessage("Product Brand must not be empty.")
          .MinimumLength(2).MaximumLength(100).WithMessage("Product Brand must have between 2 and 100 characters.")
          .Matches(@"^[A-Za-z0-9 .'-]+$")
          .WithMessage("Product brand must only contain letters, numbers, spaces, hyphens, apostrophes, and dots.");
        RuleFor(x=>x).Must(x=>x.Brand.Length>=3).When(x=>x.Category==ProductCategory.Clothing)
          .WithMessage("Clothing brand must contain 3 or more characters.");
        RuleFor(x => x.ReleaseDate).NotNull().Must(x => x.Year >=1900).Must(x => x <= DateTime.UtcNow)
            .WithMessage("Release Date must not be empty,from this or last century and released in the past.");
        RuleFor(x => x).Must(x=>PassBusinessRules(x));
        RuleFor(x=>x).Must(x=>TokenChecker.HasTechnologywords(x.Name)).When(x=> x.Category == ProductCategory.Electronics)
          .WithMessage("Electronics must have a technology word contained in their name.");
        RuleFor(x => x).Must(x=>x.StockQuantity<=20).When(x=>(x.Price>=100))
          .WithMessage("Stock quantity must be less than or equal to 20 for premium items(>=100)");
        RuleFor(x => x).Must(x => x.ReleaseDate>=(DateTime.UtcNow.AddYears(-5))).When(x => x.Category == ProductCategory.Electronics).WithMessage("Electronics must be at most 5 years old since release.");
          ;
        RuleFor(x=>x).Must(x=>x.Price<=200).When(x=>x.Category == ProductCategory.Home)
          .WithMessage("Home and Garden items prices must be less than or equal to 200");
    }

    protected internal bool BeValidImageUrl(string? image)
    {
      if (image==null || image.Length==0)
      {
        return true;
      }
      if (!image.ToLowerInvariant().StartsWith("http://") &&
          !image.ToLowerInvariant().StartsWith("https://"))
        return false;
      if (!(image.ToLowerInvariant().EndsWith(".jpg") || image.EndsWith(".jpeg") || image.ToLowerInvariant().EndsWith(".gif") || image.ToLowerInvariant().EndsWith(".png") || image.ToLowerInvariant().EndsWith(".webp")))
        return false;
      
      try
      {
        var req = (HttpWebRequest)HttpWebRequest.Create(image);
        req.Method = "HEAD";
        using (var resp = req.GetResponse())
        {
          return resp.ContentType.ToLower(CultureInfo.InvariantCulture)
            .StartsWith("image/");
        }
      }
      catch
      {
        return false;
      }
    }
    private async Task<bool> HaveNotExceededDailyLimit(CreateProductProfileRequest request, CancellationToken cancellationToken)
    {
      var today = DateTime.UtcNow.Date;
      var productsToday = await _context.Products
        .CountAsync(p => p.CreatedAt.Date == today, cancellationToken);

      return productsToday < 500;
    }

    private bool PassBusinessRules(CreateProductProfileRequest x)
    {
      if (x.Category == ProductCategory.Electronics && x.Price < 50)
      {
        _logger.LogError("Product Category Electronics must be at least 50");
        return false;
      }
      if (x.Price > 500 && x.StockQuantity > 10)
      {
        _logger.LogError("Expensive products must have limited quantities");
        return false;
      }
      return true;
    }

    private bool IsSKUValid(string sku)
    {
      if (!(sku.Length>=5 && sku.Length<=20))
        return false;
      return Regex.IsMatch(@"^[A-Za-z0-9-]+$",sku);
    }
}