using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace ProductCatalog.Application.Commands;

public sealed record CreateBrandCommand(string Name, string? Description) : IRequest<Result<Guid>>;
