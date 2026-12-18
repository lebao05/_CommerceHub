using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Merchandise.Application.Commands;

public sealed record CreateProductOptionValueCommand(Guid ProductId, Guid OptionId, string Value, decimal? Price)
    : IRequest<Result<Guid>>, ITxRequest;
