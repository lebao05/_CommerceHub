using System.Text.Json;
using BuildingBlocks.Infrastructure.EventBusRabbitmq;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Order.Application.IntegrationEvents;
using Order.Application.Orders.CommandHandlers;
using Order.Infrastructure;
using Order.Infrastructure.Eventing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// JWT validation against the identity server. Same settings as the other services: the issuer
// publishes its metadata over HTTP, and role/scope claims keep their token names.
var authority = builder.Configuration["Authentication:Authority"];
var audience = builder.Configuration["Authentication:Audience"];

if (!Uri.TryCreate(authority, UriKind.Absolute, out var authorityUri)
    || (authorityUri.Scheme != Uri.UriSchemeHttp && authorityUri.Scheme != Uri.UriSchemeHttps))
{
    throw new InvalidOperationException("Authentication:Authority must be an absolute HTTP or HTTPS URL.");
}

if (string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException("Authentication:Audience must be configured.");
}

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

builder.Services.AddAuthorization();
builder.Services.AddScoped<Order.API.Payments.VnpayGateway>();
builder.Services.AddScoped<Order.API.Payments.VnpayPaymentProcessor>();
builder.Services.AddHttpClient("VnpayQuery", client => client.Timeout = TimeSpan.FromSeconds(15));
builder.Services.AddHostedService<Order.API.Payments.VnpayReconciliationWorker>();

// Application handlers live in Order.Application; this is the assembly MediatR has to scan.
builder.Services.AddMediatR(typeof(CreateOrderCommandHandler).Assembly);

builder.Services
    .AddRabbitMqEventBus(builder.Configuration, "EventBus")
    .ConfigureJsonOptions(options =>
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.PropertyNameCaseInsensitive = true;
    })
    .AddSubscription<OrderPromotionValidatedIntegrationEvent, OrderPromotionValidatedHandler>()
    .AddSubscription<OrderPromotionRejectedIntegrationEvent, OrderPromotionRejectedHandler>()
    .AddSubscription<OrderStockConfirmedIntegrationEvent, OrderStockConfirmedIntegrationEventHandler>()
    .AddSubscription<OrderStockRejectedIntegrationEvent, OrderStockRejectedIntegrationEventHandler>();
builder.Services.AddOrderInfrastructure(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
