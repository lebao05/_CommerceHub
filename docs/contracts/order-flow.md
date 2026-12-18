# Order Flow Contract

## Scope

This document describes the order workflow for the CommerceHub repository. It
is based on the implemented Order aggregate and the system design in:

- [Order database design](../design/order-service-database.md)
- [Order use cases](../use-cases/06-order-service-usecases.md)
- [Event flow diagrams](../use-cases/EVENT-FLOW-DIAGRAMS.md)

This is a contract for the Order bounded context, not a description of e-commerce
services that are not present in this repository.

## Implementation status

The repository contains a partial implementation:

| Area | Status |
| --- | --- |
| Order, item, payment, shipment aggregates | Implemented in the Domain project |
| Domain event types | Implemented |
| Integration event records | Implemented |
| Domain-to-integration event mapping | Implemented |
| RabbitMQ event bus registration | Implemented at API startup |
| Database persistence for Order | Not implemented in the visible Order infrastructure |
| Order HTTP endpoints | Not implemented; the API only exposes the scaffolded `/weatherforecast` endpoint |
| Checkout UI | The React checkout page is a placeholder |
| Cart Service | Designed, but no implementation |
| Inventory reservation consumer | Not implemented in the visible repository |
| Payment workflow consumer | Not implemented in the visible repository |
| Shipping workflow consumer | Not implemented in the visible repository |

The flow below separates implemented behavior from the intended cross-service
saga, so future implementation work can be consistent with the existing domain
model.

## Aggregate ownership

The [Order aggregate](../../src/DotNet/Order.Service/Order.Domain/Entities/Order.cs)
is the aggregate root for one commercial transaction. It owns:

- Customer reference
- Shipping address snapshot
- Order channel
- Order items and price snapshots
- Subtotal, shipping fee, and grand total
- Order status
- Cancellation information
- One payment
- One or more shipments
- Idempotency key

The [Address value object](../../src/DotNet/Order.Service/Order.Domain/ValueObjects/Address.cs)
is embedded on the order rather than stored in a separate Order Service table.

The aggregate intentionally does not own:

- Product catalog data
- Current inventory availability
- Customer identity or credentials
- Cart state
- Payment-provider secrets or transactions
- Shipment carrier integration state

These references are owned by their respective services and referenced by IDs.

## Order creation

The intended checkout request is:

```http
POST /orders
Content-Type: application/json
```

The request contract should contain the data needed to create the snapshot:

```json
{
  "shippingAddressId": "GUID",
  "billingAddressId": "GUID",
  "shippingMethodId": "GUID",
  "paymentMethod": "vnpay",
  "couponCode": "OPTIONAL",
  "notes": "OPTIONAL",
  "idempotencyKey": "CLIENT-GENERATED-GUID"
}
```

The React [order service](../../src/React/UserWeb/src/services/order.service.ts)
currently sends this shape. Billing address and coupon fields are not yet
represented by the Order domain aggregate and must not be added as fields owned
by Order unless the database design and aggregate are updated deliberately.
For an MVP, `shippingAddressId`, `shippingMethodId`, `paymentMethod`, `notes`,
and `idempotencyKey` are the relevant checkout inputs.

Before creating an order, the API must:

1. Authenticate the customer.
2. Read and validate the customer's current cart.
3. Validate that the cart is not empty.
4. Resolve variant IDs and capture product names and unit prices as snapshots.
5. Validate quantities and totals.
6. Resolve the shipping address and shipping fee.
7. Validate the payment provider and method.
8. Enforce `IdempotencyKey` uniqueness.
9. Create the aggregate with status `Pending`.

The current domain factory
[Order.Create](../../src/DotNet/Order.Service/Order.Domain/Entities/Order.cs)
requires:

- `CustomerId`
- A complete `Address`
- An `OrderChannel`
- Optional customer phone
- Optional idempotency key
- Optional notes
- Optional shipping fee

It creates the order with `Subtotal = 0`, `GrandTotal = ShippingFee`, and
raises `OrderStartedDomainEvent`.

Each line must be added with
`Order.AddItem(productId, variantId, productName, quantity, unitPrice)`.
The aggregate recalculates subtotal and grand total and rejects non-positive
quantities.

## Order status state machine

The implemented [OrderStatus](../../src/DotNet/Order.Service/Order.Domain/Enums/OrderStatus.cs)
values are:

| Value | Meaning |
| --- | --- |
| `Pending` | Order created; payment/reservation saga is in progress |
| `Confirmed` | Payment authorized and stock reserved |
| `PartiallyShipped` | Some shipment parcels have left |
| `Shipped` | All shipment parcels have left |
| `Delivered` | All shipment parcels have been delivered |
| `Completed` | Return window closed |
| `Failed` | Payment or reservation failed |
| `Cancelled` | Order cancelled explicitly or through compensation |

The implemented transitions are:

```text
Pending
  ├─► Confirmed
  ├─► Failed
  └─► Cancelled

Confirmed
  ├─► PartiallyShipped
  ├─► Shipped
  └─► Cancelled

PartiallyShipped ─► Shipped
Shipped           ─► Delivered
Delivered         ─► Completed
```

No other transition is allowed. `PartiallyShipped` is supported for an order
that has one or more shipments; the Aggregate's `MarkShipped()` method remains
the transition for an order whose remaining items are all shipped.

Customer or administrator cancellation is allowed only while an order is
`Pending` or `Confirmed`. Cancellation from `Failed` or shipped/delivered states
is not an implemented aggregate transition.

## Payment state machine

[PaymentStatus](../../src/DotNet/Order.Service/Order.Domain/Enums/PaymentStatus.cs)
supports:

```text
Pending
  ├─► Authorized
  │     ├─► Captured
  │     │     └─► Refunded
  │     └─► Void
  └─► Failed
        └─► Void
```

Supported providers are `Vnpay`, `Momo`, and `BankTransfer`.
Payment rows are one-payment-per-order in the database design. If a retry
creates a new payment row, the current implementation contract requires the
previous row to move to `Void` and the new row to retain a distinct provider
charge idempotency key.

## Shipment state machine

[ShipmentStatus](../../src/DotNet/Order.Service/Order.Domain/Enums/ShipmentStatus.cs)
supports:

```text
Pending ─► Picking ─► Packed ─► Shipped ─► InTransit ─► Delivered
  └─► Failed ─► Returned
```

An order may contain multiple shipments. A shipment does not determine the
order's state until an inbound Shipping event causes the Order aggregate to
update it.

## Domain events

Domain events are local facts raised by aggregate entities. The implemented
event types are in
[OrderDomainEvents.cs](../../src/DotNet/Order.Service/Order.Domain/Events/OrderDomainEvents.cs).

### `OrderStartedDomainEvent`

Raised when `Order.Create` creates an aggregate.

Payload:

- `OrderId`
- `CustomerId`
- `Channel`
- `PlacedAt`

### `OrderStatusChangedDomainEvent`

Raised whenever the order status changes.

Payload:

- `OrderId`
- `CustomerId`
- `Status`
- `GrandTotal`
- `Items`
- `CancelReason`
- `OccurredAt`

Each item snapshot contains:

- `ProductId`
- `VariantId`
- `ProductName`
- `Quantity`
- `UnitPrice`

### `PaymentStatusChangedDomainEvent`

Raised when a payment is created or changes state.

Payload:

- `PaymentId`
- `OrderId`
- `Provider`
- `Status`
- `Amount`
- `Currency`
- `ProviderChargeId`
- `FailureReason`
- `OccurredAt`

### `ShipmentStatusChangedDomainEvent`

Raised when a shipment is created or changes state.

Payload:

- `ShipmentId`
- `OrderId`
- `Status`
- `Carrier`
- `ShippedAt`
- `DeliveredAt`
- `ShippingFee`
- `OccurredAt`

## Integration events

[OrderIntegrationEvents.cs](../../src/DotNet/Order.Service/Order.Application/IntegrationEvents/OrderIntegrationEvents.cs)
defines the public integration event records.

The
[domain event integration handler](../../src/DotNet/Order.Service/Order.Infrastructure/Eventing/OrderDomainEventIntegrationHandler.cs)
maps domain events to integration events and publishes through `IEventBus`:

| Domain event | Integration event |
| --- | --- |
| `OrderStartedDomainEvent` | `OrderStartedIntegrationEvent` |
| `OrderStatusChangedDomainEvent` | `OrderStatusChangedIntegrationEvent` |
| `PaymentStatusChangedDomainEvent` | `PaymentStatusChangedIntegrationEvent` |
| `ShipmentStatusChangedDomainEvent` | `ShipmentStatusChangedIntegrationEvent` |

Integration events use string values for enum names and `IReadOnlyList` item
snapshots. Producers and consumers must treat status values as versioned
strings and must not depend on numeric enum values.

## Cross-service checkout saga

The target flow follows the database design and architecture overview:

```text
Customer
  │ POST /orders
  ▼
Order Service
  │ create Pending order
  │ write order and outbox atomically
  │ publish OrderStarted / OrderPlaced
  ▼
Merchandise Inventory Module
  │ reserve variant quantities
  │ publish InventoryReserved or InventoryReservationFailed
  ▼
Payment Service
  │ authorize/capture payment
  │ publish PaymentAuthorized or PaymentFailed
  ▼
Order Service
  ├─ success: Pending ─► Confirmed
  │            trigger shipment creation
  └─ failure: Pending ─► Failed or Cancelled
               release any inventory reservation
  ▼
Shipping Service
  │ publish shipment and carrier events
  ▼
Order Service
  Confirmed ─► PartiallyShipped ─► Shipped ─► Delivered
  Delivered ─► Completed
```

The repository does not yet implement the inbound event handlers or persistence
needed to execute this saga. `Merchandise.Service` is the inventory owner; it
must not be a separate inventory host in the current architecture.

The intended compensation rules are:

- Inventory reservation failure: move the order to `Failed` or `Cancelled`,
  record the reason, publish an order status event, and notify the customer.
- Payment failure after reservation: move the order to `Failed`, publish the
  failure, and instruct Merchandise to release the reservation.
- Explicit cancellation while `Pending` or `Confirmed`: publish cancellation,
  and release stock if an active reservation exists.
- Duplicate inbound events: skip processing after checking the EventId in
  `processed_messages`.
- Duplicate checkout requests: return the original order when the same
  `idempotency_key` is submitted again.

## Event delivery guarantees

Order state changes and integration events must share the same database
transaction through the outbox pattern:

```text
Aggregate state change
  │
  ▼
AddDomainEvent
  │
  ▼
Save aggregate and domain entities
  │
  ▼
Save outbox message
  │
  ▼
Commit transaction
  │
  ▼
Outbox publisher publishes event
```

The broker publish must not occur directly before the database commit.
Consumers must be idempotent because broker retries and at-least-once delivery
can produce duplicates.

Outbox and processed-message behavior must follow the database design:

- Every service stores its integration events in an outbox.
- `processed_messages.event_id` prevents duplicate side effects.
- Consumers validate correlation and status before making transitions.
- Consumers reject stale or invalid transitions rather than overwriting newer
  state.

## Expected HTTP contract

The intended public endpoints, also reflected by the React order client, are:

| Method | Endpoint | Purpose |
| --- | --- | --- |
| `POST` | `/orders` | Create order |
| `GET` | `/orders` | List current customer's orders |
| `GET` | `/orders/{orderId}` | Get order detail |
| `POST` | `/orders/{orderId}/cancel` | Cancel a Pending or Confirmed order |
| `GET` | `/orders/{orderId}/track` | Get tracking history |
| `GET` | `/orders/shipping-methods` | List shipping methods |
| `POST` | `/orders/calculate` | Calculate total |

These endpoints must be protected by the API Gateway and customer
authentication. A customer can read or cancel only orders owned by that
customer; administrator and seller permissions are subject to gateway policy.

## Frontend contract

The React [Order interface](../../src/React/UserWeb/src/types/index.ts) currently
uses a simplified status union including `processing`. The source of truth for
the backend is the [OrderStatus enum](../../src/DotNet/Order.Service/Order.Domain/Enums/OrderStatus.cs).

Frontend status mappings should be:

| Backend | UI |
| --- | --- |
| `Pending` | `pending` |
| `Confirmed` | `confirmed` |
| `PartiallyShipped` | `shipped` or a dedicated partial-shipped state |
| `Shipped` | `shipped` |
| `Delivered` | `delivered` |
| `Completed` | `delivered` or `completed` after UI support |
| `Failed` | `failed` after UI support |
| `Cancelled` | `cancelled` |

The UI must not assume a `processing` value until the backend and API response
types explicitly add a corresponding status.
