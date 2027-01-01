using BuildingBlocks.Core.Domain.Shared;
using Customer.Domain;
using MediatR;

namespace Customer.Application.Commands;

public sealed record SaveCustomerAddressCommand(string UserId, string? InitialName, Guid? Id, string Label,
    string RecipientName, string Phone, string Street, string City, string? Province, bool IsDefault)
    : IRequest<Result<CustomerAddress>>;
