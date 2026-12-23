using MediatR;

namespace Cart.Application.Queries;

public sealed record GetCartQuery(Guid CustomerId) : IRequest<CartView>;
