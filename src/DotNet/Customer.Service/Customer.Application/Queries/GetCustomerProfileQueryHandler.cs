using BuildingBlocks.Core.Repositories;
using BuildingBlocks.Core.Domain.Shared;
using Customer.Application.Abstractions;
using Customer.Domain;
using MediatR;

namespace Customer.Application.Queries;

public sealed class GetCustomerProfileQueryHandler(ICustomerRepository customers, IUnitOfWork unitOfWork)
    : IRequestHandler<GetCustomerProfileQuery, Result<CustomerProfile>>
{
    public async Task<Result<CustomerProfile>> Handle(GetCustomerProfileQuery request, CancellationToken token)
    {
        var profile = await customers.GetOrCreateProfileAsync(request.UserId, request.InitialName, token);
        await unitOfWork.SaveChangesAsync(token);
        return Result<CustomerProfile>.Success(profile);
    }
}
