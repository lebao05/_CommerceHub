using Microsoft.EntityFrameworkCore;
using Order.Application.Abstractions;
using Order.Application.Orders;
using Order.Domain.Enums;

namespace Order.Infrastructure.Persistence.Repositories;

public sealed class OrderHistoryReader(OrderDbContext db) : IOrderHistoryReader
{
    public async Task<(List<OrderSummaryDto> Items, long Total)> ListAsync(
        Guid customerId, int page, int pageSize, string? status, CancellationToken token)
    {
        var query = db.Orders.AsNoTracking().Where(o => o.CustomerId == customerId);
        if (Enum.TryParse<OrderStatus>(status, true, out var parsed) && Enum.IsDefined(parsed))
            query = query.Where(o => o.OrderStatus == parsed);
        var total = await query.LongCountAsync(token);
        var rows = await query.OrderByDescending(o => o.PlacedAt).ThenByDescending(o => o.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(o => new { o.Id, o.OrderStatus, o.GrandTotal, o.PlacedAt, Count = o.Items.Count })
            .ToListAsync(token);
        return (rows.Select(o => new OrderSummaryDto(o.Id, o.OrderStatus.ToString(),
            o.GrandTotal, o.Count, o.PlacedAt)).ToList(), total);
    }
}
