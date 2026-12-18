using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Order.Application.Orders.Commands;

public sealed record SetOrderPromotionResultCommand(Guid OrderId, Guid? PromotionId, Guid? ReservationId,
    decimal DiscountAmount, DateTime? ExpiresAt, string? RejectionReason) : IRequest<Result<OrderDto>>;
