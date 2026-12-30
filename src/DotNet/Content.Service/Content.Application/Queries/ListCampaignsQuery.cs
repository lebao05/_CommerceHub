using Content.Domain;
using MediatR;

namespace Content.Application.Queries;

public sealed record ListCampaignsQuery(bool ActiveOnly) : IRequest<IReadOnlyList<Campaign>>;
