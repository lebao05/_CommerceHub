using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order.API.Payments;
using Order.Application.Abstractions;
using Order.Domain.Enums;

namespace Order.API.Controllers;

[ApiController]
[Route("api/payments/vnpay")]
public sealed class VnpayController(
    IOrderRepository orders, VnpayPaymentProcessor processor, VnpayGateway gateway,
    ILogger<VnpayController> logger, IConfiguration configuration) : ControllerBase
{
    private sealed record VnpayReply(
        [property: JsonPropertyName("RspCode")] string Code,
        [property: JsonPropertyName("Message")] string Message);

    [Authorize]
    [HttpPost("{orderId:guid}/checkout")]
    public async Task<IActionResult> Checkout(Guid orderId, CancellationToken token)
    {
        var subject = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(subject, out var customerId)) return Unauthorized();
        var order = await orders.FindByIdAsync(orderId, token);
        if (order is null || order.CustomerId != customerId) return NotFound();
        if (order.OrderStatus != OrderStatus.AwaitingPayment || order.Payment is null ||
            order.Payment.Created.AddMinutes(15) <= DateTime.UtcNow ||
            order.PromotionExpiresAt <= DateTime.UtcNow) return Conflict("Payment window is closed.");
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        return Ok(new { paymentUrl = gateway.CreateUrl(order, ip) });
    }

    [AllowAnonymous]
    [HttpGet("return")]
    public IActionResult Return()
    {
        if (!gateway.Verify(Request.Query) ||
            !Guid.TryParseExact(Request.Query["vnp_TxnRef"].ToString(), "N", out var orderId))
            return BadRequest("Invalid payment return.");
        var baseUrl = configuration["Vnpay:OrderDetailsBaseUrl"];
        return string.IsNullOrWhiteSpace(baseUrl)
            ? Ok(new { message = "Payment result received. Check the order status for confirmation." })
            : Redirect(baseUrl.TrimEnd('/') + "/" + orderId);
    }

    [AllowAnonymous]
    [HttpGet("ipn")]
    public async Task<IActionResult> Ipn(CancellationToken token)
    {
        IActionResult Reply(string code, string message) => Ok(new VnpayReply(code, message));
        if (!gateway.Verify(Request.Query)) return Reply("97", "Invalid signature");
        if (!Guid.TryParseExact(Request.Query["vnp_TxnRef"].ToString(), "N", out var orderId))
            return Reply("01", "Order not found");
        if (!long.TryParse(Request.Query["vnp_Amount"].ToString(), System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out var amount))
            return Reply("04", "Invalid amount");
        var success = Request.Query["vnp_ResponseCode"] == "00" && Request.Query["vnp_TransactionStatus"] == "00";
        var code = Request.Query["vnp_ResponseCode"].ToString();
        if (!success && (code is not ("24" or "11") || Request.Query["vnp_TransactionStatus"] == "00"))
            return Reply("99", "Reconciliation required");
        try
        {
            var result = await processor.ProcessAsync(orderId, amount, success,
                success ? Request.Query["vnp_TransactionNo"].ToString() : "VNPay response: " + code, token);
            if (result == "Reconcile")
                logger.LogCritical("VNPay result requires reconciliation for order {OrderId}", orderId);
            return result switch
            {
                "Processed" => Reply("00", "Confirm success"),
                "Closed" => Reply("02", "Order already confirmed or closed"),
                "NotFound" => Reply("01", "Order not found"),
                "InvalidAmount" => Reply("04", "Invalid amount"),
                _ => Reply("99", "Reconciliation required")
            };
        }
        catch (Exception exception) when (!token.IsCancellationRequested)
        {
            logger.LogError(exception, "VNPay notification processing failed for order {OrderId}", orderId);
            return Reply("99", "Please retry");
        }
    }
}
