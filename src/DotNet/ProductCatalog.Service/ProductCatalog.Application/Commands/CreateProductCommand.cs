using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public record CreateProductCommand(
    string Name,
    string Slug,
    IReadOnlyList<Guid> CategoryIds,
    string? Description = null,
    Guid? BrandId = null
) : IRequest<Result<Guid>>;
