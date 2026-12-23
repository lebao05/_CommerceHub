using Promotion.Domain.Entities;
using MediatR;
using Promotion.Domain;

namespace Promotion.Application.Commands;

public sealed record CreatePromotionCommand(PromotionRule Rule) : IRequest<bool>;

