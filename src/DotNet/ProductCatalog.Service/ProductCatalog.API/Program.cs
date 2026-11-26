using ProductCatalog.Application;
using ProductCatalog.API.Controllers;
using ProductCatalog.Infrastructure;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("ProductCatalogDb")
    ?? throw new InvalidOperationException("Connection string 'ProductCatalogDb' not found.");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddControllers()
    .ConfigureApplicationPartManager(manager =>
    {
        manager.ApplicationParts.Clear();
        manager.ApplicationParts.Add(new AssemblyPart(typeof(CategoryController).Assembly));
    });
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();

builder.Services
    .AddEndpointsApiExplorer()
    .AddHttpContextAccessor()
    .AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
