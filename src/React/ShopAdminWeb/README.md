# ShopAdminWeb — CommerceHub Shop Admin

React admin UI built from `docs/APP-DESCRIPTION-FOR-UI.md` (Admin Panel)
and `docs/SCREENS-BREAKDOWN.md` (Admin Screens 4.1–4.14).

Sign-in uses the API Gateway's OIDC login and cookie-backed `/userinfo` endpoint.
Product and category screens use ProductCatalog APIs through the gateway; other business-screen
data remains mock data in `src/data/mock.js`.

## Run

```bash
npm install
npm run dev
```

Open http://localhost:5174

Run the Identity Server and API Gateway first. The default gateway URL is
`http://localhost:5108`; override it with `VITE_GATEWAY_BASE_URL` if needed.

## Screens

- Dashboard (`/`) — metrics, revenue chart, orders by status, activity feed
- Categories (`/categories`) — 3-level tree, add/edit modal
- Products (`/products`) — table, filters, approve/reject
- Orders (`/orders`) — table, filters, details drawer
- Users (`/users`) — role/status filters, activate/deactivate
- Promotions (`/promotions`) — list + create/edit modal
- Banners (`/banners`) — multiple live banners, positions, ordering
- Settings (`/settings`) — general, payment, shipping tabs
- Audit Logs (`/audit-logs`)
- Health (`/health`) — microservices status
- 404 (`*`)
