using System.Security.Claims;
using MediatR;
using Customer.Application;
using Customer.Application.Commands;
using Customer.Application.Queries;
using Customer.API.Contracts;
using Customer.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using BuildingBlocks.Infrastructure.Controller;
using BuildingBlocks.Infrastructure.Responses;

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
app.UseMiddleware<ExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "customer" }));
app.MapGet("/api/customers/me", async (HttpContext context, ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var result = await sender.Send(new GetCustomerProfileQuery(userId, context.User.FindFirst("name")?.Value), token);
    return result.ToHttpResult(profile => Results.Ok(profile));
}).RequireAuthorization();

app.MapPut("/api/customers/me", async (UpdateCustomerProfileRequest request, HttpContext context,
    ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var result = await sender.Send(new UpdateCustomerProfileCommand(userId, context.User.FindFirst("name")?.Value,
        request.FullName, request.Phone, request.Gender, request.DateOfBirth), token);
    return result.ToHttpResult(profile => Results.Ok(profile));
}).RequireAuthorization();

app.MapGet("/api/customers/me/addresses", async (HttpContext context, ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var result = await sender.Send(new ListCustomerAddressesQuery(userId), token);
    return result.ToHttpResult(addresses => Results.Ok(addresses));
}).RequireAuthorization();

app.MapPost("/api/customers/me/addresses", async (SaveCustomerAddressRequest request, HttpContext context,
    ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var result = await sender.Send(new SaveCustomerAddressCommand(userId, context.User.FindFirst("name")?.Value,
        null, request.Label, request.RecipientName, request.Phone, request.Street, request.City, request.Province,
        request.IsDefault), token);
    return result.ToHttpResult(address => Results.Created($"/api/customers/me/addresses/{address.Id}", address));
}).RequireAuthorization();

app.MapPut("/api/customers/me/addresses/{id:guid}", async (Guid id, SaveCustomerAddressRequest request,
    HttpContext context, ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var result = await sender.Send(new SaveCustomerAddressCommand(userId, context.User.FindFirst("name")?.Value,
        id, request.Label, request.RecipientName, request.Phone, request.Street, request.City, request.Province,
        request.IsDefault), token);
    return result.ToHttpResult(address => Results.Ok(address));
}).RequireAuthorization();

app.MapPut("/api/customers/me/addresses/{id:guid}/default", async (Guid id, HttpContext context,
    ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return (await sender.Send(new SetDefaultAddressCommand(userId, id), token)).ToHttpResult();
}).RequireAuthorization();

app.MapDelete("/api/customers/me/addresses/{id:guid}", async (Guid id, HttpContext context,
    ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    return (await sender.Send(new DeleteCustomerAddressCommand(userId, id), token)).ToHttpResult();
}).RequireAuthorization();

app.MapGet("/api/customers/me/notification-settings", async (HttpContext context, ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var result = await sender.Send(new GetNotificationSettingsQuery(userId, context.User.FindFirst("name")?.Value), token);
    return result.ToHttpResult(enabled => Results.Ok(new { notificationsEnabled = enabled }));
}).RequireAuthorization();

app.MapPut("/api/customers/me/notification-settings", async (UpdateCustomerNotificationSettingsRequest request,
    HttpContext context, ISender sender, CancellationToken token) =>
{
    if (!TryGetIdentityUser(context.User, out var userId)) return Results.Unauthorized();
    var result = await sender.Send(new UpdateNotificationSettingsCommand(userId, context.User.FindFirst("name")?.Value,
        request.NotificationsEnabled), token);
    return result.ToHttpResult(enabled => Results.Ok(new { notificationsEnabled = enabled }));
}).RequireAuthorization();

app.Run();

static bool TryGetIdentityUser(ClaimsPrincipal principal, out string userId)
{
    userId = principal.FindFirst("sub")?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
    return !string.IsNullOrWhiteSpace(userId);
}
