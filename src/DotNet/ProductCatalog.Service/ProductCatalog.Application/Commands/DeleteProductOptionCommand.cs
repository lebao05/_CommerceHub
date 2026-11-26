using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public sealed record DeleteProductOptionCommand(Guid ProductId, Guid OptionId)
    : IRequest<Result>, ITxRequest;
