using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Merchandise.Application.Queries;

public sealed record GetBrandsQuery : IRequest<Result<List<BrandDto>>>;

public sealed record GetBrandByIdQuery(Guid Id) : IRequest<Result<BrandDto>>;
