using BangashRentACar.Backend;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Stripe;
using System.Text;
using BangashRentACar.Backend.Data;
using BangashRentACar.Backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "TourismApi",
            ValidAudience = "TourismClient",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("THIS_IS_A_SUPER_SECRET_KEY_MINIMUM_32_CHARS!"))
        };
    });

builder.Services.AddAuthorization();

// CORS
builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowAngular",
        p => p.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Services
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<StripeService>();

StripeConfiguration.ApiKey = "sk_test_CHANGE_ME";

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();