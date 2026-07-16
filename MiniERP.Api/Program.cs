using MiniERP.Api.Repositories;
using MiniERP.Api.Services;
using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//add swagger
builder.Services.AddSwaggerGen();
//add controllers
builder.Services.AddControllers();
//add database
builder.Services.AddDbContext<MiniErpDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));
//add repo
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<SupplierRepository>();
//add service
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<SupplierService>();
var app = builder.Build();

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

