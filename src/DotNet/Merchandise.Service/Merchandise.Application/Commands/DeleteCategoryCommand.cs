using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Merchandise.Application.Commands;

public record DeleteCategoryCommand(Guid Id) : IRequest<Result>;
