using ProductManagement.Objects;

namespace ProductManagement.Requests;
public class CreateProductProfileRequest
{
    /*
     * ○ [ ] string Name
       ○ [ ] string Brand
       ○ [ ] string SKU
       ○ [ ] ProductCategory Category
       ○ [ ] decimal Price
       ○ [ ] DateTime ReleaseDate
       ○ [ ] string? ImageUrl (optional)
       ○ [ ] int StockQuantity (default 1)
     */
    
    public string Name { get; set; }
    public string Brand {get; set;}
    public string SKU {get; set;}
    public ProductCategory Category {get; set;}
    public decimal Price {get; set;}
    public DateTime ReleaseDate {get; set;}
    public string? ImageUrl  {get; set;}
    public int StockQuantity { get; set; } = 1;

}