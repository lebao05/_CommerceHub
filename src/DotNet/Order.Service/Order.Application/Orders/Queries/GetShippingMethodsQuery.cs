using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Order.Application.Orders.Queries;

/// <summary>Available shipping methods, optionally priced for a destination address.</summary>
public sealed record GetShippingMethodsQuery(Guid? AddressId = null)
    : IRequest<Result<IReadOnlyList<ShippingMethodDto>>>;
