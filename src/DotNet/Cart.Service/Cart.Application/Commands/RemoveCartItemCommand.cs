using MediatR;

namespace Cart.Application.Commands;

public sealed record RemoveCartItemCommand(Guid CustomerId, Guid VariantId) : IRequest<CartChange>;
