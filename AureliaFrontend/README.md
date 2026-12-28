# Aurelia Atelier – Storefront (React)

Vite + React + Tailwind CSS storefront that talks to `AureliaBackend/AureliaAtelier.Api`.

```
aurelia-storefront/src/
├─ App.jsx                     the storefront (catalog, carousel, quick view, bag, checkout)
├─ components/EditorialImage.jsx
└─ services/                   one file per API area, like the Angular app's services/
   ├─ api.js                   fetch wrapper ({ success, data } responses)
   ├─ visitor.js               guest token kept in localStorage (identifies bag + wishlist)
   ├─ catalog.js  cart.js  wishlist.js  order.js
   └─ paypal.js                loads PayPal's buttons
```

## Run

Start the API first (see `AureliaBackend/README.md`), then:

```powershell
cd AureliaFrontend/aurelia-storefront
npm install
npm run dev
```

Open http://localhost:5173. The API URL defaults to `http://localhost:5080/api`; to change it,
copy `.env.example` to `.env.local` and edit `VITE_API_BASE_URL`.

What is stored in the database: the catalog is loaded from `Products`, the bag lives in
`Carts`/`CartItems`, saved pieces in `WishlistItems`, the promo code is checked against
`PromoCodes`, and checkout writes `Orders`/`OrderItems`.

Shoppers choose Cash on Delivery (`components/CashOnDelivery.jsx`) or PayPal's own buttons (`components/PayPalButtons.jsx`).
PayPal shows only when the API has PayPal credentials: see *Payments (Cash on Delivery and PayPal)* in `AureliaBackend/README.md`.

## Store admin

Open http://localhost:5173/#/admin and sign in with an admin account (in development
`admin@aurelia.local` / `Aurelia-Dev-2026!`; see `AureliaBackend/README.md`). Shoppers never sign in.
Each person sees the tabs their role allows (Owner, Product Manager or Marketing). From there staff can:

- **Discounts:** create a sale such as "Christmas Holiday Sale" 20% off the whole store (one-click preset),
  or a markdown on a department, a category or one product, with optional start and end dates; pause,
  resume or delete it. Storefront prices update with the strikethrough price and a "% off" label.
- **Products:** filter by category and department, add a new item (name, prices, images, sizes, colours),
  give one item its own discount, or delete an item from the store.
- **Orders (Owner, Product Manager):** see each order with its items and delivery address, and mark it Pending or
  For Delivery. The shopper is emailed on each change. If PayPal has not confirmed a payment yet, press Check payment.
- **Staff (owners):** invite someone by copying their one-time link, change a role, deactivate or reactivate an account.
- **Activity (owners):** see who changed what and when, filtered by area, date, person or item.
