using Orders.API.Application.Abstractions;
using Orders.API.Application.Services;
using Orders.API.Domain.Repositories;
using Orders.API.Domain.Services;
using Orders.API.Infrastructure.Clients;
using Orders.API.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// "InMemory" Repository
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

//Services
builder.Services.AddScoped<IOrderService, OrderService>();

// Client to Products via ApiGateway
builder.Services.AddHttpClient<IProductCatalogClient, ProductCatalogClient>((sp, http) =>
{
    IConfiguration config = sp.GetRequiredService<IConfiguration>();
    string baseUrl = config["Services:CatalogBaseUrl"]!;
    http.BaseAddress = new Uri(baseUrl);
});

//Agregar servicios de Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
