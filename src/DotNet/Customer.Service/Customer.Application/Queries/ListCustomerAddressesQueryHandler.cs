using BuildingBlocks.Core.Domain.Shared;
using Customer.Application.Abstractions;
using Customer.Domain;
using MediatR;

namespace Customer.Application.Queries;

public sealed class ListCustomerAddressesQueryHandler(ICustomerRepository customers)
    : IRequestHandler<ListCustomerAddressesQuery, Result<IReadOnlyList<CustomerAddress>>>
{
    public async Task<Result<IReadOnlyList<CustomerAddress>>> Handle(ListCustomerAddressesQuery request, CancellationToken token) =>
        Result<IReadOnlyList<CustomerAddress>>.Success(await customers.ListAddressesAsync(request.UserId, token));
}
