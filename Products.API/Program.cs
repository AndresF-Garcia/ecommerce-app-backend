using Products.API.Application.Services;
using Products.API.Domain.Services;
using Products.API.Domain.Repositories;
using Products.API.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Repository configuration with base ulr
builder.Services.AddHttpClient<IProductRepository, ProductRepository>((sp, client) =>
{
    IConfiguration config = sp.GetRequiredService<IConfiguration>();
    string baseUrl = config["ExternalApis:DummyProducts"]!;
    client.BaseAddress = new Uri(baseUrl);
});

// Services
builder.Services.AddScoped<IProductService, ProductService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
