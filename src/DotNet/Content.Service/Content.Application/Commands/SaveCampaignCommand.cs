using Content.Domain;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Content.Application.Commands;

public sealed record SaveCampaignCommand(Campaign Campaign, bool Update) : IRequest<Result>;
