using MediatR;

namespace Cart.Application.Commands;

public sealed record SetCartQuantityCommand(Guid CustomerId, Guid VariantId, int Quantity) : IRequest<CartChange>;
