using Promotion.Domain.Entities;
using PromotionEntity = global::Promotion.Domain.Entities.Promotion;
using MediatR;
using Promotion.Domain;

namespace Promotion.Application.Commands;

public sealed record UpdatePromotionCommand(PromotionEntity Rule) : IRequest<bool>;

