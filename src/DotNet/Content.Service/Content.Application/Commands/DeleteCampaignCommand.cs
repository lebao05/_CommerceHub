using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Content.Application.Commands;

public sealed record DeleteCampaignCommand(Guid Id) : IRequest<Result>;
