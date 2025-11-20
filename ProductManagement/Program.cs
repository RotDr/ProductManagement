using ProductManagement.Mappings;
using ProductManagement.Objects;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using ProductManagement.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ProductManagement.Features;
using ProductManagement.Middlewares;
using ProductManagement.Validators;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc
    (
        "v1",
        new OpenApiInfo
        {
            Title = "Product Management API",
            Version = "v1",
            Description = "API for managing products.",
            Contact = new OpenApiContact
            {
                Name = "API Support",
                Email = "support@example.com",


            }
        });
});
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddMemoryCache();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AdvancedProductMappingProfile>(), typeof(AdvancedProductMappingProfile));
builder.Services.AddScoped<CreateProductValidator>();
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
builder.Services.AddScoped<CreateProductHandler>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


var app = builder.Build();
app.UseMiddleware<CorrelationMiddleware>();
// Ensure the database is created at runtime
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ProductManagementContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI
        (
            c=>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API V1");
                c.RoutePrefix = string.Empty; // Set Swagger UI at app's root
                c.DisplayRequestDuration();
            }
        );
    
    app.MapOpenApi();
}


// Enable CORS early in the pipeline
app.UseCors("DevCors");

app.UseHttpsRedirection();

app.MapPost("/products", async (CreateProductProfileRequest req,HttpContext httpContext ,CreateProductHandler handler) =>
    await handler.Handle(httpContext,req))
    .WithName("CreateProducts")
    .WithTags("Products")
    .WithOpenApi(op =>
    {
        op.Summary = "Create a new product";
        op.Description = "Creates a new product using the supplied profile request.";
        return op;
    });;
app.Run();

public partial class Program { }