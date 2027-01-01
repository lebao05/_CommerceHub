namespace Customer.API.Contracts;

public sealed record UpdateCustomerProfileRequest(
    string? FullName,
    string? Phone,
    string? Gender,
    DateOnly? DateOfBirth);
