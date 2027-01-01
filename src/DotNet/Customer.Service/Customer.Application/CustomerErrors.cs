using BuildingBlocks.Core.Domain.Shared;

namespace Customer.Application;

public static class CustomerErrors
{
    public static readonly Error InvalidProfile = new("Customer.InvalidProfile", "The customer profile is invalid.");
    public static readonly Error InvalidAddress = new("Customer.InvalidAddress", "The address is invalid.");
    public static readonly Error AddressNotFound = new("Customer.Address.NotFound", "The address was not found.");
}
