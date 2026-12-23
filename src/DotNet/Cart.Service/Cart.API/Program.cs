using Cart.Application.Abstractions;
using Cart.Infrastructure;
using Cart.Application;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCartInfrastructure(builder.Configuration);
builder.Services.AddCartApplication();
builder.Services.AddCartEventBus(builder.Configuration);
var authority = builder.Configuration["Authentication:Authority"];
var audience = builder.Configuration["Authentication:Audience"];
if (!Uri.TryCreate(authority, UriKind.Absolute, out var authorityUri) ||
    (authorityUri.Scheme != Uri.UriSchemeHttp && authorityUri.Scheme != Uri.UriSchemeHttps) ||
    (!builder.Environment.IsDevelopment() && authorityUri.Scheme != Uri.UriSchemeHttps))
    throw new InvalidOperationException("Authentication:Authority must be HTTPS outside Development.");
if (string.IsNullOrWhiteSpace(audience)) throw new InvalidOperationException("Authentication:Audience is required.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.Authority = authorityUri.ToString();
    options.Audience = audience;
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters { ValidateAudience = true };
});
builder.Services.AddAuthorization(options => options.AddPolicy("customer", policy =>
    policy.RequireAuthenticatedUser().RequireAssertion(context =>
        Guid.TryParse(context.User.FindFirst("sub")?.Value, out var id) && id != Guid.Empty)));
builder.Services.AddControllers();

var app = builder.Build();
app.Use(async (context, next) =>
{
    try { await next(context); }
    catch (Exception exception) when (exception is RedisException or CatalogUnavailableException)
    {
        if (context.Response.HasStarted) throw;
        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        await context.Response.WriteAsJsonAsync(new { title = "Cart dependency unavailable." });
    }
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", async (IConnectionMultiplexer redis) =>
{
    try
    {
        await redis.GetDatabase().PingAsync();
        return Results.Ok();
    }
    catch (RedisException)
    {
        return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    }
});
app.Run();

