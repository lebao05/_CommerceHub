using System.Security.Claims;
using Customer.API;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["Authentication:Authority"];
    options.Audience = builder.Configuration["Authentication:Audience"];
    options.MapInboundClaims = false;
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    options.TokenValidationParameters.RoleClaimType = "role";
});
builder.Services.AddAuthorization();
var connectionString = builder.Configuration.GetConnectionString("CustomerDb")
    ?? throw new InvalidOperationException("ConnectionStrings:CustomerDb is required.");
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
builder.Services.AddSingleton<CustomerStore>();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
if (app.Configuration.GetValue<bool>("InitializeDatabase"))
    await app.Services.GetRequiredService<CustomerStore>().InitializeAsync(CancellationToken.None);

app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "customer" }));
app.MapGet("/api/customers/me", async (HttpContext context, CustomerStore store, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return Results.Ok(await store.GetProfileAsync(userId, context.User.FindFirst("name")?.Value, token));
}).RequireAuthorization();

app.MapPut("/api/customers/me", async (UpdateCustomerProfileRequest request, HttpContext context,
    CustomerStore store, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var error = ValidateProfile(request);
    if (error is not null) return Results.BadRequest(new { error });
    return Results.Ok(await store.UpdateProfileAsync(userId, context.User.FindFirst("name")?.Value, request, token));
}).RequireAuthorization();

app.MapGet("/api/customers/me/addresses", async (HttpContext context, CustomerStore store, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return Results.Ok(await store.ListAddressesAsync(userId, token));
}).RequireAuthorization();

app.MapPost("/api/customers/me/addresses", async (SaveCustomerAddressRequest request, HttpContext context,
    CustomerStore store, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var error = ValidateAddress(request);
    if (error is not null) return Results.BadRequest(new { error });
    var result = await store.SaveAddressAsync(userId, context.User.FindFirst("name")?.Value, null, request, token);
    return Results.Created($"/api/customers/me/addresses/{result!.Id}", result);
}).RequireAuthorization();

app.MapPut("/api/customers/me/addresses/{id:guid}", async (Guid id, SaveCustomerAddressRequest request,
    HttpContext context, CustomerStore store, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var error = ValidateAddress(request);
    if (error is not null) return Results.BadRequest(new { error });
    var result = await store.SaveAddressAsync(userId, context.User.FindFirst("name")?.Value, id, request, token);
    return result is null ? Results.NotFound() : Results.Ok(result);
}).RequireAuthorization();

app.MapPut("/api/customers/me/addresses/{id:guid}/default", async (Guid id, HttpContext context,
    CustomerStore store, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return await store.SetDefaultAddressAsync(userId, id, token) ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization();

app.MapDelete("/api/customers/me/addresses/{id:guid}", async (Guid id, HttpContext context,
    CustomerStore store, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return await store.DeleteAddressAsync(userId, id, token) ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization();

app.MapGet("/api/customers/me/notification-settings", async (HttpContext context, CustomerStore store, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return Results.Ok(await store.GetNotificationSettingsAsync(userId, context.User.FindFirst("name")?.Value, token));
}).RequireAuthorization();

app.MapPut("/api/customers/me/notification-settings", async (CustomerNotificationSettings request,
    HttpContext context, CustomerStore store, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return Results.Ok(await store.UpdateNotificationSettingsAsync(userId, context.User.FindFirst("name")?.Value,
        request.NotificationsEnabled, token));
}).RequireAuthorization();

app.Run();

static bool TryGetIdentityUser(ClaimsPrincipal principal, out string userId)
{
    userId = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
    return !string.IsNullOrWhiteSpace(userId);
}

static string? ValidateProfile(UpdateCustomerProfileRequest request)
{
    if (string.IsNullOrWhiteSpace(request.FullName) || request.FullName.Trim().Length > 120)
        return "Full name is required and must be at most 120 characters.";
    if (request.Phone?.Length > 32) return "Phone number must be at most 32 characters.";
    if (request.Gender is not (null or "" or "male" or "female" or "other"))
        return "Gender must be male, female, or other.";
    if (request.DateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow)) return "Date of birth cannot be in the future.";
    return null;
}

static string? ValidateAddress(SaveCustomerAddressRequest request)
{
    if (string.IsNullOrWhiteSpace(request.Label) || request.Label.Trim().Length > 40) return "Address label is required and must be at most 40 characters.";
    if (string.IsNullOrWhiteSpace(request.RecipientName) || request.RecipientName.Trim().Length > 120) return "Recipient name is required and must be at most 120 characters.";
    if (string.IsNullOrWhiteSpace(request.Phone) || request.Phone.Trim().Length > 32) return "A valid recipient phone number is required.";
    if (string.IsNullOrWhiteSpace(request.Street) || request.Street.Trim().Length > 240) return "Street is required and must be at most 240 characters.";
    if (string.IsNullOrWhiteSpace(request.City) || request.City.Trim().Length > 120) return "City is required and must be at most 120 characters.";
    if (request.Province?.Length > 120) return "Province must be at most 120 characters.";
    return null;
}
