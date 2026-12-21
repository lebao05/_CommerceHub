using Merchandise.Domain.Entities;
using Merchandise.Domain.Enums;
using Xunit;

namespace Merchandise.Workflow.Tests;

public sealed class ProductVariantTests
{
    private static Product Create() => Product.Create("Shirt", "shirt", [Guid.NewGuid()]);

    [Fact]
    public void SubmissionRequiresEveryOptionToHaveValues()
    {
        var product = Create();
        var color = product.AddOption("Color");
        Assert.Throws<InvalidOperationException>(() => product.Submit(100));
        Assert.Equal(ProductStatus.Draft, product.Status);
        color.AddValue("Red", 120);
        Assert.Single(product.Submit(100));
        Assert.Equal(ProductStatus.Submitted, product.Status);
    }

    [Fact]
    public void ProductWithoutOptionsGetsOneBaseVariant()
    {
        var product = Create();
        var variant = Assert.Single(product.Submit(100));
        Assert.Empty(variant.Options);
        Assert.True(product.HasCompleteVariant(variant));
        Assert.Empty(product.GenerateMissingVariants(100));
        Assert.Equal(ProductStatus.Submitted, product.Status);

        var color = product.AddOption("Color");
        var red = color.AddValue("Red", 120);
        color.AddValue("Blue", 140);
        variant.AddOption(red.Id);
        var blue = Assert.Single(product.GenerateMissingVariants(100));
        Assert.Contains(variant, product.Variants);
        Assert.True(product.HasCompleteVariant(variant));
        Assert.True(product.HasCompleteVariant(blue));
    }

    [Fact]
    public void VariantPriceUsesLowestSelectedOptionValueAndUpdatesWhenValuePriceChanges()
    {
        var product = Create();
        var size = product.AddOption("Size");
        var small = size.AddValue("S", 100);
        var large = size.AddValue("L", 170);
        var color = product.AddOption("Color");
        var red = color.AddValue("Red", 130);
        var blue = color.AddValue("Blue", 200);
        var variants = product.Submit(999);

        Assert.Equal(100, PriceFor(variants, small.Id, red.Id));
        Assert.Equal(100, PriceFor(variants, small.Id, blue.Id));
        Assert.Equal(130, PriceFor(variants, large.Id, red.Id));
        Assert.Equal(170, PriceFor(variants, large.Id, blue.Id));

        large.UpdatePrice(90);
        Assert.Empty(product.GenerateMissingVariants(999));
        Assert.Equal(90, PriceFor(variants, large.Id, red.Id));
        Assert.Equal(90, PriceFor(variants, large.Id, blue.Id));
    }

    [Fact]
    public void SubmissionRequiresAPriceForEveryOptionValue()
    {
        var product = Create();
        product.AddOption("Color").AddValue("Red");
        Assert.Throws<InvalidOperationException>(() => product.Submit(100));
    }

    private static decimal PriceFor(IReadOnlyList<ProductVariant> variants, params Guid[] optionValueIds) =>
        Assert.Single(variants, variant =>
            variant.Options.Select(option => option.OptionValueId).ToHashSet().SetEquals(optionValueIds)).Price;

    [Fact]
    public void GeneratesCartesianProductAndOnlyMissingCombinations()
    {
        var product = Create();
        var color = product.AddOption("Color");
        color.AddValue("Red", 120);
        color.AddValue("Blue", 140);
        var size = product.AddOption("Size");
        size.AddValue("S", 100);
        size.AddValue("M", 130);
        var initial = product.Submit(100);
        Assert.Equal(4, initial.Count);
        Assert.All(initial, variant => Assert.Equal(2, variant.Options.Count));
        size.AddValue("L", 160);
        var added = product.GenerateMissingVariants(100);
        Assert.Equal(2, added.Count);
        Assert.Equal(6, product.Variants.Count);
        Assert.Empty(product.GenerateMissingVariants(100));
        Assert.All(initial, variant => Assert.Contains(variant, product.Variants));
    }

    [Fact]
    public void NewDimensionPreservesExistingVariantIds()
    {
        var product = Create();
        var color = product.AddOption("Color");
        color.AddValue("Red", 150);
        var original = Assert.Single(product.Submit(100));
        var material = product.AddOption("Material");
        var cotton = material.AddValue("Cotton", 90);
        material.AddValue("Linen", 200);
        original.AddOption(cotton.Id);
        Assert.Single(product.GenerateMissingVariants(100));
        Assert.Contains(original, product.Variants);
        Assert.All(product.Variants, variant => Assert.Equal(2, variant.Options.Count));
    }
}
