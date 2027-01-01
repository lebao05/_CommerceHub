using Content.Application;
using Content.Application.Commands;
using Content.Application.Queries;
using MediatR;
using Content.Domain;
using Content.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using BuildingBlocks.Infrastructure.Responses;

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
    var campaign = new Campaign(Guid.NewGuid(), body.Kind, body.Title, body.Description,
        body.ImageUrl, body.LinkUrl, body.LinkLabel, body.StartsAt, body.EndsAt, body.Enabled, body.SortOrder);
    var result = await sender.Send(new SaveCampaignCommand(campaign, false), token);
    return result.ToHttpResult(() => Results.Created($"/api/content/admin/{campaign.Id}", campaign));
}).RequireAuthorization("admin");
app.MapPut("/api/content/admin/{id:guid}", async (Guid id, Campaign body, ISender sender, CancellationToken token) =>
{
    var campaign = new Campaign(id, body.Kind, body.Title, body.Description,
        body.ImageUrl, body.LinkUrl, body.LinkLabel, body.StartsAt, body.EndsAt, body.Enabled, body.SortOrder);
    var result = await sender.Send(new SaveCampaignCommand(campaign, true), token);
    return result.ToHttpResult();
}).RequireAuthorization("admin");
app.MapDelete("/api/content/admin/{id:guid}", async (Guid id, ISender sender, CancellationToken token) =>
    (await sender.Send(new DeleteCampaignCommand(id), token)).ToHttpResult()).RequireAuthorization("admin");
app.Run();
