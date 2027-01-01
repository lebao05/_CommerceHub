namespace Customer.API.Contracts;

public sealed record SaveCustomerAddressRequest(
    string Label,
    string RecipientName,
    string Phone,
    string Street,
    string City,
    string? Province,
    bool IsDefault);
