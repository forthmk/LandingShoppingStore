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
