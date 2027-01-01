using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;
using Customer.Application.Abstractions;
using MediatR;

namespace Customer.Application.Commands;

public sealed class DeleteCustomerAddressCommandHandler(ICustomerRepository customers, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCustomerAddressCommand, Result>
{
    public async Task<Result> Handle(DeleteCustomerAddressCommand request, CancellationToken token)
    {
        if (!await customers.DeleteAddressAsync(request.UserId, request.Id, token))
            return Result.Failure(CustomerErrors.AddressNotFound);
        await unitOfWork.SaveChangesAsync(token);
        return Result.Success();
    }
}
