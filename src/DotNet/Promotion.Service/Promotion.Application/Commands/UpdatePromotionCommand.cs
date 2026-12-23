using Promotion.Domain.Entities;
using MediatR;
using Promotion.Domain;

namespace Promotion.Application.Commands;

public sealed record UpdatePromotionCommand(PromotionRule Rule) : IRequest<bool>;

