namespace Order.Application.Orders.Commands;

/// <summary>The shipping destination as the client supplies it; stored as a snapshot on the order.</summary>
public sealed record OrderAddressRequest(
    string RecipientName,
    string Street,
    string City,
    string Country,
    string? Phone = null,
    string? Ward = null,
    string? District = null,
    string? PostalCode = null);
