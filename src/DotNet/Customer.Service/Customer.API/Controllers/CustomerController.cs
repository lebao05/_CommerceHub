using System.Security.Claims;
using BuildingBlocks.Infrastructure.Responses;
using Customer.API.Contracts;
using Customer.Application.Commands;
using Customer.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Customer.API.Controllers;

[ApiController]
[Authorize]
[Route("api/customers/me")]
public sealed class CustomerController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> GetProfile(CancellationToken token)
    {
        if (!TryGetIdentityUser(out var userId)) return Results.Unauthorized();
        var result = await sender.Send(new GetCustomerProfileQuery(userId, User.FindFirst("name")?.Value), token);
        return result.ToHttpResult(profile => Results.Ok(profile));
    }

    [HttpPut]
    public async Task<IResult> UpdateProfile(UpdateCustomerProfileRequest request, CancellationToken token)
    {
        if (!TryGetIdentityUser(out var userId)) return Results.Unauthorized();
        var result = await sender.Send(new UpdateCustomerProfileCommand(userId, User.FindFirst("name")?.Value,
            request.FullName, request.Phone, request.Gender, request.DateOfBirth), token);
        return result.ToHttpResult(profile => Results.Ok(profile));
    }

    [HttpGet("addresses")]
    public async Task<IResult> ListAddresses(CancellationToken token)
    {
        if (!TryGetIdentityUser(out var userId)) return Results.Unauthorized();
        var result = await sender.Send(new ListCustomerAddressesQuery(userId), token);
        return result.ToHttpResult(addresses => Results.Ok(addresses));
    }

    [HttpPost("addresses")]
    public async Task<IResult> CreateAddress(CreateCustomerAddressRequest request, CancellationToken token)
    {
        if (!TryGetIdentityUser(out var userId)) return Results.Unauthorized();
        var result = await sender.Send(new SaveCustomerAddressCommand(userId, User.FindFirst("name")?.Value,
            null, request.Label, request.RecipientName, request.Phone, request.Street, request.City,
            request.Province, request.IsDefault), token);
        return result.ToHttpResult(address => Results.Created($"/api/customers/me/addresses/{address.Id}", address));
    }

    [HttpPut("addresses/{id:guid}")]
    public async Task<IResult> UpdateAddress(Guid id, UpdateCustomerAddressRequest request, CancellationToken token)
    {
        if (!TryGetIdentityUser(out var userId)) return Results.Unauthorized();
        var result = await sender.Send(new SaveCustomerAddressCommand(userId, User.FindFirst("name")?.Value,
            id, request.Label, request.RecipientName, request.Phone, request.Street, request.City,
            request.Province, request.IsDefault), token);
        return result.ToHttpResult(address => Results.Ok(address));
    }

    [HttpPut("addresses/{id:guid}/default")]
    public async Task<IResult> SetDefaultAddress(Guid id, CancellationToken token)
    {
        if (!TryGetIdentityUser(out var userId)) return Results.Unauthorized();
        return (await sender.Send(new SetDefaultAddressCommand(userId, id), token)).ToHttpResult();
    }

    [HttpDelete("addresses/{id:guid}")]
    public async Task<IResult> DeleteAddress(Guid id, CancellationToken token)
    {
        if (!TryGetIdentityUser(out var userId)) return Results.Unauthorized();
        return (await sender.Send(new DeleteCustomerAddressCommand(userId, id), token)).ToHttpResult();
    }

    [HttpGet("notification-settings")]
    public async Task<IResult> GetNotificationSettings(CancellationToken token)
    {
        if (!TryGetIdentityUser(out var userId)) return Results.Unauthorized();
        var result = await sender.Send(new GetNotificationSettingsQuery(userId, User.FindFirst("name")?.Value), token);
        return result.ToHttpResult(enabled => Results.Ok(new { notificationsEnabled = enabled }));
    }

    [HttpPut("notification-settings")]
    public async Task<IResult> UpdateNotificationSettings(UpdateCustomerNotificationSettingsRequest request,
        CancellationToken token)
    {
        if (!TryGetIdentityUser(out var userId)) return Results.Unauthorized();
        var result = await sender.Send(new UpdateNotificationSettingsCommand(userId, User.FindFirst("name")?.Value,
            request.NotificationsEnabled), token);
        return result.ToHttpResult(enabled => Results.Ok(new { notificationsEnabled = enabled }));
    }

    private bool TryGetIdentityUser(out string userId)
    {
        userId = User.FindFirst("sub")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        return !string.IsNullOrWhiteSpace(userId);
    }
}
