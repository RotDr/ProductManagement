namespace ProductManagement.Objects;

public class ProductCategoryToString
{
    public static string toString(ProductCategory cat)
    {
        String category;
        switch (cat)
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

        return category;
    }
}