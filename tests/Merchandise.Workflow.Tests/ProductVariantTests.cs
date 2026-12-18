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
        color.AddValue("Red");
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
        var red = color.AddValue("Red");
        color.AddValue("Blue");
        variant.AddOption(red.Id);
        var blue = Assert.Single(product.GenerateMissingVariants(100));
        Assert.Contains(variant, product.Variants);
        Assert.True(product.HasCompleteVariant(variant));
        Assert.True(product.HasCompleteVariant(blue));
    }

    [Fact]
    public void GeneratesCartesianProductAndOnlyMissingCombinations()
    {
        var product = Create();
        var color = product.AddOption("Color");
        color.AddValue("Red");
        color.AddValue("Blue");
        var size = product.AddOption("Size");
        size.AddValue("S");
        size.AddValue("M");
        var initial = product.Submit(100);
        Assert.Equal(4, initial.Count);
        Assert.All(initial, variant => Assert.Equal(2, variant.Options.Count));
        size.AddValue("L");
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
        color.AddValue("Red");
        var original = Assert.Single(product.Submit(100));
        var material = product.AddOption("Material");
        var cotton = material.AddValue("Cotton");
        material.AddValue("Linen");
        original.AddOption(cotton.Id);
        Assert.Single(product.GenerateMissingVariants(100));
        Assert.Contains(original, product.Variants);
        Assert.All(product.Variants, variant => Assert.Equal(2, variant.Options.Count));
    }
}
