using BuildingBlocks.Core.Domain.Shared;
using Customer.Domain;
using MediatR;

namespace Customer.Application.Queries;

public sealed record ListCustomerAddressesQuery(string UserId) : IRequest<Result<IReadOnlyList<CustomerAddress>>>;
