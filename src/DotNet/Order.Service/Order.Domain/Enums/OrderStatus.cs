namespace Order.Domain.Enums;

/// <summary>
/// Order lifecycle state machine (order-service-database.md §4.1).
/// Stored as varchar(24) in the orders.order_status column.
/// </summary>
public enum OrderStatus
{
    Pending = 0,
    Submitted = 1,
    AwaitingValidation = 2,
    StockConfirmed = 3,
    Confirmed = 4,
    PartiallyShipped = 5,
    Shipped = 6,
    Delivered = 7,
    Completed = 8,
    Failed = 9,
    Cancelled = 10,
    AwaitingPayment = 11
}
