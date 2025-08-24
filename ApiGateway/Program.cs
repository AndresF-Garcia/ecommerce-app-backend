using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Add Ocelot
builder.Configuration.AddJsonFile("ocelot.json", optional:false, reloadOnChange: true);
builder.Services.AddOcelot();

//Add logs
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

//Add CORS for FrontEnd
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularFront",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

await app.UseOcelot();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//User Cors Policy
app.UseCors("AllowAngularFront");

app.Run();
