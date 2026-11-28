# Product Catalog Inventory — Database Design

**Database:** `productcatalog`
**Owner:** `ProductCatalog.Service`
**Audience:** anyone implementing or reviewing catalog inventory.

Inventory is stored in `ProductCatalog.Service`; there is no separate
`Inventory.Service` or `inventorydb`. Existing `products` and
`product_variants` tables remain the catalog source of truth. This document
specifies the additional inventory tables.

## 1. Purpose

`ProductCatalog.Service` is the system of record for **physical stock**. It owns:

- The current on-hand and reserved balance per **variant**. A variant is one
  purchasable configuration of a product (e.g. "Red, Size M"), identified by
  `product_variants.id`.
- A time-bounded reservation system that holds stock for orders between the
  moment the order is confirmed and the moment the order ships.

**Scope: a single fulfilment site.** The platform ships from one warehouse.
There is no `locations` table, no `location_id` column and no stock-transfer
process. Everything that would have been per-location is now per-variant.
If the business later needs a second warehouse, the migration path is given in
§12 — it is additive and does not change the meaning of the existing rows.

**No movement ledger.** There is no append-only table of every stock change.
`stock_items` holds the current balance and is itself the source of truth;
the history of *who ordered what* lives in `Order.Service`, and the history
of *what was reserved* lives in `reservations`. See §9 for what is lost and
when a ledger becomes worth adding back.

The inventory tables reference the existing catalog variants directly. There
are no duplicate product or variant projection tables. SKU support is not part
of this migration and must be added to the catalog before an integration
payload requires it.

## 2. Schema overview

```
                  ┌──────────────┐    ┌──────────────────────┐
                  │  products    │───▶│  product_variants    │  (catalog source of truth)
                  └──────────────┘    └──────────┬───────────┘
                                                 │ id (variant_id)
                                         ┌───────▼──────────┐
                                         │  stock_items      │  (one row per variant,
                                         │                   │   the current balance)
                                         └───────┬──────────┘
                                                 │
                          ┌──────────────────────┼──────────────────────┐
                          │                      │
                   ┌──────▼──────┐        ┌──────▼──────┐
                   │ reservations│◀───────│ reservation_ │
                   │             │        │   lines     │
                   └─────────────┘        └─────────────┘
```

## 3. Tables

### 3.1 Existing catalog tables

`products` and `product_variants` are already owned by this service. Inventory
rows reference `product_variants.id`; this migration adds no catalog
projection or SKU field.

### 3.2 `stock_items`

The current materialised balance per **variant**. This is the hot read path
and the **source of truth** — there is no ledger behind it, so this table is
written directly by every command that changes stock.

| Column | Type | Notes |
| --- | --- | --- |
| `id` | `uuid` PK | |
| `variant_id` | `uuid` FK→`product_variants.id` | one row per purchasable configuration |
| `on_hand` | `numeric(18,4)` | physical stock |
| `reserved` | `numeric(18,4)` | stock currently held for active reservations |
| `reorder_point` | `numeric(18,4)` NULL | low-stock threshold |
| `created` | `timestamptz` | |
| `updated_at` | `timestamptz` NULL | when the balance last changed |
| `updated_by` | `varchar(64)` | user id or `system` — who made the last change |

Constraints:

- `UNIQUE (variant_id)`.
- `CHECK (on_hand >= 0)`.
- `CHECK (reserved >= 0)`.
- `CHECK (reserved <= on_hand)` — you cannot reserve what you do not have.

Indexes:

- `IX_stock_items_variant` on `(variant_id)` — covered by the unique constraint.

The available-to-promise is computed: `available = on_hand - reserved`. It is
*not* stored. A variant with no `stock_items` row has zero stock.

### 3.3 `reservations`

A time-bounded hold of N units for an order. Created when an order is
confirmed. Committed when the order ships, or released when the order is
cancelled or the hold expires. The reservation is the durable record of *what
was held and for which order*, and it outlives the change it caused on
`stock_items`.

| Column | Type | Notes |
| --- | --- | --- |
| `id` | `uuid` PK | |
| `order_id` | `uuid` | the order service's order id (no FK) |
| `status` | `varchar(16)` | `pending`, `active`, `committed`, `released`, `expired` |
| `expires_at` | `timestamptz` | when the hold is automatically released if not committed |
| `created` | `timestamptz` | |
| `committed_at` | `timestamptz` NULL | |
| `released_at` | `timestamptz` NULL | |
| `release_reason` | `varchar(64)` NULL | `cancelled`, `expired`, `manual` |
| `updated` | `timestamptz` NULL | |

Constraints:

- `CHECK (status IN ('pending','active','committed','released','expired'))`.
- The committed/released timestamps and release reason must match the status.

Indexes:

- `IX_reservations_order` on `(order_id)`.
- `IX_reservations_status_expires` on `(status, expires_at)` WHERE status = 'active'
  — used by the expiry sweeper.

### 3.4 `reservation_lines`

Which variants and how many of each are held. A reservation covers one or
more lines of an order, all from the same single warehouse.

| Column | Type | Notes |
| --- | --- | --- |
| `id` | `uuid` PK | |
| `reservation_id` | `uuid` FK→`reservations.id` ON DELETE CASCADE | |
| `variant_id` | `uuid` FK→`product_variants.id` | the purchasable configuration being held |
| `quantity` | `numeric(18,4)` | positive |
| `created` | `timestamptz` | |
| `updated` | `timestamptz` NULL | |

Constraints:

- `UNIQUE (reservation_id, variant_id)`.
- `CHECK (quantity > 0)`.

Indexes:

- `IX_reservation_lines_variant` on `(variant_id)`.

### 3.5 Messaging tables

The initial inventory migration adds only `stock_items`, `reservations`, and
`reservation_lines`. Outbox publishing and inbound event deduplication are not
implemented by this change; add their tables when the corresponding messaging
flows are introduced.

## 4. State transitions

### 4.1 Reservation

```
                create
       (none) ─────────► pending
                           │ stock available
                           ▼
                         active ─────► committed (on shipment)
                           │  ▲
                           │  └──── reactivated on failure retry
                           ▼
                      released / expired
```

`pending` is the brief window between "Order confirmed, ask inventory" and
"inventory has run its check and deducted from reserved". It is not a real
hold until the reservation becomes `active`.

## 5. Commands that change `stock_items`

Each command reads the current row, computes the new balance, and writes it
inside a transaction that also locks the row.

| Command | Effect on `stock_items` | Recorded where |
| --- | --- | --- |
| `ReceiveStock` | `on_hand += quantity` | `stock_items.updated_by` |
| `AdjustStock` (cycle count) | `on_hand = counted` | `stock_items.updated_by` |
| `ReserveStock` | `reserved += quantity` | `reservations` row (active) |
| `ReleaseStock` | `reserved -= quantity` | `reservations` row (released / expired) |
| `ShipStock` | `on_hand -= quantity`, `reserved -= quantity` | `reservations` row (committed) + `Order.Service` shipment |
| `ReturnStock` | `on_hand += quantity` | `Order.Service` return |

Because there is no movement table, the reservation row and the order record
in `Order.Service` are the audit trail for everything that happens between
"customer ordered" and "customer received". A manual adjustment is visible
only as the new balance plus `updated_by` / `updated_at`.

## 6. Query patterns

| Pattern | How |
| --- | --- |
| "How many of variant X can I promise?" | `SELECT on_hand - reserved FROM stock_items WHERE variant_id = $1` |
| "Reorder alerts" | `SELECT ... WHERE on_hand - reserved <= reorder_point AND reorder_point IS NOT NULL` |
| "When was this variant's balance last touched?" | `stock_items.updated_at`, `stock_items.updated_by` |
| "What is held for order X?" | `reservations WHERE order_id = $1` joined to `reservation_lines` |
| "Active holds about to expire" | `reservations WHERE status = 'active' AND expires_at < now() + interval '15 minutes'` |
| "Total stock for a product, across all variants" | `stock_items JOIN product_variants ON product_variants.id = stock_items.variant_id WHERE product_variants.product_id = $1` |

## 7. Concurrency rules

1. **Reservation create / commit / release and stock adjustments** open a
   transaction and run
   `SELECT ... FOR UPDATE` on every `stock_items` row they touch. The
   `CHECK (reserved <= on_hand)` constraint is the last line of defence if
   the application logic has a bug.
2. **Receipts** only increase `on_hand`; use an atomic database update so
   concurrent receipts are not lost.
3. Event replay safety will require an idempotency table when order event
   consumers are implemented. The current entity migration does not add one.

## 8. Planned events

These events describe the intended integration contract; publishing them is
not part of the current entity/database change.

| Event | When | Payload |
| --- | --- | --- |
| `Inventory.StockReserved.v1` | reservation transitions to `active` | `reservationId`, `orderId`, `lines[]` (each: `variantId`, `sku`, `quantity`) |
| `Inventory.StockReservationFailed.v1` | reservation cannot be created | `orderId`, `reason`, `shortages[]` (each: `variantId`, `requested`, `available`) |
| `Inventory.StockCommitted.v1` | reservation committed (shipped) | `reservationId`, `orderId`, `shipmentId` |
| `Inventory.StockReleased.v1` | reservation released/expired | `reservationId`, `orderId`, `reason` |
| `Inventory.StockLow.v1` | `on_hand - reserved <= reorder_point` | `variantId`, `sku`, `available` |

## 9. Planned event consumers

Order event handling is not part of the current entity/database change.
Product data does not need to be projected because it is already in this
service's catalog tables.

| Event | Source | Intended effect |
| --- | --- | --- |
| `Order.Confirmed.v1` | Order | attempt to create reservations for each line (by `variant_id`) |
| `Order.Cancelled.v1` | Order | release any active reservations for that order |

## 10. Connection string

```
Host=127.0.0.1;Port=5432;Database=productcatalog;Username=...;Password=...
```

## 11. Open questions

1. **Audit trail.** Without a ledger, "why did stock of variant X drop from
   120 to 80?" is only partly answerable — the reservation explains the
   order-driven part, but a manual adjustment leaves only the new balance and
   `updated_by`. If auditors need the full history, the cheapest fix is a
   `stock_adjustments` table (one row per manual change) rather than a
   full movement ledger.
2. **Backorders.** Should a `pending` reservation be allowed to oversell
   (queue the order until restock)? Current design says no — overcommit must
   be a separate, opt-in `backorder` field on the reservation.
3. **Lot / serial tracking.** For now, stock is fungible. If/when lots matter
   (food, electronics), `stock_items` grows a `lot_id` column and the
   quantity becomes per lot.
4. **Cost.** Stock is quantity-only. If FIFO/LIFO costing is needed, add a
   `unit_cost` column and a `cost_total` materialised column to
   `stock_items`.
5. **Safety stock.** `reorder_point` covers the simple case. If per-channel
   safety stock is needed, add `safety_stock` to `stock_items`.

## 12. Migration path if a second warehouse is ever needed

The single-warehouse model is deliberately a strict subset of the
multi-warehouse one, so adding a site later is additive:

1. Add `locations` (id, code, name, type, is_active) and seed one row for the
   current warehouse.
2. Add `location_id` to `stock_items`, `reservation_lines` and `shipments`,
   backfill every existing row with the seeded location, then make
   `stock_items` unique on `(variant_id, location_id)` instead of
   `(variant_id)`.
3. Add the `stock_transfers` / `stock_transfer_lines` tables and the
   `transfer_out` / `transfer_in` stock-change types back.
4. Add `location_id` to the `Inventory.*` event payloads.

No existing column's meaning changes, and no consumer outside inventory has
to change until the payload gains an optional field.
