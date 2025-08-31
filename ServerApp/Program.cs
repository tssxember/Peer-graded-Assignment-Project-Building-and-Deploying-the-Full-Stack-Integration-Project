var builder = WebApplication.CreateBuilder(args);

// Copilot suggested adding a CORS policy to allow the front-end app to access the API during development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5260")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Copilot recommended enabling CORS middleware before mapping endpoints
app.UseCors();

// Copilot generated this endpoint for serving a static product list with nested Category objects
app.MapGet("/api/productlist", () =>
{
    return new[]
    {
        // Copilot structured the product data using anonymous types for quick prototyping
        new
        {
            Id = 1,
            Name = "Laptop",
            Price = 1200.50,
            Stock = 25,
            Category = new { Id = 101, Name = "Electronics" }
        },
        new
        {
            Id = 2,
            Name = "Headphones",
            Price = 50.00,
            Stock = 100,
            Category = new { Id = 102, Name = "Accessories" }
        }
    };
});

app.Run();