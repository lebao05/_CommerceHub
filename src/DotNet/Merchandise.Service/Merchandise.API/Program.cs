using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Merchandise.Application;
using Merchandise.API.Controllers;
using Merchandise.API.Contracts;
using Merchandise.Infrastructure;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Merchandise.API.Grpc;
using Merchandise.Infrastructure.Eventing;
using Merchandise.Application.IntegrationEvents;

var builder = WebApplication.CreateBuilder(args);

var authority = builder.Configuration["Authentication:Authority"];
var audience = builder.Configuration["Authentication:Audience"];

if (!Uri.TryCreate(authority, UriKind.Absolute, out var authorityUri)
    || (authorityUri.Scheme != Uri.UriSchemeHttp && authorityUri.Scheme != Uri.UriSchemeHttps))
{
    throw new InvalidOperationException("Authentication:Authority must be an absolute HTTP or HTTPS URL.");
}

if (!builder.Environment.IsDevelopment() && authorityUri.Scheme != Uri.UriSchemeHttps)
{
    throw new InvalidOperationException("Authentication:Authority must use HTTPS outside Development.");
}

if (string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException("Authentication:Audience must be configured.");
}

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("ProductCatalogDb")
    ?? throw new InvalidOperationException("Connection string 'MerchandiseDb' not found.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authorityUri.ToString();
        options.Audience = audience;
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("catalog-read", policy =>
        policy.RequireAuthenticatedUser()
            .RequireAssertion(context => HasScope(context.User, "product.read"))
            .RequireRole("Admin", "SalesAdmin", "SystemAdmin"));

    options.AddPolicy("catalog-write", policy =>
        policy.RequireAuthenticatedUser()
            .RequireAssertion(context => HasScope(context.User, "product.write"))
            .RequireRole("Admin", "SalesAdmin", "SystemAdmin"));
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString, builder.Configuration);
builder.Services
    .AddRabbitMqEventBus(builder.Configuration, "EventBus")
    .ConfigureJsonOptions(options =>
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.PropertyNameCaseInsensitive = true;
    })
    .AddSubscription<OrderStatusChangedToAwaitingValidationIntegrationEvent, CheckOrderStockHandler>()
    .AddSubscription<OrderStatusChangedIntegrationEvent, SettleOrderStockHandler>();
builder.Services.Configure<ProductMediaUploadOptions>(
    builder.Configuration.GetSection(ProductMediaUploadOptions.SectionName));
builder.Services.AddControllers()
    .ConfigureApplicationPartManager(manager =>
    {
        manager.ApplicationParts.Clear();
        manager.ApplicationParts.Add(new AssemblyPart(typeof(CategoryController).Assembly));
    });
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
builder.Services.AddGrpc();

builder.Services
    .AddEndpointsApiExplorer()
    .AddHttpContextAccessor()
    .AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGrpcService<VariantLookupGrpcService>();

app.Run();

static bool HasScope(ClaimsPrincipal user, string requiredScope) =>
    user.FindAll("scope")
        .SelectMany(claim => claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        .Contains(requiredScope, StringComparer.Ordinal);
