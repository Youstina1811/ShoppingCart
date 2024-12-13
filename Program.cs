using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ShoppingCartAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ShoppingCartContext>(options =>
    options.UseInMemoryDatabase("ShoppingCartDB"));
builder.Services.AddControllers();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Shopping Cart API",
        Version = "v1",
        Description = "A simple API for managing products and shopping cart items."
    });

    // Ensure parameters are displayed correctly
    options.DescribeAllParametersInCamelCase();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Enable Swagger and Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "ShoppingCartAPI v1"));

app.UseRouting();

app.MapControllers();

app.Run();
