using MediatR;

namespace Promotion.Application.Queries;

public sealed record ListAvailablePromotionsQuery : IRequest<IReadOnlyList<AvailablePromotion>>;
