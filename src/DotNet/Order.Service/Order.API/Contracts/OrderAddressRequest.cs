namespace Order.API.Contracts;

public sealed record OrderAddressRequest(
    string RecipientName,
    string Street,
    string City,
    string Country,
    string? Phone = null,
    string? Ward = null,
    string? District = null,
    string? PostalCode = null);
