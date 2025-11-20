using ProductManagement.Persistence;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using ProductManagement.Persistence;
using Microsoft.Extensions.Hosting;
namespace ProductManagement.Test.APITests;
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public CustomWebApplicationFactory()
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Testing");
    }
    
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Set the environment to Testing
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove existing ProductManagementContext registrations
            var descriptors = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<ProductManagementContext>) ||
                    d.ImplementationType == typeof(ProductManagementContext))
                .ToList();

            foreach (var descriptor in descriptors)
                services.Remove(descriptor);
            
            var dbName = Guid.NewGuid().ToString();
            services.AddDbContext<ProductManagementContext>(options =>
            {
                options.UseInMemoryDatabase(dbName);
            });
            
        });
    }
}