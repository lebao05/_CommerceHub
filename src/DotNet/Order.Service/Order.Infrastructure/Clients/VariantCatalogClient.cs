using System.Globalization;
using CommerceHub.Merchandise.Variants.V1;
using Order.Application.Abstractions;

namespace Order.Infrastructure.Clients;

/// <summary>gRPC client for the Merchandise variant lookup used to snapshot checkout lines.</summary>
public sealed class VariantCatalogClient : IVariantCatalog
{
    private readonly VariantLookup.VariantLookupClient _client;

    public VariantCatalogClient(VariantLookup.VariantLookupClient client)
    {
        _client = client;
    }

    public async Task<IReadOnlyDictionary<Guid, CatalogVariant>> GetVariantsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken cancellationToken = default)
    {
        var request = new GetVariantsRequest();
        request.VariantIds.AddRange(variantIds.Select(id => id.ToString()));

        var response = await _client.GetVariantsAsync(request, cancellationToken: cancellationToken);

        return response.Variants
            .Where(variant => Guid.TryParse(variant.VariantId, out _))
            .ToDictionary(
                variant => Guid.Parse(variant.VariantId),
                variant => new CatalogVariant(
                    Guid.Parse(variant.ProductId),
                    Guid.Parse(variant.VariantId),
                    variant.ProductName,
                    decimal.Parse(variant.UnitPrice, CultureInfo.InvariantCulture),
                    variant.CategoryIds.Select(Guid.Parse).ToArray()));
    }
}
