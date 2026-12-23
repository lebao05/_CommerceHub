using Promotion.Domain.Entities;
using MediatR;
using Promotion.Domain;

namespace Promotion.Application.Queries;

public sealed record ListPromotionsQuery : IRequest<IReadOnlyList<PromotionRule>>;

