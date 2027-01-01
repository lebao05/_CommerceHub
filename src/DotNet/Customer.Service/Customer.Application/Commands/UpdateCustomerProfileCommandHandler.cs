using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;
using Customer.Application.Abstractions;
using Customer.Domain;
using MediatR;

namespace Customer.Application.Commands;

public sealed class UpdateCustomerProfileCommandHandler(ICustomerRepository customers, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCustomerProfileCommand, Result<CustomerProfile>>
{
    public async Task<Result<CustomerProfile>> Handle(UpdateCustomerProfileCommand request, CancellationToken token)
    {
        var candidate = new CustomerProfile(request.UserId, request.InitialName);
        candidate.Update(request.FullName?.Trim() ?? string.Empty, request.Phone,
            request.Gender, request.DateOfBirth);
        if (!candidate.IsValid())
            return Result<CustomerProfile>.Failure(CustomerErrors.InvalidProfile);

        var profile = await customers.UpdateProfileAsync(candidate, token);
        await unitOfWork.SaveChangesAsync(token);
        return Result<CustomerProfile>.Success(profile);
    }
}
