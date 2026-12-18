# Promotion Service Design

## Feature recommendations

| Feature | Recommended implementation | Priority |
| --- | --- | --- |
| Percentage discount | `DiscountType = Percentage`, `DiscountValue = 10`, optional maximum discount | MVP |
| Fixed discount | `DiscountType = FixedAmount`, `DiscountValue = 50000` | MVP |
| Minimum order amount | `MinimumOrderAmount` applied during validation | MVP |
| Usage limit | `TotalUsageLimit`, transactional reservations | MVP |
| Category restrictions | `PromotionCategory` mapping table | MVP |
| Flash sale | Scheduled promotion with `StartAt`, `EndAt`, and optional quantity limit | Next |

## Recommended database design

See [Promotion Service Database Design](promotion-service-database.md) for
PostgreSQL schemas, constraints, rule calculations, and concurrency handling.

| Table | Purpose |
| --- | --- |
| `promotions` | Discount rules, validity period, status |
| `coupons` | Coupon codes linked to promotions |
| `promotion_categories` | Eligible categories |
| `promotion_reservations` | Temporary usage during checkout |
| `promotion_redemptions` | Completed coupon usage |
| `outbox_messages` | Reliable integration events |

## Promotion entity

```csharp
public class Promotion
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public PromotionType Type { get; private set; }
    public DiscountType DiscountType { get; private set; }
    public decimal DiscountValue { get; private set; }
    public decimal? MinimumOrderAmount { get; private set; }
    public decimal? MaximumDiscountAmount { get; private set; }
    public int? TotalUsageLimit { get; private set; }
    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }
    public PromotionStatus Status { get; private set; }
}
```

```csharp
public enum PromotionType
{
    Coupon,
    Automatic,
    FlashSale
}

public enum DiscountType
{
    Percentage,
    FixedAmount
}

public enum PromotionStatus
{
    Draft,
    Active,
    Paused,
    Expired,
    Exhausted
}
```

## Recommended checkout flow

```mermaid
flowchart TD
    A[Order submitted] --> B[Validate promotion]
    B --> C{Eligible?}
    C -->|Yes| D[Reserve coupon usage]
    D --> E[Check inventory]
    E --> F{Stock available?}
    F -->|Yes| G[Payment - future]
    G --> H{Payment successful?}
    H -->|Yes| I[Commit redemption]
    H -->|No| J[Release coupon and stock]
    F -->|No| J
    C -->|No| K[Reject coupon or request repricing]
```

## Recommended integration events

| Event | Purpose |
| --- | --- |
| `PromotionCreatedIntegrationEvent` | Promotion created |
| `CouponReservedIntegrationEvent` | Coupon usage reserved |
| `CouponReservationFailedIntegrationEvent` | Coupon unavailable |
| `CouponRedeemedIntegrationEvent` | Usage finalized |
| `CouponReleasedIntegrationEvent` | Reservation released |

## Recommendation

Build one promotion engine supporting coupon-based and automatic discounts.
Flash sales can reuse the same rules with scheduling and quantity limits.

Validate and reserve the discount before payment. Save the accepted discount
and final total in the Order aggregate.
