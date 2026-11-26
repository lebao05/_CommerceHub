using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.API.Contracts;

namespace ProductCatalog.API.Controllers;

public abstract class ApiController(ISender sender) : ControllerBase
{
    protected readonly ISender _sender = sender;

    protected IActionResult HandleFailure(Result result)
    {
        var error = result.FirstError;
        var (status, title) = error.Code switch
        {
            _ when error.Code.EndsWith(".NotFound", StringComparison.Ordinal) =>
                (StatusCodes.Status404NotFound, "Not Found"),
            _ when error.Code.EndsWith(".AlreadyExists", StringComparison.Ordinal) ||
                   error.Code.EndsWith(".Conflict", StringComparison.Ordinal) =>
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
