namespace ProductManagement.Helpers;

public enum LogEvents
{
    ProductCreationStarted = 2001,
    ProductValidationFailed = 2002,
    ProductCreationCompleted = 2003,
    DatabaseOperationStarted = 2004,
    DatabaseOperationCompleted = 2005,
    CacheOperationPerformed = 2006,
    SKUValidationPerformed = 2007,
    StockValidationPerformed = 2008,
    ProductValidationCompleted = 2009,
    DatabaseOperationFailed = 2010,
    ProductCreationFailed = 2011
}