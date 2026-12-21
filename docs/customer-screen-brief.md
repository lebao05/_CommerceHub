# CommerceHub customer storefront — Figma screen brief

## Purpose

Design the customer-facing CommerceHub shopping website for desktop and mobile.
Customers browse outdoor apparel, footwear, bags and accessories, select a
product variant, manage their cart, enter delivery details, place an order, pay
with VNPay when the order is ready, and follow its status.

Use this brief to generate connected, high-fidelity screens and reusable
components in Figma. Include realistic content, interactive states and prototype
connections. The scope below follows the current storefront. Admin screens are
outside this brief.

## Visual direction

- Premium outdoor retail editorial style inspired by the supplied North Face
  reference. Use CommerceHub branding and original product imagery.
- Strong black and charcoal typography, white and warm light-gray surfaces,
  restrained borders, generous whitespace and bold photography.
- Suggested colors are charcoal `#242526`, ink `#171717`, white `#FFFFFF`,
  off-white `#F4F3F0` and border `#DADAD7`. Use one restrained accent for
  interactive feedback. Reserve red for errors and green for success.
- Use a clean sans-serif typeface such as Inter. Use bold, tightly spaced
  headlines, readable 16 px body text and clear labels. Hero headlines can be
  72–96 px on desktop and 40–48 px on mobile.
- Product photography should use consistent portrait crops on light neutral
  backgrounds. Hero photography fills its panel edge to edge.
- Format prices in Vietnamese dong, for example `1.890.000 ₫`. Use realistic
  Vietnamese delivery details in examples.
- Design desktop frames at 1440 px wide and mobile frames at 390 px wide.
  Use a 12-column desktop grid, a single-column mobile flow, and two product
  columns on mobile where space allows.

## Shared components

### Header and footer

Use a slim light-gray utility bar above the main navigation, with a small
CommerceHub mark on the left and Stories, Join us and Sign in on the right.
Signed-in customers see Account, Orders and Sign out. Place the main wordmark
on the left, Shop all and the top-level categories in the center, and a rounded
Search field and Cart icon on the right.

Hovering or activating a category opens a full-width white mega menu below the
header. Show only the hovered parent, its “Shop all [parent]” link, and its
child categories. Do not show other parent categories in the open panel.
Underline the active navigation item and dim the page below the panel. Use
real catalog categories, such as Outerwear → Puffer Jackets and Fleece, and
Footwear → Trail Shoes and Running Shoes. Selecting a link opens the collection
filtered to that category. Parent selections include products in child categories.
Provide keyboard focus and Escape dismissal.

On mobile use a compact header with a visible Cart icon and menu button. The
menu includes search and expandable parent categories with child links. The
footer contains the wordmark and links to the collection and account.

### Component library

Create reusable buttons with primary, secondary, disabled and loading states;
text inputs with labels, helper text, focus and error states; select controls;
product cards; price text; quantity steppers; status labels; alerts; a modal
overlay; and pagination controls. Provide keyboard focus indicators, accessible
contrast and touch targets of at least 44 px.

## Screens

### 01 — Home

**Route** `/`

- Header and announcement strip, followed by a bold editorial masthead.
- Full-width hero split into a dark text panel and a large outdoor lifestyle
  image. Example headline “Go further. Make it yours.” Add a small collection
  label, description and “Shop the collection” button.
- Hero content comes from active, currently scheduled banners. If multiple
  banners exist, show Previous, Next and the current slide count. Use the
  fallback hero when no banner is available.
- Below the hero show “Your next favourites” and up to eight product cards.
  Each card includes image, product name and the lowest variant price.
- An active pop-up may appear as a centered dialog over a dimmed page. Include
  title, description, optional image, optional action link and a close button.
  Closing it or pressing Escape dismisses it for the current browser session.
- Show loading placeholders, catalog error feedback and an empty collection
  treatment. On mobile stack hero text above the image.

### 02 — Product collection

**Route** `/products`, optionally `?category={id}`

- Heading “Find your everyday” with a compact search input and category
  selector. The selector includes All categories and active categories.
- Search filters product names as the customer types. Category selection filters
  the displayed results and is reflected in the URL.
- Show result count and a four-column desktop product grid. Cards link to
  product detail and show image, name and lowest variant price. Show
  “Unavailable” when no variant price exists.
- Include loading, service error and no-results states. For no results offer
  “Clear search and category” as a recovery action.
- On mobile place controls above the two-column grid.

### 03 — Product detail

**Route** `/products/:slug`

- Desktop uses a large product image on the left and details on the right.
  Mobile places the image first. Include a link back to the collection.
- Show product name, description and selected variant price in VND.
- Provide a variant selector using the actual option values, for example
  “Size / M” or “Color / Olive”. Show the price of each combination. Products
  without options use “Standard”. The first available variant is selected
  initially.
- Include a positive whole-number quantity input and “Add to cart” button.
  Disable submission when no variant is available, quantity is invalid or
  the request is in progress. Show “Added to your cart” and a “View cart”
  link after success. Display errors beside the action.
- Customers must sign in before adding to the cart. Show a sign-in redirect
  transition when needed.
- Include loading and product unavailable states. Stock is validated by the
  services; show an availability error if the request is rejected.

### 04 — Cart

**Route** `/cart`. Use “Cart” consistently in the navigation, buttons and headings.

- Use a cart-table composition inspired by the supplied reference, with
  columns for product, unit price, quantity, total price and actions. Show one
  selectable row per cart variant with image, product name, selected option
  values, quantity, line total and availability message when needed.
- Provide minus and plus controls and a Remove action. Disable controls while
  updating and prevent decreasing below one. Prevent increasing an unavailable
  item.
- Include row checkboxes, select all, Remove selected and a promotion-code
  information row. A sticky bottom summary shows the selected item count,
  selected total and Checkout action. Selection determines which items are
  included in checkout.
- Voucher entry stays at checkout, where the current service validates it.
  Do not show invented voucher-redemption results on the cart screen.
- Empty state includes “Your cart is empty” and “Shop the collection”.
  Include loading, update error and unavailable-item variants.
- On mobile stack row details and controls while keeping the summary visible
  below the items.

### 05 — Checkout

**Route** `/checkout`

- Show the cart summary and a delivery form. Desktop may use a form column
  alongside a compact summary. Stack both on mobile.
- Required fields are full name, phone number, street address and city.
  Country is Vietnam in the current checkout flow.
- Optional voucher code input. Example `SAVE10`. Promotion eligibility and
  stock are validated after placing the order. Explain that the final
  discount is confirmed during order processing.
- Display VNPay as the payment method. Show a note that payment becomes
  available after validation. Use “Place order” as the primary action.
- Include field validation, submitting state, rejected order or voucher error,
  and empty-cart state. Preserve entered details on errors. Prevent duplicate
  submission while processing.
- Successful submission takes the customer to the order detail page. The
  checkout flow empties the cart after the order is created.

### 06 — Order detail and payment

**Route** `/my-orders/:orderId`

- Show a shortened order reference, current status and any cancellation reason.
- List purchased items with quantity and line totals. Show discount and grand
  total in VND. Use a clear status timeline with timestamps from tracking
  history.
- Include distinct frames for Submitted, Awaiting Validation, Stock Confirmed,
  Awaiting Payment, Confirmed, Shipped, Delivered, Completed and Cancelled.
  Support Failed and other returned statuses with readable labels. Show only
  the actions allowed for the current status.
- While Submitted, Awaiting Validation, Stock Confirmed or Awaiting Payment,
  refresh status automatically. Show a subtle processing indicator for
  validation and an explanation when payment is ready.
- When Awaiting Payment, show “Pay with VNPay”. The action opens the VNPay
  payment page. After returning, show the latest order status and any payment
  error from the service. Do not mark payment successful before confirmation.
- When Submitted or Awaiting Validation, show “Cancel order”. A confirmation
  dialog may explain the action before submission. Show cancellation errors
  and refresh the order after success.
- Provide “All orders” navigation, loading, missing-order and service-error
  states.

### 07 — Order history

**Route** `/my-orders`

- Show “Your orders” with a list of order references, placed dates, statuses
  and grand totals. Each row opens order detail.
- Include Previous and Next pagination with current page and disabled boundary
  states.
- Show an empty state with a link to the collection, a loading state, and an
  error state. Signed-out customers are directed to sign in.

### 08 — Sign in

**Route** `/login` and the hosted identity sign-in screen

- Design a compact centered CommerceHub sign-in entry screen with “Welcome
  back”, a short explanation, “Continue to sign in” and “Create an account”.
- The sign-in action redirects to the identity provider and returns to the
  originating page. Include redirect/loading and sign-in failure states.
- Include a matching hosted sign-in frame with username or email and password,
  using the identity provider's supported fields. Keep credentials on the
  identity provider screen.
- Show a success message when arriving from registration.

### 09 — Create account

**Route** `/register`

- Center a form with Full name, Email, Password and Confirm password.
- Password inputs require at least eight characters in the storefront form.
  Show a mismatch error, server validation errors and loading state.
- “Create account” submits registration. Show success and continue to sign in.
  If the service requires email confirmation, explain that requirement.
- Include a “Sign in” link for existing customers.

### 10 — Account

**Route** `/my-account`

- Show account name and email for signed-in customers.
- Provide “View orders” and “Sign out”. Signed-out visitors see a Sign in
  action. Include loading and user-information error states.
- Keep this screen focused on the account information currently available.

### 11 — Stories

**Route** `/news`

- Show a Stories or News heading, short introduction and a vertical list of
  editorial cards. Each card includes image, category, title, excerpt,
  publication date and reading time.
- “Read more” expands the article inline; “Show less” collapses it. Opening
  another article closes the previous one. Expanded content can link to the
  relevant shopping page.
- Use realistic articles about new products, footwear selection and promotions.
  Stack image and text on narrow screens.

### 12 — Page not found

**Route** unknown URL

- Show a centered 404, “Page not found”, a short explanation and “Go home”.
- Keep the same typography and button styling as the rest of the storefront.

## Prototype flows

1. Home → Collection → Product detail → Sign in if needed → Add to cart → Cart.
2. Cart → Checkout → Place order → Order detail → Awaiting Payment → VNPay →
   Order detail with updated status.
3. Order history → Order detail → Cancel order when allowed → Cancelled state.
4. Sign in → Create account → Registration success → Hosted sign in → Account.
5. Home pop-up → Dismiss or follow its link. Home banner → Collection.
6. Stories → Expand article → Follow its shopping link.

## Example content

Use a consistent sample catalog with Alpine Puffer Jacket (1.890.000 ₫),
Summit Trail Shoes (1.490.000 ₫), Field Day Backpack (890.000 ₫),
Everyday Trail Cap (290.000 ₫) and Steel Trail Bottle (350.000 ₫).
Categories include Outerwear, Footwear, Bags & Gear and Accessories.
Example voucher `SAVE10` offers 10% off eligible orders from 500.000 ₫.
Use a fictional customer such as Minh Nguyen and fictional delivery details.

## Scope and delivery

Generate a Figma page for foundations and components, a desktop screen page,
a mobile screen page and a prototype flow page. Include named variants for
loading, empty, error, success, disabled and signed-out states where relevant.
Use Auto Layout, reusable components and descriptive layer names.

The current scope has no customer wishlist, reviews, loyalty points, saved
addresses, card storage or live courier map. Do not add screens for these
features. Product ratings, brand showcases and other legacy mock UI should not
be treated as working customer features. The standalone order confirmation
route is currently a placeholder; use order detail as the post-checkout
destination.
