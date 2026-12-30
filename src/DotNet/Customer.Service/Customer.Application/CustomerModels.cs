namespace Customer.Application;

public sealed record UpdateCustomerProfileRequest(
    string? FullName,
    string? Phone,
    string? Gender,
    DateOnly? DateOfBirth);

public sealed record SaveCustomerAddressRequest(
    string Label,
    string RecipientName,
    string Phone,
    string Street,
    string City,
    string? Province,
    bool IsDefault);
