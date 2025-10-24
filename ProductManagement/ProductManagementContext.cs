namespace ProductManagement;
using Microsoft.EntityFrameworkCore; //NU UITA SA ADAUGI DEPENDENTELE PENTRU TOATE

public class ProductManagementContext(DbContextOptions<ProductManagementContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
}