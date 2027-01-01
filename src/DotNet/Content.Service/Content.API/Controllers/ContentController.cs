using BuildingBlocks.Infrastructure.Responses;
using Content.API.Contracts;
using Content.Application.Commands;
using Content.Application.Queries;
using Content.Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Content.API.Controllers;

[ApiController]
[Route("api/content")]
public sealed class ContentController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken token) =>
        Ok(await sender.Send(new ListCampaignsQuery(true), token));

    [HttpGet("admin")]
    [Authorize(Policy = "admin")]
    public async Task<IActionResult> ListAdmin(CancellationToken token) =>
        Ok(await sender.Send(new ListCampaignsQuery(false), token));

    [HttpPost("admin")]
    [Authorize(Policy = "admin")]
    public async Task<IResult> Create(CreateCampaignRequest request, CancellationToken token)
    {
        var campaign = new Campaign(Guid.NewGuid(), request.Kind, request.Title, request.Description,
            request.ImageUrl, request.LinkUrl, request.LinkLabel, request.StartsAt, request.EndsAt,
            request.Enabled, request.SortOrder);
        var result = await sender.Send(new SaveCampaignCommand(campaign, false), token);
        return result.ToHttpResult(() => Results.Created($"/api/content/admin/{campaign.Id}", campaign));
    }

    [HttpPut("admin/{id:guid}")]
    [Authorize(Policy = "admin")]
    public async Task<IResult> Update(Guid id, UpdateCampaignRequest request, CancellationToken token)
    {
        var campaign = new Campaign(id, request.Kind, request.Title, request.Description,
            request.ImageUrl, request.LinkUrl, request.LinkLabel, request.StartsAt, request.EndsAt,
            request.Enabled, request.SortOrder);
        return (await sender.Send(new SaveCampaignCommand(campaign, true), token)).ToHttpResult();
    }

    [HttpDelete("admin/{id:guid}")]
    [Authorize(Policy = "admin")]
    public async Task<IResult> Delete(Guid id, CancellationToken token) =>
        (await sender.Send(new DeleteCampaignCommand(id), token)).ToHttpResult();
}
