namespace ProductManagement.DTOS;

public class ProductProfileDTO
{
    /*○ [ ] Guid Id
       ○ [ ] string Name
       ○ [ ] string Brand
       ○ [ ] string SKU
       ○ [ ] string CategoryDisplayName
       ○ [ ] decimal Price
       ○ [ ] string FormattedPrice
       ○ [ ] DateTime ReleaseDate
       ○ [ ] DateTime CreatedAt
       ○ [ ] string? ImageUrl
       
       ○ [ ] bool IsAvailable
       ○ [ ] int StockQuantity
       ○ [ ] string ProductAge
       ○ [ ] string BrandInitials
       ○ [ ] string AvailabilityStatus
     */
    public Guid Id {get;set;}
    public string Name {get;set;}
    public string Brand {get;set;}
    public string CategoryDisplayName {get;set;}
    public decimal Price {get;set;}
    public string FormattedPrice {get;set;}
    public DateTime ReleaseDate {get;set;}
    public DateTime CreatedAt {get;set;}
    public string? ImageUrl {get;set;}
    public bool IsAvailable {get;set;}
    public int StockQuantity {get;set;}
    public string ProductAge { get;set;}
    public string BrandInitials {get;set;}
    public string AvailabilityStatus {get;set;}
}