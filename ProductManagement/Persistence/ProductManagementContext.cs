using ProductManagement.Objects;

namespace ProductManagement.Persistence;
using Microsoft.EntityFrameworkCore;


public class ProductManagementContext(DbContextOptions<ProductManagementContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
}