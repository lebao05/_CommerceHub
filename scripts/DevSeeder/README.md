# Development sample data

Start the existing PostgreSQL instance and apply the Merchandise and Order
migrations before running the seeder. The normal local launcher can initialize
the databases with `.\scripts\Start-Dev.ps1 -Initialize`. Then, in another
PowerShell terminal, run

```powershell
.\scripts\Seed-Dev.ps1
```

The seeder uses the service appsettings connection strings, or the corresponding
`ConnectionStrings__ProductCatalogDb`, `ConnectionStrings__OrderDb`,
`ConnectionStrings__PromotionDb`, and `ConnectionStrings__ContentDb`
environment variables. Only local PostgreSQL hosts are accepted.

It inserts four parent categories, eight child categories, three brands, eight submitted products with
generated variants and stock, four promotions, a banner, a pop-up, and four
sample orders. The dashboard derives its data from the existing APIs.
Product illustrations are served by Merchandise in Development. The banner
image uses the storefront at `http://localhost:5173`.

Repeat runs preserve existing records. Recognizable development products also
receive their missing sample child-category links. Promotions and campaigns
are active for 30 days from their first insertion. Sample orders use a synthetic
customer ID and are inserted as historical examples without payment or stock
workflow messages. The seeder does not create real customer accounts.
