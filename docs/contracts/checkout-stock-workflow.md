# Checkout, promotions and VNPay

## Order lifecycle

```text
Place order → Submitted
  → Order outbox: OrderStatusChangedToSubmittedIntegrationEvent
  → Promotion.Service validates and reserves a coupon or automatic promotion
      ├─ OrderPromotionRejectedIntegrationEvent → Order: Cancelled
      └─ OrderPromotionValidatedIntegrationEvent
          → Order saves discount and moves to AwaitingValidation
          → Order outbox: OrderStatusChangedToAwaitingValidationIntegrationEvent
          → Merchandise checks and reserves stock
              ├─ Rejected → Cancelled
              └─ Available → StockConfirmed → AwaitingPayment
                  ├─ VNPay success → Confirmed
                  └─ VNPay failure/timeout → Cancelled
```

Promotion consumes `OrderCancelledIntegrationEvent` to release a hold and `PaymentCompletedIntegrationEvent` to redeem it. Merchandise consumes order status changes to release or commit stock. Each service persists its state and outgoing events in its own database. RabbitMQ can redeliver messages, so promotion records one decision per order and reuses the stored outbox event ID.

The submitted event includes order ID, customer ID, coupon code and catalog price/category snapshots. An order without a coupon still receives a validation result for automatic promotions or for no discount. The order total is provisional until validation completes.

Promotion holds count against usage limits until released or redeemed. The hold expiration limits checkout; payment reconciliation determines the outcome before release. Inspect abandoned holds during operational recovery.

## Setup

1. Create `orderingdb` and `promotiondb`. Apply Order migrations with `dotnet ef database update --project src/DotNet/Order.Service/Order.Infrastructure --startup-project src/DotNet/Order.Service/Order.Infrastructure --context OrderDbContext`, setting `ConnectionStrings__OrderDb` for the command.
2. Set `ConnectionStrings__PromotionDb` for Promotion. Set `InitializeDatabase=true` once to create or upgrade the promotion tables, then disable it. The schema is in `Promotion.Infrastructure/schema.sql`.
3. Configure `ConnectionStrings__EventBus` for Order, Promotion and Merchandise to use the same RabbitMQ broker. Set `PromotionKeys__Admin` on Promotion for its administration API. No HTTP connection between Order and Promotion is required.
4. Set `Vnpay__TerminalCode`, `Vnpay__HashSecret`, `Vnpay__ReturnUrl`, `Vnpay__PaymentUrl`, `Vnpay__QueryUrl` and `Vnpay__ServerIp` on Order. Register the public HTTPS `/api/payments/vnpay/ipn` endpoint with VNPay. The checked-in URLs point to the sandbox.
5. Start PostgreSQL, RabbitMQ, Merchandise and Promotion before Order. Drain the previous version's submitted events before upgrading because the submitted event now carries the promotion snapshot. Remove the old `ordering-service` queue binding for `OrderStatusChangedToSubmittedIntegrationEvent` in RabbitMQ after draining. Promotion owns that subscription now.

## API

- `POST /api/promotions` on Promotion creates a rule with the admin `X-Api-Key`. `GET /api/promotions` lists rules. `PUT /api/promotions/{id}/active?active=false` pauses one.
- `POST /api/orders` accepts optional `couponCode` and `paymentMethod: "vnpay"`. It returns `Submitted`; poll order details for the validated total and status.
- Once the order reaches `AwaitingPayment`, call `POST /api/payments/vnpay/{orderId}/checkout` as the customer and redirect to the returned `paymentUrl`.
- VNPay calls `GET /api/payments/vnpay/ipn`. The browser return endpoint verifies the signature. A reconciliation worker queries VNPay for overdue sessions and closes sessions after a verified not-found response. Unresolved results remain pending for investigation.

Promotion rules support coupon, automatic and scheduled flash-sale discounts, percentage or fixed amounts, minimum subtotal, category restrictions, maximum discounts and total usage limits. One promotion applies per order. Example body with UTC dates:

```json
{
  "name": "SAVE10", "type": "coupon", "discountType": "percentage",
  "discountValue": 10, "minimumOrderAmount": 500000, "maximumDiscountAmount": 50000,
  "totalUsageLimit": 1000, "categoryIds": [], "code": "SAVE10",
  "startAt": "2026-06-01T00:00:00Z", "endAt": "2027-06-01T00:00:00Z", "active": true
}
```

Use `type: "flash_sale"` with no code for a scheduled sale. Empty category IDs apply to all products. Refunds and multiple payment attempts are outside this implementation. The storefront still uses sample cart data. Test callbacks and reconciliation with the VNPay sandbox before production traffic.
