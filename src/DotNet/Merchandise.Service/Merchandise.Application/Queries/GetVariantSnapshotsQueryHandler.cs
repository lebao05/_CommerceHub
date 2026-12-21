using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Merchandise.Domain.Repositories;

namespace Merchandise.Application.Queries;

public sealed class GetVariantSnapshotsQueryHandler
    : IRequestHandler<GetVariantSnapshotsQuery, Result<IReadOnlyList<VariantSnapshotDto>>>
{
    private readonly IProductRepository _productRepository;

    public GetVariantSnapshotsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<IReadOnlyList<VariantSnapshotDto>>> Handle(
        GetVariantSnapshotsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.VariantIds.Count == 0)
        {
            return Result<IReadOnlyList<VariantSnapshotDto>>.Success(Array.Empty<VariantSnapshotDto>());
        }

        var variants = await _productRepository.GetVariantSnapshotsAsync(
            request.VariantIds,
            cancellationToken);

        IReadOnlyList<VariantSnapshotDto> snapshots = variants
            .Where(variant => variant.IsActive)
            .Select(variant => new VariantSnapshotDto(
                variant.VariantId,
                variant.ProductId,
                variant.ProductName,
                variant.UnitPrice,
                variant.IsActive,
                variant.CategoryIds,
                variant.AvailableStock,
                variant.Options))
            .ToArray();

        return Result<IReadOnlyList<VariantSnapshotDto>>.Success(snapshots);
    }
}
