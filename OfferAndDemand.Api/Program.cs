using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OfferAndDemand.Application.Interfaces;
using OfferAndDemand.Application.Interfaces.Admin;
using OfferAndDemand.Application.Interfaces.Categories;
using OfferAndDemand.Application.Interfaces.Demand;
using OfferAndDemand.Application.Interfaces.Products;
using OfferAndDemand.Application.Interfaces.SupplierRequest;
using OfferAndDemand.Application.Interfaces.Warehouse;
using OfferAndDemand.Application.Services;
using OfferAndDemand.Application.Services.Admin;
using OfferAndDemand.Application.Services.Categories;
using OfferAndDemand.Application.Services.Demand;
using OfferAndDemand.Application.Services.Products;
using OfferAndDemand.Application.Services.Supplier;
using OfferAndDemand.Application.Services.Warehouse;
using OfferAndDemand.Infrastructure.Persistence;
using OfferAndDemand.Infrastructure.Repositories;
using OfferAndDemand.Infrastructure.Repositories.Admin;
using OfferAndDemand.Infrastructure.Repositories.Categories;
using OfferAndDemand.Infrastructure.Repositories.Demand;
using OfferAndDemand.Infrastructure.Repositories.Products;
using OfferAndDemand.Infrastructure.Repositories.SupplierRequest;
using OfferAndDemand.Infrastructure.Repositories.Warehouses;
using OfferAndDemand.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"] ?? throw new InvalidOperationException("JWT Key is missing in appsettings.json");
var jwtIssuer = jwtSection["Issuer"];
var jwtAudience = jwtSection["Audience"];

builder.Services.Configure<JwtSettings>(jwtSection);

builder.Services.AddHttpContextAccessor(); 


builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IDemandRequestRepository, DemandRequestRepository>();
builder.Services.AddScoped<ISupplierRequestRepository, SupplierRequestRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasherService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IDemandRequestService, DemandRequestService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISupplierRequestService, SupplierRequestService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();




builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "OfferAndDemand API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter JWT token like: Bearer {your token}"
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!)),

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "OfferAndDemand API V1");
    options.RoutePrefix = "swagger";
});

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
