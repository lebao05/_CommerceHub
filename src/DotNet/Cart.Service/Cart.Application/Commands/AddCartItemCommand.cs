using MediatR;
using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;

namespace Cart.Application.Commands;

public sealed record AddCartItemCommand(Guid CustomerId, Guid VariantId, int Quantity) : IRequest<Result>, ITxRequest;
