using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public sealed record CreateProductOptionCommand(Guid ProductId, string Name)
    : IRequest<Result<Guid>>, ITxRequest;
