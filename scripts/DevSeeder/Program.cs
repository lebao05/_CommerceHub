using System.Text.Json;
using Merchandise.Domain.Entities;
using Merchandise.Domain.Enums;
using Merchandise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;

if (args.Length != 1 || args[0] != "--development")
    throw new InvalidOperationException("Run with --development to insert local sample data.");

string Connection(string service, string key)
{
    var path = Path.Combine("src", "DotNet", service + ".Service", service + ".API", "appsettings.json");
    using var config = JsonDocument.Parse(File.ReadAllText(path));
    var value = Environment.GetEnvironmentVariable("ConnectionStrings__" + key)
        ?? config.RootElement.GetProperty("ConnectionStrings").GetProperty(key).GetString()
        ?? throw new InvalidOperationException($"Missing {key}.");
    var parsed = new NpgsqlConnectionStringBuilder(value);
    if (parsed.Host is not ("localhost" or "127.0.0.1" or "::1"))
        throw new InvalidOperationException($"Sample data requires a local PostgreSQL host for {key}.");
    return value;
}

var catalogConnection = Connection("Merchandise", "ProductCatalogDb");
var promotionConnection = Connection("Promotion", "PromotionDb");
var contentConnection = Connection("Content", "ContentDb");
var orderConnection = Connection("Order", "OrderDb");

var options = new DbContextOptionsBuilder<MerchandiseDbContext>()
    .UseNpgsql(catalogConnection).UseSnakeCaseNamingConvention().Options;
await using var catalog = new MerchandiseDbContext(options);
await using var catalogTx = await catalog.Database.BeginTransactionAsync();

var categoryNames = new[] { "Outerwear", "Footwear", "Bags & Gear", "Accessories" };
var categories = new Dictionary<string, Category>();
foreach (var name in categoryNames)
{
    var category = await catalog.Categories.FirstOrDefaultAsync(c => c.Name == name);
    if (category is null)
    {
        category = Category.Create(name, description: $"Explore our {name.ToLowerInvariant()} collection.");
        catalog.Categories.Add(category);
    }
    categories[name] = category;
}
var subcategories = new Dictionary<string, Category>();
foreach (var (parent, name) in new[]
{
    ("Outerwear", "Puffer Jackets"), ("Outerwear", "Fleece"),
    ("Footwear", "Trail Shoes"), ("Footwear", "Running Shoes"),
    ("Bags & Gear", "Backpacks"), ("Bags & Gear", "Travel Packs"),
    ("Accessories", "Caps"), ("Accessories", "Bottles")
})
{
    var parentId = categories[parent].Id;
    var child = await catalog.Categories.FirstOrDefaultAsync(c => c.ParentId == parentId && c.Name == name);
    if (child is null)
    {
        child = Category.Create(name, parentId);
        catalog.Categories.Add(child);
    }
    subcategories[name] = child;
}
var brands = new Dictionary<string, Brand>();
foreach (var name in new[] { "Northline", "Summit Works", "Fieldcraft", "Nike", "Adidas", "Salomon", "The North Face", "New Balance" })
{
    var brand = await catalog.Brands.FirstOrDefaultAsync(b => b.Name == name);
    if (brand is null)
    {
        brand = Brand.Create(name, $"{name} outdoor essentials.");
        catalog.Brands.Add(brand);
    }
    brands[name] = brand;
}
await catalog.SaveChangesAsync();

var samples = new[]
{
    new Sample("Alpine Puffer Jacket", "alpine-puffer-jacket", "Outerwear", "Northline", "jacket", 1890000, "Size", ["S", "M", "L"]),
    new Sample("Summit Trail Shoes", "summit-trail-shoes", "Footwear", "Summit Works", "shoe", 1490000, "Size", ["39", "40", "41", "42"]),
    new Sample("Field Day Backpack", "field-day-backpack", "Bags & Gear", "Fieldcraft", "pack", 890000, "Color", ["Olive", "Sand"]),
    new Sample("Everyday Trail Cap", "everyday-trail-cap", "Accessories", "Northline", "cap", 290000, "Color", ["Clay", "Black"]),
    new Sample("Steel Trail Bottle", "steel-trail-bottle", "Accessories", "Fieldcraft", "bottle", 350000, null, []),
    new Sample("Mountain Grid Fleece", "mountain-grid-fleece", "Outerwear", "Summit Works", "fleece", 990000, "Size", ["S", "M", "L"]),
    new Sample("City Runner Shoes", "city-runner-shoes", "Footwear", "Northline", "shoe", 1190000, "Size", ["38", "40", "42"]),
    new Sample("Weekend Travel Pack", "weekend-travel-pack", "Bags & Gear", "Fieldcraft", "pack", 1290000, null, []),
    new Sample("Nike Court Vision Low", "nike-court-vision-low", "Footwear", "Nike", "shoe", 2190000, "Size", ["39", "40", "41", "42"]),
    new Sample("Adidas Run Falcon 5", "adidas-run-falcon-5", "Footwear", "Adidas", "shoe", 1790000, "Size", ["39", "40", "41", "42"]),
    new Sample("Salomon Trailblazer 20 Pack", "salomon-trailblazer-20-pack", "Bags & Gear", "Salomon", "pack", 1590000, "Color", ["Black", "Olive"]),
    new Sample("The North Face Antora Jacket", "north-face-antora-jacket", "Outerwear", "The North Face", "jacket", 2490000, "Size", ["S", "M", "L"]),
    new Sample("New Balance Fresh Foam 680", "new-balance-fresh-foam-680", "Footwear", "New Balance", "shoe", 2390000, "Size", ["39", "40", "41", "42"])
};
var products = new List<Product>();
var sampleSubcategories = new[] { "Puffer Jackets", "Trail Shoes", "Backpacks", "Caps", "Bottles",
    "Fleece", "Running Shoes", "Travel Packs", "Running Shoes", "Running Shoes", "Backpacks",
    "Puffer Jackets", "Running Shoes" };
foreach (var sample in samples)
{
    var existing = await catalog.Products.Include(p => p.Variants)
        .FirstOrDefaultAsync(p => p.Slug == sample.Slug);
    var child = subcategories[sampleSubcategories[products.Count]];
    if (existing is not null)
    {
        // Extend only recognizable development samples, preserving their existing category links.
        var isSeedProduct = await catalog.ProductMedia.AnyAsync(m =>
            m.ProductId == existing.Id && m.StorageKey.StartsWith("dev-seed/"));
        if (isSeedProduct)
        {
            await catalog.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO product_categories(product_id, category_id, position)
                SELECT {existing.Id}, {child.Id},
                  (SELECT COALESCE(MAX(position), -1) + 1 FROM product_categories WHERE product_id = {existing.Id})
                WHERE NOT EXISTS (SELECT 1 FROM product_categories
                    WHERE product_id = {existing.Id} AND category_id = {child.Id})
                ON CONFLICT DO NOTHING
                """);
        }
        products.Add(existing);
        continue;
    }
    var product = Product.Create(sample.Name, sample.Slug, [categories[sample.Category].Id, child.Id],
        $"A versatile {sample.Name.ToLowerInvariant()} for everyday adventures.", brands[sample.Brand].Id);
    if (sample.Option is not null)
    {
        var option = product.AddOption(sample.Option);
        foreach (var value in sample.Values) option.AddValue(value, sample.Price);
    }
    product.SetFeatured(true);
    var mediaFile = sample.Media + ".svg";
    var mediaPath = Path.Combine("src", "DotNet", "Merchandise.Service", "Merchandise.API", "SeedMedia", mediaFile);
    product.AddMedia("dev-seed/" + mediaFile, mediaFile, "image/svg+xml",
        new FileInfo(mediaPath).Length, ProductMediaType.Image);
    var variants = product.Submit(sample.Price);
    catalog.Products.Add(product);
    catalog.StockItems.AddRange(variants.Select(v => StockItem.Create(v.Id, 25, 5, "dev-seeder")));
    products.Add(product);
}
await catalog.SaveChangesAsync();
await catalogTx.CommitAsync();
Console.WriteLine($"Catalog ready: {products.Count} sample products.");

await using (var connection = new NpgsqlConnection(promotionConnection))
{
    await connection.OpenAsync();
    await using var tx = await connection.BeginTransactionAsync();
    await using (var schema = new NpgsqlCommand(
        await File.ReadAllTextAsync("src/DotNet/Promotion.Service/Promotion.Infrastructure/schema.sql"), connection, tx))
        await schema.ExecuteNonQueryAsync();
    var now = DateTime.UtcNow;
    var rules = new[]
    {
        (Id: "10000000-0000-0000-0000-000000000001", Name: "Welcome 10%", Type: "coupon", Discount: "percentage", Value: 10m, Min: 500000m, Code: "SAVE10", Categories: Array.Empty<Guid>(), Products: Array.Empty<Guid>()),
        (Id: "10000000-0000-0000-0000-000000000002", Name: "Trail shoes discount", Type: "coupon", Discount: "fixed_amount", Value: 50000m, Min: 300000m, Code: "TRAIL50K", Categories: new[] { categories["Footwear"].Id }, Products: Array.Empty<Guid>()),
        (Id: "10000000-0000-0000-0000-000000000003", Name: "Outdoor flash sale", Type: "flash_sale", Discount: "percentage", Value: 15m, Min: 0m, Code: (string?)null, Categories: new[] { categories["Outerwear"].Id }, Products: Array.Empty<Guid>()),
        (Id: "10000000-0000-0000-0000-000000000004", Name: "Backpack special", Type: "automatic", Discount: "percentage", Value: 8m, Min: 0m, Code: (string?)null, Categories: Array.Empty<Guid>(), Products: new[] { products[2].Id })
    };
    foreach (var rule in rules)
    {
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO promotions(id,name,type,discount_type,discount_value,minimum_order_amount,
              total_usage_limit,category_ids,product_ids,code,start_at,end_at,active)
            VALUES (@id,@name,@type,@discount,@value,@min,1000,@categories,@products,@code,@start,@end,true)
            ON CONFLICT DO NOTHING
            """, connection, tx);
        cmd.Parameters.AddWithValue("id", Guid.Parse(rule.Id));
        cmd.Parameters.AddWithValue("name", rule.Name);
        cmd.Parameters.AddWithValue("type", rule.Type);
        cmd.Parameters.AddWithValue("discount", rule.Discount);
        cmd.Parameters.AddWithValue("value", rule.Value);
        cmd.Parameters.AddWithValue("min", rule.Min);
        cmd.Parameters.AddWithValue("categories", NpgsqlDbType.Array | NpgsqlDbType.Uuid, rule.Categories);
        cmd.Parameters.AddWithValue("products", NpgsqlDbType.Array | NpgsqlDbType.Uuid, rule.Products);
        cmd.Parameters.AddWithValue("code", NpgsqlDbType.Varchar, (object?)rule.Code ?? DBNull.Value);
        cmd.Parameters.AddWithValue("start", now.AddDays(-1));
        cmd.Parameters.AddWithValue("end", now.AddDays(30));
        await cmd.ExecuteNonQueryAsync();
    }
    await tx.CommitAsync();
}
Console.WriteLine("Promotions ready.");

await using (var connection = new NpgsqlConnection(contentConnection))
{
    await connection.OpenAsync();
    await using var tx = await connection.BeginTransactionAsync();
    await using (var schema = new NpgsqlCommand(
        "CREATE TABLE IF NOT EXISTS campaigns (id uuid PRIMARY KEY, document jsonb NOT NULL)", connection, tx))
        await schema.ExecuteNonQueryAsync();
    var now = DateTime.UtcNow;
    var campaigns = new[]
    {
        new { Id = "20000000-0000-0000-0000-000000000001", Kind = "banner", Title = "Go further.\nMake it yours.", Description = "Explore our outdoor essentials collection.", LinkUrl = "/products", LinkLabel = "Shop the collection", SortOrder = 1 },
        new { Id = "20000000-0000-0000-0000-000000000002", Kind = "popup", Title = "Save 10% on your order", Description = "Use SAVE10 on orders of 500,000 VND or more.", LinkUrl = "/products", LinkLabel = "Explore products", SortOrder = 2 }
    };
    foreach (var campaign in campaigns)
    {
        var document = new { campaign.Id, campaign.Kind, campaign.Title, campaign.Description,
            ImageUrl = campaign.Kind == "banner" ? "http://localhost:5173/campaigns/storefront-editorial.png" : null,
            campaign.LinkUrl, campaign.LinkLabel, StartsAt = now.AddDays(-1), EndsAt = now.AddDays(30),
            Enabled = true, campaign.SortOrder };
        await using var cmd = new NpgsqlCommand(
            "INSERT INTO campaigns(id,document) VALUES (@id,@document) ON CONFLICT (id) DO NOTHING", connection, tx);
        cmd.Parameters.AddWithValue("id", Guid.Parse(campaign.Id));
        cmd.Parameters.AddWithValue("document", NpgsqlDbType.Jsonb, JsonSerializer.Serialize(document));
        await cmd.ExecuteNonQueryAsync();
    }
    await tx.CommitAsync();
}
Console.WriteLine("Banner and pop-up ready.");

// Historical sample orders have no live workflow messages or payment transactions.
await using (var connection = new NpgsqlConnection(orderConnection))
{
    await connection.OpenAsync();
    await using var tx = await connection.BeginTransactionAsync();
    var statuses = new[] { "Submitted", "AwaitingValidation", "AwaitingPayment", "Cancelled" };
    for (var i = 0; i < statuses.Length; i++)
    {
        var product = products[i];
        var variant = product.Variants.OrderBy(v => v.DisplayOrder).First();
        var orderId = Guid.Parse($"30000000-0000-0000-0000-{i + 1:D12}");
        var placed = DateTime.UtcNow.AddDays(-i - 1);
        var address = JsonSerializer.Serialize(new { RecipientName = "Sample Customer",
            Street = "123 Example Street", City = "Ho Chi Minh City", Country = "VN", Phone = "0900000000" });
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO orders(id,customer_id,customer_phone,order_status,subtotal,shipping_fee,discount_amount,
              grand_total,idempotency_key,placed_at,cancelled_at,cancel_reason,shipping_address,notes,channel,created_at,updated_at)
            VALUES (@id,@customer,'0900000000',@status,@price,0,0,@price,@key,@placed,@cancelled,@reason,@address,'Development sample','Web',@placed,@placed)
            ON CONFLICT (id) DO NOTHING
            """, connection, tx);
        cmd.Parameters.AddWithValue("id", orderId);
        cmd.Parameters.AddWithValue("customer", Guid.Parse("40000000-0000-0000-0000-000000000001"));
        cmd.Parameters.AddWithValue("status", statuses[i]);
        cmd.Parameters.AddWithValue("price", variant.Price);
        cmd.Parameters.AddWithValue("key", $"dev-seed-order-{i + 1}");
        cmd.Parameters.AddWithValue("placed", placed);
        cmd.Parameters.AddWithValue("cancelled", NpgsqlDbType.TimestampTz, i == 3 ? placed : DBNull.Value);
        cmd.Parameters.AddWithValue("reason", NpgsqlDbType.Varchar, i == 3 ? "Sample cancellation" : DBNull.Value);
        cmd.Parameters.AddWithValue("address", NpgsqlDbType.Jsonb, address);
        if (await cmd.ExecuteNonQueryAsync() == 0) continue;
        await using var item = new NpgsqlCommand("""
            INSERT INTO order_items(id,order_id,product_id,variant_id,product_name,quantity,unit_price,created_at)
            VALUES (@id,@order,@product,@variant,@name,1,@price,@placed)
            """, connection, tx);
        item.Parameters.AddWithValue("id", Guid.NewGuid());
        item.Parameters.AddWithValue("order", orderId);
        item.Parameters.AddWithValue("product", product.Id);
        item.Parameters.AddWithValue("variant", variant.Id);
        item.Parameters.AddWithValue("name", product.Name);
        item.Parameters.AddWithValue("price", variant.Price);
        item.Parameters.AddWithValue("placed", placed);
        await item.ExecuteNonQueryAsync();
    }
    await tx.CommitAsync();
}
Console.WriteLine("Sample orders ready.");

sealed record Sample(string Name, string Slug, string Category, string Brand, string Media,
    decimal Price, string? Option, string[] Values);
