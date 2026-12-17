# Checkout stock workflow

1. Order creates a Submitted order and schedules an OrderSubmittedDomainEvent in its database outbox.
2. After the configured grace period, GracePeriodManagerService publishes GracePeriodConfirmedIntegrationEvent.
3. Order handles the event with SetAwaitingValidationOrderStatusCommand and publishes OrderStatusChangedToAwaitingValidationIntegrationEvent.
4. Merchandise locks the relevant stock rows, checks all quantities, and reserves them together when sufficient.
5. Merchandise publishes OrderStockConfirmedIntegrationEvent or OrderStockRejectedIntegrationEvent through its outbox.
6. Order changes to StockConfirmed or Cancelled through the corresponding status command. Stock confirmation publishes OrderStatusChangedToStockConfirmedIntegrationEvent.

The payment processor can subscribe to the stock-confirmed status event. Its implementation is outside this workflow.

## Configuration

Order uses GracePeriod:Seconds, set to 30 by default. Both services require PostgreSQL and RabbitMQ. Apply the Order InitialOrder and Merchandise AddStockDecisionOutbox EF Core migrations before starting the services. InitialOrder creates the Order schema and assumes it does not already exist.

Stock decisions are persisted per order to prevent duplicate reservations. Merchandise requires stock_items rows for the ordered variants. The outbox polls every five seconds, so delivery can occur after the configured grace period.

Supply the Order database and broker connection strings through
`ConnectionStrings__OrderDb` and `ConnectionStrings__EventBus` environment variables
or another ASP.NET Core configuration provider.
