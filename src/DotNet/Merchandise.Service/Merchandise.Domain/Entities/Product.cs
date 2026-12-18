using BuildingBlocks.Core.Domain;
using Merchandise.Domain.Enums;

namespace Merchandise.Domain.Entities;

public class Product : EntityRootBase
{
    public string Name { get; private set; }
    public string Slug { get; private set; }
    public string? Description { get; private set; }
    public Guid? BrandId { get; private set; }
    public IReadOnlyList<Guid> CategoryIds => _categoryLinks
        .OrderBy(link => link.Position)
        .Select(link => link.CategoryId)
        .ToArray();
    public ProductStatus Status { get; private set; }
    public bool IsFeatured { get; private set; }
    public decimal Rating { get; private set; }
    public int ReviewCount { get; private set; }

    private readonly List<ProductCategory> _categoryLinks = new();
    public IReadOnlyCollection<ProductCategory> CategoryLinks => _categoryLinks.AsReadOnly();

    private readonly List<ProductOption> _options = new();
    public IReadOnlyCollection<ProductOption> Options => _options.AsReadOnly();

    private readonly List<ProductVariant> _variants = new();
    public IReadOnlyCollection<ProductVariant> Variants => _variants.AsReadOnly();

    private readonly List<ProductMedia> _media = new();
    public IReadOnlyCollection<ProductMedia> Media => _media.AsReadOnly();

    private Product() { }

    public static Product Create(
        string name,
        string slug,
        IEnumerable<Guid> categoryIds,
        string? description = null,
        Guid? brandId = null)
    {
        var product = new Product
        {
            Name = name,
            Slug = slug,
            Description = description,
            BrandId = brandId,
            Status = ProductStatus.Draft,
            IsFeatured = false,
            Rating = 0,
            ReviewCount = 0
        };
        product.ReplaceCategoryLinks(categoryIds);
        return product;
    }

    public void UpdateBasicInfo(string name, string slug, string? description)
    {
        Name = name;
        Slug = slug;
        Description = description;
        Updated = DateTime.UtcNow;
    }

    public void SetCategories(IEnumerable<Guid> categoryIds)
    {
        ReplaceCategoryLinks(categoryIds);
        Updated = DateTime.UtcNow;
    }

    public void SetBrand(Guid? brandId)
    {
        BrandId = brandId;
        Updated = DateTime.UtcNow;
    }

    private void ReplaceCategoryLinks(IEnumerable<Guid> categoryIds)
    {
        ArgumentNullException.ThrowIfNull(categoryIds);

        var ids = categoryIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            throw new ArgumentException("A product must belong to at least one category.", nameof(categoryIds));
        }

        _categoryLinks.Clear();
        for (var position = 0; position < ids.Length; position++)
        {
            _categoryLinks.Add(ProductCategory.Create(Id, ids[position], position));
        }
    }

    public bool RequiresGeneratedVariants => Status is ProductStatus.Submitted or ProductStatus.Active or ProductStatus.Inactive;

    public IReadOnlyList<ProductVariant> Submit(decimal price)
    {
        if (Status != ProductStatus.Draft || price <= 0)
            throw new InvalidOperationException("Only a draft with a positive price can be submitted.");
        if (_options.SelectMany(option => option.Values).Any(value => !value.Price.HasValue))
            throw new InvalidOperationException("Every option value requires a price before submission.");
        var created = GenerateVariants(price);
        Status = ProductStatus.Submitted;
        Updated = DateTime.UtcNow;
        return created;
    }

    public IReadOnlyList<ProductVariant> GenerateMissingVariants(decimal price)
    {
        if (!RequiresGeneratedVariants) throw new InvalidOperationException("The product has not been submitted.");
        return GenerateVariants(price);
    }

    private IReadOnlyList<ProductVariant> GenerateVariants(decimal price)
    {
        var needsFallbackPrice = _options.Count == 0 ||
            _options.SelectMany(option => option.Values).Any(value => !value.Price.HasValue);
        if ((needsFallbackPrice && price <= 0) || _options.Any(option => option.Values.Count == 0))
            throw new InvalidOperationException("Price must be positive and every option must have a value.");
        long count = 1;
        foreach (var option in _options)
        {
            if (count > int.MaxValue / option.Values.Count)
                throw new InvalidOperationException("The variant combination count exceeds the supported collection size.");
            count *= option.Values.Count;
        }

        var optionValues = _options.Select(o => o.Values.Select(v => v.Id).ToArray()).ToArray();
        var knownValues = optionValues.SelectMany(values => values).ToHashSet();
        var optionValuePrices = _options.SelectMany(option => option.Values)
            .ToDictionary(value => value.Id, value => value.Price);
        var existing = new HashSet<string>(StringComparer.Ordinal);
        foreach (var variant in _variants)
        {
            var ids = variant.Options.Select(link => link.OptionValueId).ToHashSet();
            if (ids.Count != _options.Count || ids.Any(id => !knownValues.Contains(id)) ||
                optionValues.Any(values => values.Count(ids.Contains) != 1) || !existing.Add(Key(ids)))
                throw new InvalidOperationException("Existing variants must have exactly one value for every option.");
        }

        var created = new List<ProductVariant>();
        void Visit(int index, List<Guid> values)
        {
            if (index < optionValues.Length)
            {
                foreach (var id in optionValues[index])
                {
                    values.Add(id);
                    Visit(index + 1, values);
                    values.RemoveAt(values.Count - 1);
                }
                return;
            }
            if (!existing.Add(Key(values))) return;
            var selectedPrices = values.Select(id => optionValuePrices[id]).ToArray();
            var variantPrice = selectedPrices.Length == 0
                ? price
                : selectedPrices.All(value => value.HasValue)
                    ? selectedPrices.Min(value => value!.Value)
                    : price;
            var variant = AddVariant(variantPrice, displayOrder: _variants.Count);
            foreach (var id in values) variant.AddOption(id);
            created.Add(variant);
        }
        foreach (var variant in _variants)
        {
            var selectedPrices = variant.Options.Select(link => optionValuePrices[link.OptionValueId]).ToArray();
            if (selectedPrices.Length > 0 && selectedPrices.All(value => value.HasValue))
                variant.UpdatePrice(selectedPrices.Min(value => value!.Value), variant.CompareAtPrice);
        }
        Visit(0, new List<Guid>());
        return created;
    }

    private static string Key(IEnumerable<Guid> values) => string.Join(",", values.OrderBy(id => id));

    public bool HasCompleteVariant(ProductVariant variant)
    {
        var ids = variant.Options.Select(link => link.OptionValueId).ToHashSet();
        return variant.Options.Count == ids.Count && ids.Count == _options.Count &&
            _options.All(option => option.Values.Count(value => ids.Contains(value.Id)) == 1);
    }

    public void SetFeatured(bool isFeatured)
    {
        IsFeatured = isFeatured;
        Updated = DateTime.UtcNow;
    }

    public void UpdateRating(decimal rating, int reviewCount)
    {
        Rating = rating;
        ReviewCount = reviewCount;
        Updated = DateTime.UtcNow;
    }

    public ProductOption AddOption(string name)
    {
        var option = ProductOption.Create(Id, name);
        _options.Add(option);
        Updated = DateTime.UtcNow;
        return option;
    }

    public void RemoveOption(Guid optionId)
    {
        var option = _options.FirstOrDefault(o => o.Id == optionId);
        if (option != null)
        {
            _options.Remove(option);
            Updated = DateTime.UtcNow;
        }
    }

    private ProductVariant AddVariant(
        decimal price,
        decimal? compareAtPrice = null,
        bool isActive = true,
        int displayOrder = 0)
    {
        var variant = ProductVariant.Create(
            Id,
            price,
            compareAtPrice,
            isActive,
            displayOrder);
        _variants.Add(variant);
        Updated = DateTime.UtcNow;
        return variant;
    }

    public ProductMedia AddMedia(
        string storageKey,
        string fileName,
        string contentType,
        long sizeBytes,
        ProductMediaType mediaType)
    {
        var displayOrder = _media.Count == 0
            ? 0
            : _media.Max(media => media.DisplayOrder) + 1;
        var media = ProductMedia.Create(
            Id,
            storageKey,
            fileName,
            contentType,
            sizeBytes,
            mediaType,
            displayOrder);

        _media.Add(media);
        Updated = DateTime.UtcNow;
        return media;
    }

}
