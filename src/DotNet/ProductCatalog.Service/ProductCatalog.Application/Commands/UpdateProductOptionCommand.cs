using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public sealed record UpdateProductOptionCommand(Guid ProductId, Guid OptionId, string Name)
    : IRequest<Result>, ITxRequest;
