using System.Security.Cryptography;
using System.Text;
using Npgsql;
using Promotion.Application;
using Promotion.Domain;
using Promotion.Infrastructure;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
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
if (app.Configuration.GetValue<bool>("InitializeDatabase"))
    await app.Services.GetRequiredService<PromotionStore>().InitializeAsync(CancellationToken.None);

bool Authorized(HttpContext context, string setting)
{
    var expected = app.Configuration[setting];
    var supplied = context.Request.Headers["X-Api-Key"].ToString();
    if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(supplied)) return false;
    return CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(expected)),
        SHA256.HashData(Encoding.UTF8.GetBytes(supplied)));
}

app.MapGet("/health", () => Results.Ok());
app.MapGet("/api/promotions", async (HttpContext ctx, PromotionStore store, CancellationToken token) =>
    Authorized(ctx, "PromotionKeys:Admin") ? Results.Ok(await store.ListAsync(token)) : Results.Unauthorized());
app.MapPost("/api/promotions", async (PromotionRule body, HttpContext ctx, PromotionStore store, CancellationToken token) =>
{
    if (!Authorized(ctx, "PromotionKeys:Admin")) return Results.Unauthorized();
    var rule = body with { Id = Guid.NewGuid(), Code = body.Code?.Trim().ToUpperInvariant(), CategoryIds = body.CategoryIds ?? [] };
    if (!PromotionRules.IsValid(rule)) return Results.BadRequest("Invalid promotion rules.");
    try { await store.CreateAsync(rule, token); }
    catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
    { return Results.Conflict("Coupon code already exists."); }
    return Results.Created($"/api/promotions/{rule.Id}", rule);
});
app.MapPut("/api/promotions/{id:guid}/active", async (Guid id, bool active, HttpContext ctx, PromotionStore store, CancellationToken token) =>
{
    if (!Authorized(ctx, "PromotionKeys:Admin")) return Results.Unauthorized();
    return await store.SetActiveAsync(id, active, token) ? Results.NoContent() : Results.NotFound();
});
app.Run();
