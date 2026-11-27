using BuildingBlocks.Core.Domain;
using ProductCatalog.Domain.Enums;

namespace ProductCatalog.Domain.Entities;

public class Product : EntityRootBase
{
    public string Name { get; private set; }
    public string Slug { get; private set; }
    public string? Description { get; private set; }
    public Guid CategoryId { get; private set; }
    public Guid? BrandId { get; private set; }
    public IReadOnlyList<Guid> CategoryIds
    {
        get
        {
            var categoryIds = new List<Guid> { CategoryId };
            categoryIds.AddRange(_categoryLinks
                .OrderBy(link => link.Position)
                .Select(link => link.CategoryId));
            return categoryIds;
        }
    }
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

        CategoryId = ids[0];
        _categoryLinks.Clear();
        for (var position = 1; position < ids.Length; position++)
        {
            _categoryLinks.Add(ProductCategory.Create(Id, ids[position], position - 1));
        }
    }

    public void SetStatus(ProductStatus status)
    {
        Status = status;
        Updated = DateTime.UtcNow;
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

    public ProductVariant AddVariant(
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

    public void RemoveVariant(Guid variantId)
    {
        var variant = _variants.FirstOrDefault(v => v.Id == variantId);
        if (variant != null)
        {
            _variants.Remove(variant);
            Updated = DateTime.UtcNow;
        }
    }
}
