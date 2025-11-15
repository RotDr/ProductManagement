using ProductManagement.DTOS;
using ProductManagement.Mappings;
using ProductManagement.Objects;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using ProductManagement.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc
    (
        "v1",
        new OpenApiInfo
        {
            Title = "User Management API",
            Version = "v1",
            Description = "API for managing users.",
            Contact = new OpenApiContact
            {
                Name = "API Support",
                Email = "support@example.com",


            }
        });
});
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AdvancedProductMappingProfile>(), typeof(AdvancedProductMappingProfile));
var app = builder.Build();
if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<ProductManagementContext>(options =>
        options.UseInMemoryDatabase("usermanagement.TestDb"));
}
else
{
    builder.Services.AddDbContext<ProductManagementContext>(options =>
        options.UseSqlite("Data Source=usermanagement.db"));
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
