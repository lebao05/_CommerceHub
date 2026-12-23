using MediatR;

namespace Cart.Application.Commands;

public sealed record AddCartItemCommand(Guid CustomerId, Guid VariantId, int Quantity) : IRequest<CartChange>;
