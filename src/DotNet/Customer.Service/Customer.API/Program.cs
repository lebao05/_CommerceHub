using System.Security.Claims;
using MediatR;
using Customer.Application;
using Customer.Domain;
using Customer.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCustomerApplication();
builder.Services.AddCustomerInfrastructure(builder.Configuration);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["Authentication:Authority"];
    options.Audience = builder.Configuration["Authentication:Audience"];
    options.MapInboundClaims = false;
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    options.TokenValidationParameters.RoleClaimType = "role";
});
builder.Services.AddAuthorization();
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "customer" }));
app.MapGet("/api/customers/me", async (HttpContext context, ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return Results.Ok(await sender.Send(new GetCustomerProfileQuery(userId, context.User.FindFirst("name")?.Value), token));
}).RequireAuthorization();

app.MapPut("/api/customers/me", async (UpdateCustomerProfileRequest request, HttpContext context,
    ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var error = CustomerRules.ValidateProfile(request.FullName, request.Phone, request.Gender, request.DateOfBirth);
    if (error is not null) return Results.BadRequest(new { error });
    return Results.Ok(await sender.Send(new UpdateCustomerProfileCommand(userId, context.User.FindFirst("name")?.Value, request), token));
}).RequireAuthorization();

app.MapGet("/api/customers/me/addresses", async (HttpContext context, ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return Results.Ok(await sender.Send(new ListCustomerAddressesQuery(userId), token));
}).RequireAuthorization();

app.MapPost("/api/customers/me/addresses", async (SaveCustomerAddressRequest request, HttpContext context,
    ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var error = CustomerRules.ValidateAddress(request.Label, request.RecipientName, request.Phone, request.Street, request.City, request.Province);
    if (error is not null) return Results.BadRequest(new { error });
    var result = await sender.Send(new SaveCustomerAddressCommand(userId, context.User.FindFirst("name")?.Value, null, request), token);
    return Results.Created($"/api/customers/me/addresses/{result!.Id}", result);
}).RequireAuthorization();

app.MapPut("/api/customers/me/addresses/{id:guid}", async (Guid id, SaveCustomerAddressRequest request,
    HttpContext context, ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var error = CustomerRules.ValidateAddress(request.Label, request.RecipientName, request.Phone, request.Street, request.City, request.Province);
    if (error is not null) return Results.BadRequest(new { error });
    var result = await sender.Send(new SaveCustomerAddressCommand(userId, context.User.FindFirst("name")?.Value, id, request), token);
    return result is null ? Results.NotFound() : Results.Ok(result);
}).RequireAuthorization();

app.MapPut("/api/customers/me/addresses/{id:guid}/default", async (Guid id, HttpContext context,
    ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return await sender.Send(new SetDefaultAddressCommand(userId, id), token) ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization();

app.MapDelete("/api/customers/me/addresses/{id:guid}", async (Guid id, HttpContext context,
    ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return await sender.Send(new DeleteCustomerAddressCommand(userId, id), token) ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization();

app.MapGet("/api/customers/me/notification-settings", async (HttpContext context, ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return Results.Ok(await sender.Send(new GetNotificationSettingsQuery(userId, context.User.FindFirst("name")?.Value), token));
}).RequireAuthorization();

app.MapPut("/api/customers/me/notification-settings", async (CustomerNotificationSettings request,
    HttpContext context, ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return Results.Ok(await sender.Send(new UpdateNotificationSettingsCommand(userId, context.User.FindFirst("name")?.Value,
        request.NotificationsEnabled), token));
}).RequireAuthorization();

app.Run();

static bool TryGetIdentityUser(ClaimsPrincipal principal, out string userId)
{
    userId = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
    return !string.IsNullOrWhiteSpace(userId);
}
