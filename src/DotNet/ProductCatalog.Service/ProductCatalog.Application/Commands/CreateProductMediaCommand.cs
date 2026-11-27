using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Application.Queries;
using ProductCatalog.Domain.Enums;

namespace ProductCatalog.Application.Commands;

public sealed record CreateProductMediaCommand(
    Guid ProductId,
    string StorageKey,
    string FileName,
    string ContentType,
    long SizeBytes,
    ProductMediaType MediaType) : IRequest<Result<ProductMediaDto>>, ITxRequest;
