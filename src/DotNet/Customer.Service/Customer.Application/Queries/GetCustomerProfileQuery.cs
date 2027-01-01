using BuildingBlocks.Core.Domain.Shared;
using Customer.Domain;
using MediatR;

namespace Customer.Application.Queries;

public sealed record GetCustomerProfileQuery(string UserId, string? InitialName) : IRequest<Result<CustomerProfile>>;
