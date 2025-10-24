using System.Net.Http.Headers;

namespace ProductManagement.Objects;

public class Product
{
    /*
     *
     * string Name property
       ○ [ ] string Brand property
       ○ [ ] string SKU property
       ○ [ ] ProductCategory Category property
       ○ [ ] decimal Price property
       ○ [ ] DateTime ReleaseDate property
       ○ [ ] string? ImageUrl property (optional)
       ○ [ ] bool IsAvailable property (default based on stock)
       ○ [ ] int StockQuantity
     */
    
    public string Name
    {
        get ;
        set ;
    }

    public string SKU
    {
        get;
        set ;
    }
    

    public ProductCategory Category
    {
        get;
        set ;
    }
    public decimal Price
    {
        get ;
        set ;
    }

    public DateTime ReleaseDate
    {
        get;
        set;
    }
    

    public string? ImageUrl
    {
        get ;
        set;
    }

    public int StockQuantity
    {
        get ;
        set ;
    } = 0;


    public bool IsAvailable
    {
        get;
        set;
    } // = StockQuantity > 0; //???
    
}