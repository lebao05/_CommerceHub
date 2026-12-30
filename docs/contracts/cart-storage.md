# Cart storage

Cart.Service stores cart metadata in PostgreSQL `carts` and one row per variant
in `cart_items`, including product and variant IDs for precise post-checkout cleanup. A unique customer ID permits one active cart per customer; the
cart ID and version are checked on writes so concurrent updates can be retried.
Items are deleted automatically when a cart is deleted. Prices, stock and
product details come from Merchandise.Service. Voucher codes belong in checkout.

Configure `ConnectionStrings:CartDb` (environment override
`ConnectionStrings__CartDb`). `InitializeDatabase` defaults to true in local API
configuration and creates the schema on startup. The API `/health` endpoint
checks PostgreSQL connectivity.

The API exposes authenticated routes. Customer ID comes from the validated JWT
`sub` claim. Merchandise gRPC supplies current product identity, price and stock;
checkout performs authoritative stock reservation.

| Method | Path | Behavior |
|---|---|---|
| GET | `/api/cart` | Fetch the current cart and product details |
| POST | `/api/cart/items` | Add `{ "variantId": "uuid", "quantity": 2 }`; existing quantities are incremented |
| POST | `/api/cart/items/{variantId}/quantity` | Set an item quantity |
| DELETE | `/api/cart/items/{variantId}` | Remove the variant |
| DELETE | `/api/cart` | Clear the cart |
