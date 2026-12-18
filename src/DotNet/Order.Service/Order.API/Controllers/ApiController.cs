using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.API.Contracts;

namespace Order.API.Controllers;

/// <summary>
/// Shared plumbing for the order controllers: the MediatR sender and the one place that turns a
/// failed <see cref="Result"/> into an HTTP status. Error codes are the contract, so the mapping
/// keys off their suffix rather than the message text.
/// </summary>
public abstract class ApiController(ISender sender) : ControllerBase
{
    protected readonly ISender _sender = sender;

    protected IActionResult HandleFailure(Result result)
    {
        var error = result.FirstError;
        var (status, title) = error.Code switch
        {
            _ when error.Code.EndsWith(".PromotionUnavailable", StringComparison.Ordinal) =>
                (StatusCodes.Status503ServiceUnavailable, "Service Unavailable"),
            _ when error.Code.EndsWith(".NotFound", StringComparison.Ordinal) =>
                (StatusCodes.Status404NotFound, "Not Found"),
            _ when error.Code.EndsWith(".AlreadyExists", StringComparison.Ordinal) ||
                   error.Code.EndsWith(".Conflict", StringComparison.Ordinal) ||
                   error.Code.EndsWith(".DuplicateIdempotencyKey", StringComparison.Ordinal) ||
                   error.Code.EndsWith(".InvalidStatusTransition", StringComparison.Ordinal) ||
                   error.Code.EndsWith(".AlreadyCancelled", StringComparison.Ordinal) =>
                (StatusCodes.Status409Conflict, "Conflict"),
            _ when error.Code.EndsWith(".Unauthorized", StringComparison.Ordinal) =>
                (StatusCodes.Status401Unauthorized, "Unauthorized"),
            _ when error.Code.EndsWith(".Forbidden", StringComparison.Ordinal) =>
                (StatusCodes.Status403Forbidden, "Forbidden"),
            _ => (StatusCodes.Status400BadRequest, "Bad Request")
        };

        var problemDetails = new CustomProblemDetails(
            title,
            status,
            error,
            result.Errors.ToArray());

        return new ObjectResult(problemDetails)
        {
            StatusCode = status
        };
    }
}
