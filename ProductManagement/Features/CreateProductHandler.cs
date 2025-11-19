using System.Diagnostics;
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using ProductManagement.Helpers;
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
        Stopwatch stopWatchValidation = new Stopwatch();
        Stopwatch stopWatchTotal = new Stopwatch();
        stopWatchTotal.Start();
        stopWatchValidation.Start();
        var validationResult = await validator.ValidateAsync(request);
        TimeSpan validationTime;
        TimeSpan? totalTime=null,dbTime=null;
        if (!validationResult.IsValid)
        {
            stopWatchValidation.Stop();
            stopWatchTotal.Stop();
            validationTime= stopWatchValidation.Elapsed;
            totalTime= stopWatchTotal.Elapsed;
            var metrics = new ProductCreationMetrics(request.Name,request.SKU,request.Category,validationTime,null,totalTime,false,validationResult.ToString());
            throw new ValidationException(validationResult.Errors);
        }
        stopWatchValidation.Stop();
        validationTime= stopWatchValidation.Elapsed;
        var mapper =CreateMapper();
        var product = mapper.Map<Product>(request);
        try
        {
            Stopwatch stopWatchDB = new Stopwatch();
            stopWatchDB.Start();
            var result = mapper.Map<ProductProfileDTO>(product);
            stopWatchDB.Stop();
            stopWatchTotal.Stop();
            totalTime= stopWatchTotal.Elapsed;
            dbTime = stopWatchDB.Elapsed;
            return Results.Ok(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            stopWatchTotal.Stop();
            totalTime= stopWatchTotal.Elapsed;
            throw;
        }
        finally
        {
            var metrics = new ProductCreationMetrics(request.Name,request.SKU,request.Category,validationTime,dbTime,totalTime,false,validationResult.ToString());
        }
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