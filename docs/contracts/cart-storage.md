# Cart storage

Cart.Service stores one JSON document per customer in Redis at `cart:{customerId}`.
The braces are part of the key. A document contains `cartId`, `customerId`,
`items` (each with `variantId` and `quantity`), `version`, `createdAt`, and
`updatedAt`. Prices, stock and product details come from Merchandise.Service.
Voucher codes belong in the checkout request.

Configure `CartRedis:ConnectionString` and `CartRedis:TtlDays` in the API
configuration. Environment overrides are `CartRedis__ConnectionString` and
`CartRedis__TtlDays`. The default TTL is 30 days and is refreshed on save.

The repository uses atomic Redis scripts to compare the cart ID and version.
Save returns the new version or null on a conflict. Reload and reapply the
operation before retrying. A new cart starts at version 0 and is stored at
version 1. Delete also checks the ID and version.

The API exposes `GET /health` for Redis readiness and authenticated cart routes.

| Method | Path | Behavior |
|---|---|---|
| GET | `/api/cart` | Fetch current product, variant, price and stock through Merchandise gRPC |
| POST | `/api/cart/items` | Add `{ "variantId": "uuid", "quantity": 2 }`; existing quantities are incremented |
| DELETE | `/api/cart/items/{variantId}` | Remove the variant |
| DELETE | `/api/cart` | Clear the cart |

There is no PUT route. To change a quantity downward, remove the item and add
the desired quantity. The customer ID comes from the validated JWT `sub` claim.
Set `Services__Merchandise` to override the gRPC address. Stock is checked when
adding and shown when reading. Checkout performs the authoritative reservation.
Missing or inactive variants remain in the cart as unavailable until removed;
the subtotal is null when a current price cannot be fetched.

For local development, Merchandise serves REST on port 5209 and HTTP/2 gRPC
on port 5208. Cart and Order both use the gRPC address. In other environments,
configure an HTTP/2 endpoint (preferably TLS) and point both clients at it.
The shared `VariantLookup.GetVariants` RPC returns current product identity,
name, price, available stock and selected option names and values in a batch.
