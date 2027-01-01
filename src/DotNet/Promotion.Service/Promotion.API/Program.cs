using System.Security.Cryptography;
using System.Text;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Promotion.Application;
using Promotion.Application.Commands;
using Promotion.Application.Queries;
using Promotion.Domain;
using Promotion.Domain.Entities;
using Promotion.Infrastructure;
using PromotionEntity = global::Promotion.Domain.Entities.Promotion;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddPromotionApplication();
builder.Services.AddPromotionInfrastructure(builder.Configuration);
builder.Services.AddPromotionEventBus(builder.Configuration);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["Authentication:Authority"] ?? "http://localhost:5063/";
    options.Audience = "commercehub-api";
    options.MapInboundClaims = false;
    options.TokenValidationParameters.RoleClaimType = "role";
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
});
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok());

app.MapGet("/api/promotions/available", async (HttpContext context, ISender sender, CancellationToken token) =>
    context.User.Identity?.IsAuthenticated == true
        ? Results.Ok(await sender.Send(new ListAvailablePromotionsQuery(), token))
        : Results.Unauthorized());

app.MapGet("/api/promotions", async (HttpContext context, ISender sender, IConfiguration configuration, CancellationToken token) =>
    Authorized(context, configuration, "PromotionKeys:Admin")
        ? Results.Ok(await sender.Send(new ListPromotionsQuery(), token))
        : Results.Unauthorized());

app.MapPost("/api/promotions", async (PromotionEntity body, HttpContext context, ISender sender,
    IConfiguration configuration, CancellationToken token) =>
{
    if (!Authorized(context, configuration, "PromotionKeys:Admin")) return Results.Unauthorized();
    var rule = Normalize(Clone(body, Guid.NewGuid()));
    if (!PromotionRules.IsValid(rule)) return Results.BadRequest("Invalid promotion rules.");
    try
    {
        if (!await sender.Send(new CreatePromotionCommand(rule), token)) return Results.BadRequest("Invalid promotion rules.");
        return Results.Created($"/api/promotions/{rule.Id}", rule);
    }
    catch (PromotionCodeConflictException) { return Results.Conflict("Coupon code already exists."); }
});

app.MapPut("/api/promotions/{id:guid}", async (Guid id, PromotionEntity body, HttpContext context, ISender sender,
    IConfiguration configuration, CancellationToken token) =>
{
    if (!Authorized(context, configuration, "PromotionKeys:Admin")) return Results.Unauthorized();
    var rule = Normalize(Clone(body, id));
    if (!PromotionRules.IsValid(rule)) return Results.BadRequest("Invalid promotion rules.");
    try
    {
        return await sender.Send(new UpdatePromotionCommand(rule), token)
            ? Results.NoContent() : Results.NotFound();
    }
    catch (PromotionCodeConflictException) { return Results.Conflict("Coupon code already exists."); }
});

app.MapPut("/api/promotions/{id:guid}/active", async (Guid id, bool active, HttpContext context,
    ISender sender, IConfiguration configuration, CancellationToken token) =>
    !Authorized(context, configuration, "PromotionKeys:Admin")
        ? Results.Unauthorized()
        : await sender.Send(new SetPromotionActiveCommand(id, active), token)
            ? Results.NoContent() : Results.NotFound());

app.Run();

static PromotionEntity Clone(PromotionEntity rule, Guid id) => new(id, rule.Name, rule.Type, rule.DiscountType,
    rule.DiscountValue, rule.MinimumOrderAmount, rule.MaximumDiscountAmount, rule.TotalUsageLimit,
    rule.CategoryIds, rule.Code, rule.StartAt, rule.EndAt, rule.Active, rule.ProductIds);

static PromotionEntity Normalize(PromotionEntity rule) => new(rule.Id, rule.Name, rule.Type, rule.DiscountType,
    rule.DiscountValue, rule.MinimumOrderAmount, rule.MaximumDiscountAmount, rule.TotalUsageLimit,
    (rule.CategoryIds ?? []).Distinct().ToArray(),
    string.IsNullOrWhiteSpace(rule.Code) ? string.Empty : rule.Code.Trim().ToUpperInvariant(),
    rule.StartAt, rule.EndAt, rule.Active, (rule.ProductIds ?? []).Distinct().ToArray());

static bool Authorized(HttpContext context, IConfiguration configuration, string setting)
{
    if (context.User.Identity?.IsAuthenticated == true &&
        new[] { "Admin", "SalesAdmin", "SystemAdmin" }.Any(context.User.IsInRole)) return true;
    var expected = configuration[setting];
    var supplied = context.Request.Headers["X-Api-Key"].ToString();
    if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(supplied)) return false;
    return CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(expected)),
        SHA256.HashData(Encoding.UTF8.GetBytes(supplied)));
}
