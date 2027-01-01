using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;
using Customer.Application.Abstractions;
using Customer.Domain;
using MediatR;

namespace Customer.Application.Commands;

public sealed class SaveCustomerAddressCommandHandler(ICustomerRepository customers, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCustomerAddressCommand, Result<CustomerAddress>>
{
    public async Task<Result<CustomerAddress>> Handle(SaveCustomerAddressCommand request, CancellationToken token)
    {
        var candidate = new CustomerAddress(request.Id ?? Guid.NewGuid(), request.UserId, request.Label,
            request.RecipientName, request.Phone, request.Street, request.City, request.Province, request.IsDefault);
        if (!candidate.IsValid())
            return Result<CustomerAddress>.Failure(CustomerErrors.InvalidAddress);

        var address = await customers.SaveAddressAsync(candidate, request.Id is null, request.InitialName, token);
        if (address is null) return Result<CustomerAddress>.Failure(CustomerErrors.AddressNotFound);
        await unitOfWork.SaveChangesAsync(token);
        return Result<CustomerAddress>.Success(address);
    }
}
