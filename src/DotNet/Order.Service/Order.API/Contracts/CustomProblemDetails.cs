using BuildingBlocks.Core.Domain.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Order.API.Contracts;

/// <summary>
/// RFC 7807 body returned for a failed <see cref="Result"/>. <see cref="ProblemDetails.Type"/> carries
/// the first error code (for example <c>Order.NotFound</c>) so clients can branch on it.
/// </summary>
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
        Extensions[nameof(errors)] = errors ?? [error];
    }
}
