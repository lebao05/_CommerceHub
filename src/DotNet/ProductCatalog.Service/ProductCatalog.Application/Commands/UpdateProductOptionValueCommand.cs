using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public sealed record UpdateProductOptionValueCommand(
    Guid ProductId,
    Guid OptionId,
    Guid ValueId,
    string Value
) : IRequest<Result>, ITxRequest;
