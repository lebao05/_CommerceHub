# Product Options API Contract

**Status:** Proposed - pending approval  
**Base path:** `/api`

This contract defines endpoints for managing product options and their values.
Creating an option creates only the option. Values are created and managed
separately through the ProductOptionValue endpoints.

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
`409 Conflict`. Deleting an option allows another option to be created.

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
| `409 Conflict` | The product already has three options, an option name or value already exists in its scope, or deletion would invalidate a product variant. |

Errors use the existing API envelope:

```json
{
  "data": "",
  "isError": true,
  "errorMessage": "Description of the error"
}
```

## Approval points

Please review these proposed behavior choices before implementation:

1. A product can have at most three options; creating a fourth returns
   `409 Conflict`.
2. Creating an option does not create or require any values; create values
   separately through the ProductOptionValue endpoint.
3. Updating an option changes only its name; values are managed separately.
4. Deleting a value or its parent option is blocked while a product variant
   references that value.
5. Duplicate detection is exact and case-sensitive.
6. Update and delete operations return `204 No Content`; create operations
   return `201 Created` with resource details.
