using MiniERP.Api.Repositories;
using MiniERP.Api.Services;
using MiniERP.Api.Middleware;
using Microsoft.EntityFrameworkCore;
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
builder.Services.AddSwaggerGen();
//add controllers
builder.Services
    .AddControllers()
    .AddFluentValidation();
//add database
builder.Services.AddDbContext<MiniErpDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));
//add repo
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<SupplierRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<UnitRepository>();
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<InventoryRepository>();
//add service
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<SupplierService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<UnitService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<InventoryService>();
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
app.MapControllers();
app.UseHttpsRedirection();

app.Run();

