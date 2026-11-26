using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Slug,
    Guid CategoryId,
    string? Description
) : IRequest<Result>, ITxRequest;
