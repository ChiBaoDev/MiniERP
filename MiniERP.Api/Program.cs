using System.Security.Claims;
using System.Text;
using MiniERP.Api.Repositories;
using MiniERP.Api.Services;
using MiniERP.Api.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniERP.Api.Data;
using FluentValidation;
using FluentValidation.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//add validator
builder.Services
    .AddValidatorsFromAssemblyContaining<Program>();
//add swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Bearer token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
//add controllers
builder.Services
    .AddControllers()
    .AddFluentValidation();

//add jwt authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"]
    ?? throw new InvalidOperationException("JWT key is not configured. Set Jwt__Key environment variable.");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("ADMIN"));

    options.AddPolicy("StaffAccess", policy =>
        policy.RequireRole("ADMIN", "STAFF"));

    options.AddPolicy("ManagerAccess", policy =>
        policy.RequireRole("ADMIN", "MANAGER"));

    options.AddPolicy("AccountantAccess", policy =>
        policy.RequireRole("ADMIN", "ACCOUNTANT"));

    options.AddPolicy("AuthenticatedRoles", policy =>
        policy.RequireRole(
            "ADMIN",
            "STAFF",
            "MANAGER",
            "ACCOUNTANT"));
});
//add database
var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(defaultConnection))
{
    throw new InvalidOperationException(
        "Database connection string is not configured. Set ConnectionStrings__DefaultConnection environment variable or user secret.");
}

builder.Services.AddDbContext<MiniErpDbContext>(options =>
    options.UseNpgsql(defaultConnection));
//add repo
builder.Services.AddScoped<AuthRepository>();
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<SupplierRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<UnitRepository>();
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<InventoryRepository>();
builder.Services.AddScoped<PurchaseOrderRepository>();
builder.Services.AddScoped<SalesOrderRepository>();
builder.Services.AddScoped<PaymentRepository>();
builder.Services.AddScoped<RoleRepository>();
builder.Services.AddScoped<ReportRepository>();
//add service
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<SupplierService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<UnitService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<PurchaseOrderService>();
builder.Services.AddScoped<SalesOrderService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<DailySummaryJob>();
var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

//buildswagger
app.UseSwagger();
//buildswaggerui
app.UseSwaggerUI();
// buildopenapi
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

