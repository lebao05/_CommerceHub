using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Customer.Application.Queries;

public sealed record GetNotificationSettingsQuery(string UserId, string? InitialName) : IRequest<Result<bool>>;
