var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//add swagger
builder.Services.AddSwaggerGen();
//add controllers
builder.Services.AddControllers();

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

