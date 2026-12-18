using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Merchandise.Application.Commands;

public sealed record CreateProductOptionCommand(Guid ProductId, string Name,
    IReadOnlyList<ProductOptionValueInput>? Values = null, string? ExistingVariantsValue = null)
    : IRequest<Result<Guid>>, ITxRequest;

public sealed record ProductOptionValueInput(string Value, decimal? Price);
