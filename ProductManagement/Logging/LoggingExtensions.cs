using ProductManagement.Features;
using ProductManagement.Objects;

namespace ProductManagement.Helpers;

public class LoggingExtensions
{
    public static void LogProductCreationMetrics(ILogger<CreateProductHandler> logger,ProductCreationMetrics metrics)
    {
       logger.LogInformation(metrics.Success? (int)LogEvents.ProductCreationCompleted:(int)LogEvents.ProductCreationFailed,
           "ActionID: {id} - A product creation has been requested : \n" +
           "Product Information: {name}, {sku}, {category} \n"+
           "Validation time : {vtime}\n" +
           "Database operation time: {dbtime}\n" +
           "Total duration: {ttime} \n" +
           "Final Status: {succes} \n"+
           "Errors: {error}", 
           metrics.OperationId,
           metrics.ProductName,metrics.SKU,metrics.Category,metrics.ValidationDuration.TotalMilliseconds,
           metrics.DatabaseSaveDuration!=null ?  metrics.DatabaseSaveDuration.Value.TotalMilliseconds : "na",
           metrics.TotalDuration,
           metrics.Success,
           metrics.ErrorReason!=null ? metrics.ErrorReason.ToString() : "na");
    }
    
}