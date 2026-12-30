using Content.Application;
using Content.Application.Commands;
using Content.Application.Queries;
using MediatR;
using Content.Domain;
using Content.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddContentApplication();
builder.Services.AddContentInfrastructure(builder.Configuration);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["Authentication:Authority"];
    options.Audience = builder.Configuration["Authentication:Audience"];
    options.MapInboundClaims = false;
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    options.TokenValidationParameters.RoleClaimType = "role";
});
builder.Services.AddAuthorization(options => options.AddPolicy("admin", policy =>
    policy.RequireAuthenticatedUser().RequireRole("Admin", "SalesAdmin", "SystemAdmin")));
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok());
app.MapGet("/api/content", async (ISender sender, CancellationToken token) =>
    Results.Ok(await sender.Send(new ListCampaignsQuery(true), token)));
app.MapGet("/api/content/admin", async (ISender sender, CancellationToken token) =>
    Results.Ok(await sender.Send(new ListCampaignsQuery(false), token))).RequireAuthorization("admin");
app.MapPost("/api/content/admin", async (Campaign body, ISender sender, CancellationToken token) =>
{
    if (!body.IsValid()) return Results.BadRequest(new { error = "Provide a title, banner or popup type, valid dates, and safe image and destination URLs." });
    var campaign = body with { Id = Guid.NewGuid() };
    await sender.Send(new SaveCampaignCommand(campaign, false), token);
    return Results.Created($"/api/content/admin/{campaign.Id}", campaign);
}).RequireAuthorization("admin");
app.MapPut("/api/content/admin/{id:guid}", async (Guid id, Campaign body, ISender sender, CancellationToken token) =>
{
    if (!body.IsValid()) return Results.BadRequest(new { error = "Invalid campaign." });
    return await sender.Send(new SaveCampaignCommand(body with { Id = id }, true), token) ? Results.NoContent() : Results.NotFound();
}).RequireAuthorization("admin");
app.MapDelete("/api/content/admin/{id:guid}", async (Guid id, ISender sender, CancellationToken token) =>
    await sender.Send(new DeleteCampaignCommand(id), token) ? Results.NoContent() : Results.NotFound()).RequireAuthorization("admin");
app.Run();
