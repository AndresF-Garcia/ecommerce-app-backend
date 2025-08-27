using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//AUTH added
//var jwtKey = builder.Configuration["Jwt:Key"] ?? "super_secret_key"; // debe estar en secrets o KeyVault
//var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "myapp";

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,
//            ValidIssuer = jwtIssuer,
//            ValidAudience = jwtIssuer,
//            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
//        };
//    });

//builder.Services.AddAuthorization();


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

//app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

//User Cors Policy
app.UseCors("AllowAngularFront");

app.Run();
