using Promotion.Domain.Entities;
using PromotionEntity = global::Promotion.Domain.Entities.Promotion;
using MediatR;
using Promotion.Domain;

namespace Promotion.Application.Queries;

public sealed record ListPromotionsQuery : IRequest<IReadOnlyList<PromotionEntity>>;

