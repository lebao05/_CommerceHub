using MediatR;

namespace Promotion.Application.Commands;

public sealed record SetPromotionActiveCommand(Guid Id, bool Active) : IRequest<bool>;
