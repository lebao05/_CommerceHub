using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Merchandise.Application.Commands;

public sealed record SubmitProductCommand(Guid ProductId, decimal Price) : IRequest<Result>, ITxRequest;

public sealed record UpdateVariantStockCommand(Guid ProductId, Guid VariantId, decimal OnHand)
    : IRequest<Result>, ITxRequest;
