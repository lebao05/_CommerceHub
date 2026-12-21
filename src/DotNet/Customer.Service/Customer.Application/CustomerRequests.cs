using Customer.Domain;
using MediatR;

namespace Customer.Application;

public sealed record GetCustomerProfileQuery(string UserId, string? InitialName) : IRequest<CustomerProfile>;
public sealed record UpdateCustomerProfileCommand(string UserId, string? InitialName, UpdateCustomerProfileRequest Profile) : IRequest<CustomerProfile>;
public sealed record ListCustomerAddressesQuery(string UserId) : IRequest<IReadOnlyList<CustomerAddress>>;
public sealed record SaveCustomerAddressCommand(string UserId, string? InitialName, Guid? Id, SaveCustomerAddressRequest Address) : IRequest<CustomerAddress?>;
public sealed record SetDefaultAddressCommand(string UserId, Guid Id) : IRequest<bool>;
public sealed record DeleteCustomerAddressCommand(string UserId, Guid Id) : IRequest<bool>;
public sealed record GetNotificationSettingsQuery(string UserId, string? InitialName) : IRequest<CustomerNotificationSettings>;
public sealed record UpdateNotificationSettingsCommand(string UserId, string? InitialName, bool Enabled) : IRequest<CustomerNotificationSettings>;

public sealed class CustomerRequestHandler(ICustomerRepository customers) :
    IRequestHandler<GetCustomerProfileQuery, CustomerProfile>,
    IRequestHandler<UpdateCustomerProfileCommand, CustomerProfile>,
    IRequestHandler<ListCustomerAddressesQuery, IReadOnlyList<CustomerAddress>>,
    IRequestHandler<SaveCustomerAddressCommand, CustomerAddress?>,
    IRequestHandler<SetDefaultAddressCommand, bool>,
    IRequestHandler<DeleteCustomerAddressCommand, bool>,
    IRequestHandler<GetNotificationSettingsQuery, CustomerNotificationSettings>,
    IRequestHandler<UpdateNotificationSettingsCommand, CustomerNotificationSettings>
{
    public Task<CustomerProfile> Handle(GetCustomerProfileQuery request, CancellationToken token) => customers.GetProfileAsync(request.UserId, request.InitialName, token);
    public Task<CustomerProfile> Handle(UpdateCustomerProfileCommand request, CancellationToken token) => customers.UpdateProfileAsync(request.UserId, request.InitialName,
        new CustomerProfileData(request.Profile.FullName?.Trim() ?? "", request.Profile.Phone, request.Profile.Gender, request.Profile.DateOfBirth), token);
    public Task<IReadOnlyList<CustomerAddress>> Handle(ListCustomerAddressesQuery request, CancellationToken token) => customers.ListAddressesAsync(request.UserId, token);
    public Task<CustomerAddress?> Handle(SaveCustomerAddressCommand request, CancellationToken token) => customers.SaveAddressAsync(request.UserId, request.InitialName, request.Id,
        new CustomerAddressData(request.Address.Label, request.Address.RecipientName, request.Address.Phone, request.Address.Street,
            request.Address.City, request.Address.Province, request.Address.IsDefault), token);
    public Task<bool> Handle(SetDefaultAddressCommand request, CancellationToken token) => customers.SetDefaultAddressAsync(request.UserId, request.Id, token);
    public Task<bool> Handle(DeleteCustomerAddressCommand request, CancellationToken token) => customers.DeleteAddressAsync(request.UserId, request.Id, token);
    public Task<CustomerNotificationSettings> Handle(GetNotificationSettingsQuery request, CancellationToken token) => customers.GetNotificationSettingsAsync(request.UserId, request.InitialName, token);
    public Task<CustomerNotificationSettings> Handle(UpdateNotificationSettingsCommand request, CancellationToken token) => customers.UpdateNotificationSettingsAsync(request.UserId, request.InitialName, request.Enabled, token);
}
