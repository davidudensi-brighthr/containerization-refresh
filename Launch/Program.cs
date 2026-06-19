using Scalar.AspNetCore;
using Store.Api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddApplicationPart(typeof(Store.Api.Controllers.WeatherForecastController).Assembly)
    .AddApplicationPart(typeof(Users.Api.Controllers.WeatherForecastController).Assembly);

// Add Store API services (DbContext, repositories, etc.)
builder.Services.AddStoreApiServices();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Initialize database with seed data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<Store.Api.Data.StoreDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Map all controllers from both APIs
app.MapControllers();

app.Run();
