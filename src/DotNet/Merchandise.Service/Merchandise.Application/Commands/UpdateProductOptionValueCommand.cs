using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Merchandise.Application.Commands;

public sealed record UpdateProductOptionValueCommand(
    Guid ProductId,
    Guid OptionId,
    Guid ValueId,
    string Value,
    decimal? Price
) : IRequest<Result>, ITxRequest;
