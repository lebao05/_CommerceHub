# Order Service Event Contract

**Status:** Active
**Publisher:** `Order.Service`
**Transport:** RabbitMQ via the shared event bus

Order domain events are raised by order, payment, and shipment state changes.
The Order Service maps them to integration events and publishes those events
to the shared RabbitMQ event bus. Integration-event consumers are not currently
registered in Merchandise.Service.

## Event envelope

Every integration event inherits the shared envelope:

```json
{
  "id": "event-guid",
  "creationDate": "2026-11-29T00:00:00Z"
}
```

RabbitMQ routing keys are the integration event CLR type names.

## Integration events

### `OrderStartedIntegrationEvent`

Published when an order is created in `Pending` status.

```json
{
  "orderId": "order-guid",
  "customerId": "customer-guid",
  "channel": "Web",
  "placedAt": "2026-11-29T00:00:00Z"
}
```

### `OrderStatusChangedIntegrationEvent`

Published after an order status transition. `status` is one of `Confirmed`,
`Failed`, `PartiallyShipped`, `Shipped`, `Delivered`, `Completed`, or
`Cancelled`. `items` contains the order-line snapshots (product and variant
IDs, product name, quantity, and unit price); it is included to support
downstream order processing. `cancelReason` is populated for cancellation.

```json
{
  "orderId": "order-guid",
  "customerId": "customer-guid",
  "status": "Confirmed",
  "grandTotal": 125.00,
  "items": [
    {
      "productId": "product-guid",
      "variantId": "variant-guid",
      "productName": "Example product",
      "quantity": 1,
      "unitPrice": 125.00
    }
  ],
  "cancelReason": null,
  "occurredAt": "2026-11-29T00:00:00Z"
}
```

### `PaymentStatusChangedIntegrationEvent`

Published when a payment is created or its status changes. `status` is one of
`Pending`, `Authorized`, `Captured`, `Failed`, `Void`, or `Refunded`.

The payload contains `paymentId`, `orderId`, `provider`, `status`, `amount`,
`currency`, optional `providerChargeId` and `failureReason`, and `occurredAt`.
Sensitive payment credentials are not included.

### `ShipmentStatusChangedIntegrationEvent`

Published when a shipment is created or its status changes. `status` is one of
`Pending`, `Picking`, `Packed`, `Shipped`, `InTransit`, `Delivered`, `Failed`,
or `Returned`.

The payload contains `shipmentId`, `orderId`, `status`, optional `carrier`,
`shippedAt`, and `deliveredAt`, plus `shippingFee` and `occurredAt`.

## RabbitMQ configuration

Both `Order.API` and `Merchandise.API` register the shared RabbitMQ event bus.
Their local defaults use `amqp://guest:guest@localhost:5672`; override
`ConnectionStrings__EventBus` and `EventBus__SubscriptionClientName` for each
deployed environment. Queue names are distinct per service.

Merchandise currently connects to the bus but does not bind or consume order
integration events.
