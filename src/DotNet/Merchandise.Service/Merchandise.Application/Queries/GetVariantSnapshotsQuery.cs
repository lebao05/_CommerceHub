using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Merchandise.Domain.Repositories;

namespace Merchandise.Application.Queries;

/// <summary>
/// Variant snapshots for the given ids, used by the gRPC variant lookup. Inactive or unknown ids are
/// simply not returned.
/// </summary>
public sealed record GetVariantSnapshotsQuery(IReadOnlyCollection<Guid> VariantIds)
    : IRequest<Result<IReadOnlyList<VariantSnapshotDto>>>;

public sealed record VariantSnapshotDto(
    Guid VariantId,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    bool IsActive,
    Guid[] CategoryIds,
    decimal AvailableStock,
    VariantOptionRow[] Options);
