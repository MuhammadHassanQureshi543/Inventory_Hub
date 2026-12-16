using Microsoft.Extensions.Caching.Memory;
using Shared;

var builder = WebApplication.CreateBuilder(args);

var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().WithMethods("GET")));
builder.Services.AddMemoryCache();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();

app.MapGet("/api/productlist", (IMemoryCache cache) =>
    cache.GetOrCreate("productlist", entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        return LoadProducts();
    }));

app.Run();

// Stands in for a database query.
static Product[] LoadProducts()
{
    var electronics = new Category(101, "Electronics");
    var accessories = new Category(102, "Accessories");

    return
    [
        new Product(1, "Laptop", 1200.50m, 25, electronics),
        new Product(2, "Headphones", 50.00m, 100, accessories),
        new Product(3, "Monitor", 219.99m, 40, electronics),
        new Product(4, "Keyboard", 35.75m, 0, accessories)
    ];
}
