using MediatR;
using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;

namespace Cart.Application.Commands;

public sealed record ClearCartCommand(Guid CustomerId) : IRequest<Result>, ITxRequest;
