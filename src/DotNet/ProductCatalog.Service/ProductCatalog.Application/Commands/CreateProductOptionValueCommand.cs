using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public sealed record CreateProductOptionValueCommand(Guid ProductId, Guid OptionId, string Value)
    : IRequest<Result<Guid>>, ITxRequest;
