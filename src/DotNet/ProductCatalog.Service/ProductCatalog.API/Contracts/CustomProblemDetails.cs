using BuildingBlocks.Core.Domain.Shared;
using Microsoft.AspNetCore.Mvc;

namespace ProductCatalog.API.Contracts;

public sealed class CustomProblemDetails : ProblemDetails
{
    public CustomProblemDetails(
        string title,
        int status,
        Error error,
        Error[]? errors = null)
    {
        Title = title;
        Status = status;
        Type = error.Code;
        Detail = error.Message;
        Extensions[nameof(errors)] = errors;
    }
}
