using MediatR;
using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;

namespace Cart.Application.Commands;

public sealed record SetCartQuantityCommand(Guid CustomerId, Guid VariantId, int Quantity) : IRequest<Result>, ITxRequest;
