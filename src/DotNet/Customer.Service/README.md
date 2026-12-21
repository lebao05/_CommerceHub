# Customer.Service

Customer-owned profile data, delivery addresses, and the customer's notification on/off preference.

## Identity relationship

`customers.identity_user_id` stores the exact string `sub` claim issued by Identity.Service and is the primary key of the customer profile. Identity and Customer use separate databases, so this is an application-level reference and deliberately has no cross-database SQL foreign key. Customer endpoints only use the ID from the authenticated token.

## Data tables

- `customers` stores full name, phone, gender, date of birth, and the notification preference.
- `customer_addresses` stores a customer's named delivery addresses. Its foreign key points to the local `customers` row. A partial unique index permits at most one default address per customer.

Email, username, password, and login identity remain owned by Identity.Service. Avatar upload is not persisted by this service.

## API

All `/api/customers/me` routes require an authenticated Identity token.

| Method | Route | Purpose |
| --- | --- | --- |
| GET | `/api/customers/me` | Get or initialize the caller's profile |
| PUT | `/api/customers/me` | Update full name, phone, gender, and date of birth |
| GET | `/api/customers/me/addresses` | List caller's addresses |
| POST | `/api/customers/me/addresses` | Add an address |
| PUT | `/api/customers/me/addresses/{id}` | Update an address |
| PUT | `/api/customers/me/addresses/{id}/default` | Set the default address |
| DELETE | `/api/customers/me/addresses/{id}` | Delete an address |
| GET | `/api/customers/me/notification-settings` | Read the notification preference |
| PUT | `/api/customers/me/notification-settings` | Set `{ "notificationsEnabled": true }` or `false` |

The local API listens on port `5215` and is routed through the API Gateway. Starting with `scripts/Start-Dev.ps1 -Initialize` creates `customerdb` when needed and initializes its tables.
