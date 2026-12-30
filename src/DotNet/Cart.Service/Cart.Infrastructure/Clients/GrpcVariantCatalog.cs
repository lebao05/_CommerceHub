using Cart.Application.Abstractions;
using System.Globalization;
using Cart.Application;
using CommerceHub.Merchandise.Variants.V1;
using Grpc.Core;

namespace Cart.Infrastructure.Clients;

public sealed class GrpcVariantCatalog(VariantLookup.VariantLookupClient client) : IVariantCatalog
{
    public async Task<IReadOnlyDictionary<Guid, CatalogVariant>> GetAsync(IReadOnlyCollection<Guid> variantIds,
        CancellationToken cancellationToken = default)
    {
        if (variantIds.Count == 0) return new Dictionary<Guid, CatalogVariant>();
        var request = new GetVariantsRequest();
        request.VariantIds.AddRange(variantIds.Distinct().Select(id => id.ToString("D")));
        try
        {
            var response = await client.GetVariantsAsync(request, deadline: DateTime.UtcNow.AddSeconds(5),
                cancellationToken: cancellationToken);
            return response.Variants.Where(variant => variant.IsActive).ToDictionary(
                variant => Guid.Parse(variant.VariantId),
                variant => new CatalogVariant(Guid.Parse(variant.VariantId), Guid.Parse(variant.ProductId),
                    variant.ProductName, decimal.Parse(variant.UnitPrice, CultureInfo.InvariantCulture),
                    decimal.Parse(variant.AvailableStock, CultureInfo.InvariantCulture),
                    variant.Options.Select(option => new CatalogOption(option.Name, option.Value)).ToArray()));
        }
        catch (RpcException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new CatalogUnavailableException(exception);
        }
    }
}

