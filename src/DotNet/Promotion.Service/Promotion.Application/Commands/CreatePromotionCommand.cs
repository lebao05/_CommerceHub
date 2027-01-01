using Promotion.Domain.Entities;
using MediatR;
using Promotion.Domain;
using PromotionEntity = global::Promotion.Domain.Entities.Promotion;

namespace Promotion.Application.Commands;

public sealed record CreatePromotionCommand(PromotionEntity Rule) : IRequest<bool>;

