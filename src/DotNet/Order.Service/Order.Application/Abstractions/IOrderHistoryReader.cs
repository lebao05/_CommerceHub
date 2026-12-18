using Order.Application.Orders;

namespace Order.Application.Abstractions;

public interface IOrderHistoryReader
{
    Task<(List<OrderSummaryDto> Items, long Total)> ListAsync(
        Guid customerId, int page, int pageSize, string? status, CancellationToken token);
}
