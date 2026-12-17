using System.Globalization;
using CommerceHub.Contracts.Variants.V1;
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
        response.Variants.AddRange(result.Value.Select(snapshot => new VariantSnapshot
        {
            VariantId = snapshot.VariantId.ToString(),
            ProductId = snapshot.ProductId.ToString(),
            ProductName = snapshot.ProductName,
            UnitPrice = snapshot.UnitPrice.ToString(CultureInfo.InvariantCulture),
            IsActive = snapshot.IsActive
        }));

        return response;
    }
}
