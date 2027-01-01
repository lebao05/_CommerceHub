using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Customer.Application.Commands;

public sealed record SetDefaultAddressCommand(string UserId, Guid Id) : IRequest<Result>;
