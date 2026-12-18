using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Merchandise.Application.Commands;

public sealed record CreateProductOptionCommand(Guid ProductId, string Name,
    IReadOnlyList<string>? Values = null, string? ExistingVariantsValue = null)
    : IRequest<Result<Guid>>, ITxRequest;
