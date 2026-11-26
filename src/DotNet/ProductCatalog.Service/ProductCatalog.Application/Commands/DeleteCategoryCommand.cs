using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public record DeleteCategoryCommand(Guid Id) : IRequest<Result>;
