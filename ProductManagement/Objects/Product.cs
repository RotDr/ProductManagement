using System.Net.Http.Headers;
using System.Runtime.InteropServices.JavaScript;

namespace ProductManagement.Objects;

public class Product
{

    public Product()
    {
    }

    public Guid Id
    {
        get; 
        set;
    }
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

    public string Brand
    {
        get;
        set;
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

    public DateTime CreatedAt // added as said mapping instruction :  Auto-generated CreatedAt (DateTime.UtcNow)
    {
        get;
        set;
    }

    public DateTime? UpdatedAt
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
    }

    public Product(Guid id,String name, String sku,ProductCategory category, String brand, DateTime releaseDate, DateTime createdAt,DateTime? updatedAt, string? imageUrl, int? stockQuantity, bool? isAvailable)
    {
        this.Name = name;
        this.Id = id;
        this.Category = category;
        this.SKU = sku;
        this.Brand= brand;
        this.ReleaseDate = releaseDate;
        this.CreatedAt = createdAt;
        this.ImageUrl = imageUrl;
        if (stockQuantity!=null)
        {
            this.StockQuantity = stockQuantity.Value;
        }

        if (isAvailable != null)
        {
            this.IsAvailable = isAvailable.Value;
        }
        else 
        {
            this.IsAvailable = this.StockQuantity > 0;  // this is the default based on StockQuantity
        }

        if (UpdatedAt != null)
        {
            this.UpdatedAt = updatedAt.Value;
        }
        else
        {
            this.UpdatedAt = this.CreatedAt;
        }
    }
    
}