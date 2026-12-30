using MediatR;
using BuildingBlocks.Core.Domain.Shared;

namespace Cart.Application.Queries;

public sealed record GetCartQuery(Guid CustomerId) : IRequest<Result<CartView>>;
