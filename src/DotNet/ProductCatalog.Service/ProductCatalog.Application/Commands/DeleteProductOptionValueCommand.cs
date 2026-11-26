using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public sealed record DeleteProductOptionValueCommand(Guid ProductId, Guid OptionId, Guid ValueId)
    : IRequest<Result>, ITxRequest;
