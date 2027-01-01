using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Customer.Application.Commands;

public sealed record UpdateNotificationSettingsCommand(string UserId, string? InitialName, bool Enabled)
    : IRequest<Result<bool>>;
