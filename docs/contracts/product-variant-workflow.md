# Product variants and stock

Products start in `Draft`. Submit with a positive price. A product without options receives one base variant with no option-value links and a stock row with zero on-hand quantity. If options exist, each must have at least one value. Each combination receives a variant ID and a stock row with zero on-hand quantity. Variant creation is automatic.

## Example

1. Create `Color` with `Red` and `Blue`, and `Size` with `S` and `M` using the product options API.
2. `POST /api/products/{id}/submit` with `{ "price": 150000 }` creates `Red/S`, `Red/M`, `Blue/S` and `Blue/M`.
3. Read `GET /api/products/{id}` for variant IDs and option value IDs.
4. `PUT /api/products/{id}/variants/{variantId}/stock` with `{ "onHand": 25 }` updates stock. On-hand stock cannot fall below reserved stock.
5. Adding `L` to Size creates the two missing combinations and their stock rows. Existing variant IDs and stock remain unchanged.

To add a new option after submission, send values and select the value that represents existing variants, including the base variant. For example, `POST /api/products/{id}/options` with `{ "name": "Material", "values": ["Cotton", "Linen"], "existingVariantsValue": "Cotton" }` preserves the existing variant ID and stock under Cotton and generates the Linen combinations. New variants inherit the first existing variant's price and start with zero stock.

Existing variants prevent deletion of their option values. Legacy products with incomplete variants need data repair before their stock can be updated or their variants used in checkout.
