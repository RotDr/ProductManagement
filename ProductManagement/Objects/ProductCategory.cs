using System.ComponentModel;

namespace ProductManagement.Objects;

public enum ProductCategory
{
    [Description("Electronics & Technology")]
    Electronics,
    [Description("Clothing & Fashion")]
    Clothing,
    [Description("Books & Media")]
    Books,
    [Description("Home & Garden")]
    Home
    
}