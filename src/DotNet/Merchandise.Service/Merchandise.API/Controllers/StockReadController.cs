using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Merchandise.Infrastructure.Persistence;
namespace Merchandise.API.Controllers;
[ApiController, Authorize(Policy = "catalog-read")]
[Route("api/products/{productId:guid}/stock")]
public sealed class StockReadController(MerchandiseDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(Guid productId, CancellationToken token) =>
        Ok(await (from stock in db.StockItems.AsNoTracking()
            join variant in db.ProductVariants on stock.VariantId equals variant.Id
            where variant.ProductId == productId
            select new { stock.VariantId, stock.OnHand, stock.Reserved, Available = stock.OnHand - stock.Reserved })
            .ToArrayAsync(token));
}
