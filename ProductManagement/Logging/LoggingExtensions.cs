using ProductManagement.Features;
using ProductManagement.Objects;

namespace ProductManagement.Helpers;

public class LoggingExtensions
{
    public static void LogProductCreationMetrics(ILogger<CreateProductHandler> logger,ProductCreationMetrics metrics)
    {
        string category;
        switch (metrics.Category)
        {
            case ProductCategory.Home:
                category = "Home & Garden";
                break;
            case ProductCategory.Books:
                category = "Books & Media";
                break;
            case ProductCategory.Clothing:
                category = "Clothing & Fashion";
                break;
            case ProductCategory.Electronics:
                category = "Electronics & Technology";
                break;
            default:
                category = "Uncategorized";
                break;
        } 
        logger.LogInformation("{code}. Creating new product {ProductName} with the sku {sku} and category {cat}", LogEvents.ProductCreationStarted,metrics.ProductName,metrics.SKU,category);
        logger.LogInformation("{code}. Sku Validation has been done ", LogEvents.SKUValidationPerformed);
        if (!metrics.DatabaseSaveDuration.HasValue)
        {
            if (metrics.ErrorReason.Contains("Duplicate SKU"))
            {
                LogProductCreateProductValidationFailed(logger, metrics.ErrorReason, metrics.ValidationDuration);
                logger.LogInformation(" Product Creation status : {stat}", metrics.Success? "Success" : "Failure");
                return;
            }

            logger.LogInformation("{code} Stock Validation has been done ", LogEvents.StockValidationPerformed);
            if (metrics.ErrorReason.Contains("Non positive stock"))
            {
                LogProductCreateProductValidationFailed(logger, metrics.ErrorReason, metrics.ValidationDuration);
                logger.LogInformation(" Product Creation status : {stat}", metrics.Success? "Success" : "Failure");
                return;
            }
            logger.LogInformation("{code} Stock Validation has been done ", LogEvents.StockValidationPerformed);
            LogProductCreateProductValidationFailed(logger, metrics.ErrorReason, metrics.ValidationDuration);
            logger.LogInformation(" Product Creation status : {stat}", metrics.Success? "Success" : "Failure");
            return;
        }
        logger.LogInformation("{code} Validation successful! ", LogEvents.ProductValidationCompleted);
        logger.LogInformation("{code} Adding product to the database ", LogEvents.DatabaseOperationStarted);
        if (metrics.ErrorReason!=null)
        {
            logger.LogError("{code} Database operation failed: {Message} ", LogEvents.DatabaseOperationFailed, metrics.ErrorReason);
            logger.LogInformation(" Product Creation status : {stat}", metrics.Success? "Success" : "Failure");
            return;
        }
        logger.LogInformation("{code} Database operation succesful!", LogEvents.DatabaseOperationCompleted);
        // TODO : Caching 
        logger.LogInformation("{code} Product cration completed! Total duration: {duration}", LogEvents.ProductCreationCompleted, metrics.TotalDuration.Value.TotalMilliseconds);
        logger.LogInformation(" Product Creation status : {stat}", metrics.Success? "Success" : "Failure");
    }

    protected internal static void LogProductCreateProductValidationFailed(ILogger<CreateProductHandler> logger,string errorMessage, TimeSpan duration)
    {
        logger.LogError("{code} Validation failed: {Message} ", LogEvents.ProductValidationFailed, errorMessage);
        logger.LogInformation("Validation took {time} milliseconds,", duration.TotalMilliseconds);
    }
}