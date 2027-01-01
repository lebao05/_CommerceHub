using BuildingBlocks.Core.Domain.Shared;
using Customer.Domain;
using MediatR;

namespace Customer.Application.Commands;

public sealed record UpdateCustomerProfileCommand(string UserId, string? InitialName, string? FullName,
    string? Phone, string? Gender, DateOnly? DateOfBirth) : IRequest<Result<CustomerProfile>>;
