using MediatR;

namespace Cart.Application.Commands;

public sealed record ClearCartCommand(Guid CustomerId) : IRequest<CartChange>;
