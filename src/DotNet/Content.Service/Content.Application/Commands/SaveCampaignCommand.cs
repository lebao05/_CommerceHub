using Content.Domain;
using MediatR;

namespace Content.Application.Commands;

public sealed record SaveCampaignCommand(Campaign Campaign, bool Update) : IRequest<bool>;
