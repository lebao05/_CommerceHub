using BuildingBlocks.Core.Domain;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Order.Application.Orders.Queries;

/// <summary>
/// Paged order history for one customer. CustomerId comes from the token, so a caller can never
/// list somebody else's orders.
/// </summary>
public sealed record GetOrdersQuery(
    Guid CustomerId,
    int Page = 1,
    int PageSize = 10,
    string? Status = null)
    : IRequest<Result<ListResultModel<OrderSummaryDto>>>;
