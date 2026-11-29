using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Merchandise.Application.Queries;

public sealed record GetProductsQuery : IRequest<Result<List<ProductDto>>>;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductDto>>;
