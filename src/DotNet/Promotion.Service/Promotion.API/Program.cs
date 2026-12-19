using System.Security.Cryptography;
using System.Text;
using Npgsql;
using Promotion.Application;
using Promotion.Domain;
using Promotion.Infrastructure;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication("Bearer").AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["Authentication:Authority"] ?? "http://localhost:5063/";
    options.Audience = "commercehub-api";
    options.MapInboundClaims = false;
    options.TokenValidationParameters.RoleClaimType = "role";
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
});
builder.Services.AddAuthorization();
var connectionString = builder.Configuration.GetConnectionString("PromotionDb")
    ?? throw new InvalidOperationException("ConnectionStrings:PromotionDb is required.");
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
builder.Services.AddSingleton<PromotionStore>();
builder.Services.AddSingleton<PromotionWorkflow>();
builder.Services.AddHostedService<PromotionOutboxWorker>();
builder.Services.AddRabbitMqEventBus(builder.Configuration, "EventBus")
    .ConfigureJsonOptions(options =>
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.PropertyNameCaseInsensitive = true;
    })
    .AddSubscription<OrderStatusChangedToSubmittedIntegrationEvent, SubmittedOrderHandler>()
    .AddSubscription<OrderCancelledIntegrationEvent, CancelledOrderHandler>()
    .AddSubscription<PaymentCompletedIntegrationEvent, PaidOrderHandler>();
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
if (app.Configuration.GetValue<bool>("InitializeDatabase"))
    await app.Services.GetRequiredService<PromotionStore>().InitializeAsync(CancellationToken.None);

bool Authorized(HttpContext context, string setting)
{
    if (context.User.Identity?.IsAuthenticated == true &&
        new[] { "Admin", "SalesAdmin", "SystemAdmin" }.Any(context.User.IsInRole)) return true;
    var expected = app.Configuration[setting];
    var supplied = context.Request.Headers["X-Api-Key"].ToString();
    if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(supplied)) return false;
    return CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(expected)),
        SHA256.HashData(Encoding.UTF8.GetBytes(supplied)));
}

app.MapGet("/health", () => Results.Ok());
app.MapGet("/api/promotions/available", async (HttpContext ctx, PromotionStore store, CancellationToken token) =>
{
    if (ctx.User.Identity?.IsAuthenticated != true) return Results.Unauthorized();
    var now = DateTime.UtcNow;
    var offers = (await store.ListAsync(token))
        .Where(rule => rule.Active && rule.Type == "coupon" && rule.StartAt <= now && rule.EndAt > now)
        .Select(rule => new AvailablePromotion(rule.Id, rule.Name, rule.Code!, rule.DiscountType,
            rule.DiscountValue, rule.MinimumOrderAmount, rule.MaximumDiscountAmount,
            rule.StartAt, rule.EndAt, rule.CategoryIds, rule.ProductIds ?? []));
    return Results.Ok(offers);
});
app.MapGet("/api/promotions", async (HttpContext ctx, PromotionStore store, CancellationToken token) =>
    Authorized(ctx, "PromotionKeys:Admin") ? Results.Ok(await store.ListAsync(token)) : Results.Unauthorized());
app.MapPost("/api/promotions", async (PromotionRule body, HttpContext ctx, PromotionStore store, CancellationToken token) =>
{
    if (!Authorized(ctx, "PromotionKeys:Admin")) return Results.Unauthorized();
    var rule = body with { Id = Guid.NewGuid(), Code = body.Code?.Trim().ToUpperInvariant(),
        CategoryIds = (body.CategoryIds ?? []).Distinct().ToArray(),
        ProductIds = (body.ProductIds ?? []).Distinct().ToArray() };
    if (!PromotionRules.IsValid(rule)) return Results.BadRequest("Invalid promotion rules.");
    try { await store.CreateAsync(rule, token); }
    catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
    { return Results.Conflict("Coupon code already exists."); }
    return Results.Created($"/api/promotions/{rule.Id}", rule);
});
app.MapPut("/api/promotions/{id:guid}", async (Guid id, PromotionRule body, HttpContext ctx, PromotionStore store, CancellationToken token) =>
{
    if (!Authorized(ctx, "PromotionKeys:Admin")) return Results.Unauthorized();
    var rule = body with { Id = id, Code = body.Code?.Trim().ToUpperInvariant(),
        CategoryIds = (body.CategoryIds ?? []).Distinct().ToArray(),
        ProductIds = (body.ProductIds ?? []).Distinct().ToArray() };
    if (!PromotionRules.IsValid(rule)) return Results.BadRequest("Invalid promotion rules.");
    try { return await store.UpdateAsync(rule, token) ? Results.NoContent() : Results.NotFound(); }
    catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
    { return Results.Conflict("Coupon code already exists."); }
});
app.MapPut("/api/promotions/{id:guid}/active", async (Guid id, bool active, HttpContext ctx, PromotionStore store, CancellationToken token) =>
{
    if (!Authorized(ctx, "PromotionKeys:Admin")) return Results.Unauthorized();
    return await store.SetActiveAsync(id, active, token) ? Results.NoContent() : Results.NotFound();
});
app.Run();

record AvailablePromotion(Guid Id, string Name, string Code, string DiscountType,
    decimal DiscountValue, decimal? MinimumOrderAmount, decimal? MaximumDiscountAmount,
    DateTime StartAt, DateTime EndAt, Guid[] CategoryIds, Guid[] ProductIds);
