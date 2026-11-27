using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Slug,
    IReadOnlyList<Guid> CategoryIds,
    string? Description,
    Guid? BrandId = null,
    bool ClearBrand = false
) : IRequest<Result>, ITxRequest;
