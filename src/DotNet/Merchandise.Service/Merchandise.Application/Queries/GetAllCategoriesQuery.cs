using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Merchandise.Application.Queries;

public record GetAllCategoriesQuery : IRequest<Result<List<CategoryDto>>>;
