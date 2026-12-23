using MediatR;

namespace Content.Application.Commands;

public sealed record DeleteCampaignCommand(Guid Id) : IRequest<bool>;
