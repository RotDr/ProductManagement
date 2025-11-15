using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using ProductManagement.DTOS;
using ProductManagement.Mappings;
using ProductManagement.Objects;

namespace ProductManagement.Features;
using FluentValidation;
using ProductManagement.Persistence;
public class CreateProductHandler(ProductManagementContext context, ILogger<CreateProductHandler> logger, IValidator<CreateProductProfileRequest> validator)
{
    private static IMapper CreateMapper()
    {
        var cfg = new MapperConfiguration(c => c.AddProfile(new AdvancedProductMappingProfile()),
            new NullLoggerFactory());
        return cfg.CreateMapper();
    }
    public async Task<IResult> Handle(CreateProductProfileRequest request)
    {
        logger.LogInformation("Putting in the db the product {Name} from {Brand}, category: {Category}, SKU: {SKU}", request.Name, request.Brand,request.Category,request.SKU);
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            // Let global middleware handle the validation exception and format the response
            throw new ValidationException(validationResult.Errors);
        }

        var mapper =CreateMapper();
        var product = mapper.Map<Product>(request);
        var result = mapper.Map<ProductProfileDTO>(product);
        return Results.Ok(result);
    }
}

/*
- [ ] Update method signature to accept CreateProductProfileRequest done
- [ ] Update logging to include Name, Brand, Category, SKU information done 
- [ ] Check SKU uniqueness instead of email uniqueness ummm
- [ ] Use advanced mapping for Product creation ok......
- [ ] Return ProductProfileDto instead of basic response ok....
- [ ] Update cache key to "all_products"
- [ ] Maintain existing functionality (validation, caching, exception handling)
*/