using System.Diagnostics;
using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using ProductManagement.Helpers;
using ProductManagement.Mappings;
using ProductManagement.Objects;

namespace ProductManagement.Features;
using FluentValidation;
using ProductManagement.Persistence;
public class CreateProductHandler(ProductManagementContext context, ILogger<CreateProductHandler> logger, IValidator<CreateProductProfileRequest> validator,IMemoryCache cache)
{
    private static IMapper CreateMapper()
    {
        var cfg = new MapperConfiguration(c => c.AddProfile(new AdvancedProductMappingProfile()),
            new NullLoggerFactory());
        return cfg.CreateMapper();
    }

    public async Task<IResult> Handle(HttpContext httpContext,CreateProductProfileRequest request)
    {
        Stopwatch stopWatchValidation = new Stopwatch();
        Stopwatch stopWatchTotal = new Stopwatch();
        stopWatchTotal.Start();
        stopWatchValidation.Start();
        TimeSpan validationTime = TimeSpan.FromSeconds(2);
        TimeSpan totalTime;
        TimeSpan? dbTime = null;
        String? errorMessage = null;
        bool isValid = true;
        string operationId=httpContext.Request.Headers["CorrelationID"].FirstOrDefault() 
                                                    ?? Guid.NewGuid().ToString("N").Substring(0,8);
        using (logger.BeginScope("OperationId={OperationId}", operationId))
        {
            try
            {
                logger.LogInformation((int)LogEvents.ProductCreationStarted,
                    $"Creating new product {request.Name} with the sku {request.SKU}, brand {request.Brand} and category {ProductCategoryToString.toString(request.Category)}");
                var validationResult = await validator.ValidateAsync(request);
                logger.LogInformation((int)LogEvents.ProductValidationCompleted, "Validation has been performed");
                if (!validationResult.IsValid)
                {
                    isValid = false;
                    stopWatchValidation.Stop();
                    stopWatchTotal.Stop();
                    validationTime = stopWatchValidation.Elapsed;
                    totalTime = stopWatchTotal.Elapsed;
                    errorMessage = validationResult.Errors.Aggregate("",
                        (current, error) => current + (error.ErrorMessage + ",\n"));
                    String skuStatus = errorMessage.ToLower().Contains("sku") ? "failed" : "success";
                    String stockStatus = errorMessage.ToLower().Contains("stock") ? "failed" : "success";
                    logger.LogInformation((int)LogEvents.SKUValidationPerformed,
                        "Sku Validation has been perfomed, it was a {status} ", skuStatus);
                    logger.LogInformation((int)LogEvents.StockValidationPerformed,
                        " Stock Validation has been perfomed, it was a {status} ", stockStatus);
                    throw new ValidationException(validationResult.Errors);
                }

                logger.LogInformation((int)LogEvents.SKUValidationPerformed,
                    "Sku Validation has been perfomed, it was a success ");
                logger.LogInformation((int)LogEvents.StockValidationPerformed,
                    " Stock Validation has been perfomed, it was a success");
                stopWatchValidation.Stop();
                validationTime = stopWatchValidation.Elapsed;
                logger.LogInformation((int)LogEvents.DatabaseOperationStarted,
                    $"Adding product {request.Name} with the sku {request.SKU} to the database ");
                Stopwatch stopWatchDB = new Stopwatch();
                stopWatchDB.Start();
                var mapper = CreateMapper();
                var product = mapper.Map<Product>(request);
                Console.WriteLine("Product produced successfully");
                var result = mapper.Map<ProductProfileDTO>(product);
                context.Products.Add(product);
                context.SaveChanges();
                stopWatchDB.Stop();
                dbTime = stopWatchDB.Elapsed;
                logger.LogInformation((int)LogEvents.DatabaseOperationCompleted,
                    $"{{code}} Database operation (Adding product {request.Name} with the sku {request.SKU}) successful!");
                updateCache(result);
                return Results.Ok(result);
            }
            catch (Exception e)
            {
                logger.LogWarning((int)LogEvents.ProductValidationFailed,
                    "Product validation failed for {Name}, {SKU}, {Category}: {Errors}", 
                    request.Name, request.SKU, request.Category, errorMessage);
                if (isValid)
                {
                    logger.LogError((int)LogEvents.DatabaseOperationFailed, "Database operation failed: {Message} ", e);
                }

                errorMessage = e.Message;
                throw;
            }
            finally
            {
                stopWatchTotal.Stop();
                totalTime = stopWatchTotal.Elapsed;
                var metrics = new ProductCreationMetrics(operationId, request.Name, request.SKU, request.Category,
                    validationTime,
                    dbTime, totalTime, errorMessage == null, errorMessage);
                LoggingExtensions.LogProductCreationMetrics(logger, metrics);
            }
        }
    }

    private void updateCache(ProductProfileDTO result)
    {
        var cacheKey = "all_products";
        var cachedList = cache.GetOrCreate(cacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            return new List<ProductProfileDTO>();
        });
        cachedList.Add(result);
        cache.Set(cacheKey, cachedList, TimeSpan.FromMinutes(10));
        logger.LogInformation((int)LogEvents.CacheOperationPerformed,"Cache updated for key {cacheKey}", cacheKey);
    }
}
