# Product Options API Contract

**Status:** Proposed - pending approval  
**Base path:** `/api`

This contract defines endpoints for managing product options and their values.
Creating an option does not create values; values are created and managed
separately through the ProductOptionValue endpoints. Product variants follow
the lifecycle below and may be created or removed as a side effect of those
requests.

## Resource models

```json
{
  "id": "guid",
  "productId": "guid",
  "name": "Color"
}
```

```json
{
  "id": "guid",
  "productOptionId": "guid",
  "value": "Red"
}
```

Option names and values are required strings with a maximum length of 100
characters. Option names must be unique within a product, and values must be
unique within an option (exact, case-sensitive comparison).
A product may have at most three options. The limit counts all options
belonging to that product, regardless of how many values each option has.

## Product variant lifecycle

### Base variant

Creating a product also creates exactly one base `ProductVariant` in the same
transaction. The base variant:

- has no linked product option values;
- starts with a price of `0` and is active;
- remains when option changes remove generated variants.

The base variant is a placeholder for a product before it has purchasable
configurations. It is not included in the generated option combinations.

### Adding an option

`POST /api/products/{productId}/options` creates the option and removes every
non-base variant for that product. The base variant is preserved. The option
creation and variant cleanup are atomic: either both complete or neither does.

If a non-base variant to be removed is referenced by a stock item or a
reservation line, the request fails with `409 Conflict` and leaves the product
unchanged. This avoids deleting inventory or reservation history.

### Adding an option value

`POST /api/products/{productId}/options/{optionId}/values` creates the value.
Afterward, the backend checks all options belonging to the product:

- If any option has no values, create no generated variants. Keep the base
  variant; the product is not yet fully configured.
- If every option has at least one value, ensure a variant exists for every
  combination in the Cartesian product of the options' values. Each generated
  variant links to exactly one value from every option.
- The base variant is excluded from this combination set and is never removed.
- Generated variants inherit the base variant's current price and are active.
- Existing combinations are not duplicated when more values are added.

For example, `Color = {Red, Blue}` and `Size = {S, M}` produce four generated
variants, in addition to the base variant. If a third option is added, the
generated variants are removed as described above; combinations are created
again only after that option has at least one value.

Creating the option value and any newly required variants is atomic.

## Endpoints

### Create a product option

`POST /api/products/{productId}/options`

Request:

```json
{
  "name": "Color"
}
```

Success: `201 Created`, with a `Location` header pointing to
`/api/products/{productId}/options/{optionId}`.

If the product already has three options, the request fails with
`409 Conflict`. Deleting an option allows another option to be created. On
success, all non-base variants are removed; the base variant is preserved.
Variant removal follows the reference conflict rule in Product variant
lifecycle.

Response body:

```json
{
  "id": "option-guid",
  "productId": "product-guid",
  "name": "Color"
}
```

### Update a product option

`PUT /api/products/{productId}/options/{optionId}`

Request:

```json
{
  "name": "Colour"
}
```

Updates only the option name. Existing values are unchanged; use the value
endpoints to manage them.

Success: `204 No Content`.

### Delete a product option

`DELETE /api/products/{productId}/options/{optionId}`

Success: `204 No Content`. Deleting an option also deletes its values. To avoid
leaving product variants with invalid option selections, deletion is rejected
if any of the option's values are referenced by a variant.

### Create a product option value

`POST /api/products/{productId}/options/{optionId}/values`

Request:

```json
{
  "value": "Green"
}
```

Success: `201 Created`, with a `Location` header pointing to
`/api/products/{productId}/options/{optionId}/values/{valueId}`.

The response is returned only after the backend has applied the option-value
variant-generation rules above.

Response body:

```json
{
  "id": "value-guid",
  "productOptionId": "option-guid",
  "value": "Green"
}
```

### Update a product option value

`PUT /api/products/{productId}/options/{optionId}/values/{valueId}`

Request:

```json
{
  "value": "Emerald"
}
```

Success: `204 No Content`. If the value is already referenced by a variant,
changing its label is allowed; the variant keeps the same value ID.

### Delete a product option value

`DELETE /api/products/{productId}/options/{optionId}/values/{valueId}`

Success: `204 No Content`. Deletion is rejected if the value is referenced by a
product variant.

## Common responses

| Status | Meaning |
| --- | --- |
| `201 Created` | An option or value was created independently; includes `Location` and a response body. |
| `204 No Content` | An option or value was updated or deleted. |
| `400 Bad Request` | Required name/value is blank, exceeds 100 characters, or the request contains duplicate values. |
| `404 Not Found` | The product, option, or value does not exist, or the option/value does not belong to the parent resource in the URL. |
| `409 Conflict` | The product already has three options, an option name or value already exists in its scope, deletion would invalidate a product variant, or adding an option would remove a variant referenced by stock or reservation records. |

Errors use the existing API envelope:

```json
{
  "data": "",
  "isError": true,
  "errorMessage": "Description of the error"
}
```

## Contract decisions

1. A product can have at most three options; creating a fourth returns
   `409 Conflict`.
2. Creating an option does not create or require any values; create values
   separately through the ProductOptionValue endpoint. It removes non-base
   variants, unless a stock or reservation reference requires the request to
   fail with `409 Conflict`.
3. Updating an option changes only its name; values are managed separately.
4. Deleting a value or its parent option is blocked while a product variant
   references that value.
5. Duplicate detection is exact and case-sensitive.
6. Update and delete operations return `204 No Content`; create operations
   return `201 Created` with resource details.
7. Product creation creates an active base variant at price `0` with no option
   values.
8. Variants are generated only when every option has at least one value. They
   cover every combination, are active, inherit the base variant's price, and
   do not include the base variant itself.
