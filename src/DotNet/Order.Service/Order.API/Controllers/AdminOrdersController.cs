using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order.Infrastructure.Persistence;
namespace Order.API.Controllers;
[ApiController, Authorize(Roles = "Admin,SalesAdmin,SystemAdmin")]
[Route("api/admin/orders")]
public sealed class AdminOrdersController(OrderDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken token)
    {
        var rows = await db.Orders.AsNoTracking().OrderByDescending(o => o.PlacedAt).Take(500)
            .Select(o => new { o.Id, o.CustomerId, o.OrderStatus, o.GrandTotal,
                o.PlacedAt, o.DiscountAmount, o.CustomerPhone,
                Items = o.Items.Select(i => new { i.ProductName, i.Quantity, i.UnitPrice }).ToArray() })
            .ToListAsync(token);
        return Ok(rows.Select(o => new { o.Id, o.CustomerId, Status = o.OrderStatus.ToString(),
            o.GrandTotal, o.PlacedAt, o.DiscountAmount, o.CustomerPhone, o.Items }));
    }
}
