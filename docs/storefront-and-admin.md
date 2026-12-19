# Storefront and admin

The customer app runs on port 5173 and ShopAdmin on 5174. Both use the gateway at
http://localhost:5108 by default. Set `VITE_GATEWAY_BASE_URL` in each app to change it.
Run `npm install` and `npm run dev` from each React app directory.

## Services

Start Identity, the gateway, Merchandise, Order, Cart, Promotion and Content.
The local gateway routes use ports 5063, 5108, 5209, 5141, 5212, 5210 and 5213
respectively. Merchandise also exposes gRPC on 5208 in Development.
PostgreSQL, Redis and RabbitMQ are required for the commerce flow. Configure the
existing identity and gateway secrets, databases, S3 storage and event bus using
the service settings and environment variables. Apply the Merchandise and Order
EF migrations before starting the apps.

Merchandise, Order and Promotion read `RABBITMQ_URL` first, then
`ConnectionStrings:EventBus`. Local appsettings use `localhost:5672`.
For containers on the same Docker network, use `rabbitmq:5672` as in
`docker/rabbitmq.env.example`. Replace the example password in both the broker
and client configuration. Set `RABBITMQ_DEFAULT_USER` and
`RABBITMQ_DEFAULT_PASS` when initializing a fresh broker. Existing RabbitMQ
volumes retain their users and permissions, so configure the user on the broker
if it already has data. Give the user permissions on the default virtual host.
For host-run apps, set `RABBITMQ_URL` to the localhost URL or leave it unset
to use the appsettings value.

Create the `contentdb` database and set
`ConnectionStrings__ContentDb` for Content.API. With `InitializeDatabase=true`
it creates its campaigns table on startup. The database initialization script
also creates contentdb for new database containers.

Set `ConnectionStrings__PromotionDb` and `ConnectionStrings__EventBus` for
Promotion.API. Set `InitializeDatabase=true` once to apply its idempotent schema.
Configure Order's `Vnpay__TerminalCode`, `Vnpay__HashSecret`,
`Vnpay__ReturnUrl` and `Vnpay__OrderDetailsBaseUrl`. The return URL points to
the gateway's `/api/payments/vnpay/return`; configure a publicly reachable
`/api/payments/vnpay/ipn` URL with VNPay for payment confirmation. The order
details base URL points to the storefront's `/my-orders` route. Keep credentials
in local secrets or environment variables.

## Using the apps

Sign in through the gateway. Admin accounts need the Admin, SalesAdmin or
SystemAdmin role and catalog scopes for catalog operations. Create categories,
brands and products in ShopAdmin. Add option values and prices, submit the
product, and set stock for its generated variants. Products without options
receive a base variant. Upload product media to the configured storage.

Create and activate coupons, automatic discounts or flash sales under
Promotions. Empty eligibility selections allow all products. Set date windows in
UTC and use the usage limit to cap total redemptions. Customers add items to the
bag, place an order, and pay through VNPay when the order reaches
AwaitingPayment. Order status is refreshed while processing.

Create banners and pop-ups under Banners. Publish campaigns within their UTC
date windows. Use HTTPS image URLs or local paths and optional destination URLs.
The homepage rotates through published banners using its controls. Pop-ups
are shown once per browser session after dismissal.

The default hero image is `src/React/UserWeb/src/assets/storefront-editorial.png`,
generated with the built-in image tool. Prompt used
“Photorealistic premium outdoor apparel editorial campaign photograph for the
right half of a black-and-white ecommerce homepage hero. Portrait-oriented
studio photograph, young adult female model wearing a sleek black quilted
puffer jacket, looking confidently at camera, cropped at hips, centered slightly
right, neutral light gray seamless studio backdrop, soft directional lighting,
realistic fabric texture, restrained high contrast monochrome palette, modern
luxury outdoor catalog aesthetic. No text, no logos, no watermark.”
