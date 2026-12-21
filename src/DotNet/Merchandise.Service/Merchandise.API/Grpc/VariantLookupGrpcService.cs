using System.Globalization;
using CommerceHub.Merchandise.Variants.V1;
using Grpc.Core;
using MediatR;
using Merchandise.Application.Queries;

namespace Merchandise.API.Grpc;

/// <summary>
/// Serves variant snapshots (product name, unit price) to other services over gRPC. It only
/// delegates to the mediator, so the catalog rules stay in the Application layer.
/// </summary>
public sealed class VariantLookupGrpcService : VariantLookup.VariantLookupBase
{
    private readonly ISender _sender;

    public VariantLookupGrpcService(ISender sender)
    {
        _sender = sender;
    }

    public override async Task<GetVariantsResponse> GetVariants(
        GetVariantsRequest request,
        ServerCallContext context)
    {
        if (request.VariantIds.Count > 1000)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "At most 1000 variant IDs are allowed."));
        var ids = request.VariantIds
            .Select(id => Guid.TryParse(id, out var parsed) ? parsed : Guid.Empty)
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToArray();

        var result = await _sender.Send(new GetVariantSnapshotsQuery(ids), context.CancellationToken);

        if (result.IsFailure)
        {
            throw new RpcException(new Status(
                StatusCode.InvalidArgument,
                result.FirstError.Message));
        }

        var response = new GetVariantsResponse();
        foreach (var snapshot in result.Value)
        {
            var variant = new VariantSnapshot
            {
            VariantId = snapshot.VariantId.ToString(),
            ProductId = snapshot.ProductId.ToString(),
            ProductName = snapshot.ProductName,
            UnitPrice = snapshot.UnitPrice.ToString(CultureInfo.InvariantCulture),
            AvailableStock = snapshot.AvailableStock.ToString(CultureInfo.InvariantCulture),
            IsActive = snapshot.IsActive
            };
            variant.CategoryIds.AddRange(snapshot.CategoryIds.Select(id => id.ToString()));
            variant.Options.AddRange(snapshot.Options.Select(option => new VariantOption
            {
                Name = option.Name,
                Value = option.Value
            }));
            response.Variants.Add(variant);
        }

        return response;
    }
}
