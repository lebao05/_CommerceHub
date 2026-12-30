using MediatR;
using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;

namespace Cart.Application.Commands;

public sealed record RemoveCartItemCommand(Guid CustomerId, Guid VariantId) : IRequest<Result>, ITxRequest;
