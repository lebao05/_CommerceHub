using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Merchandise.Application.Queries;
using Merchandise.Domain.Enums;

namespace Merchandise.Application.Commands;

public sealed record CreateProductMediaCommand(
    Guid ProductId,
    string StorageKey,
    string FileName,
    string ContentType,
    long SizeBytes,
    ProductMediaType MediaType) : IRequest<Result<ProductMediaDto>>, ITxRequest;
