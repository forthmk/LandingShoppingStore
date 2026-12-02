# 05 – Frontend Conventions (React + Vite + Tailwind)

## Structure

- `src/services/` is the **only** place that talks to the API.
  - `api.js` holds `apiRequest()`, which unwraps `{ success, data }` and throws `ApiError(message)`.
  - Use one file per area (`catalog.js`, `cart.js`, `wishlist.js`, `order.js`), and export plain functions.
  - Shape conversions from the API to the UI live in the service (for example `toUiCart`).
- `src/components/` holds reusable pieces in PascalCase files (`EditorialImage.jsx`), one default-exported component each.
- `src/App.jsx` composes the page. When a section grows large (more than about 300 lines), move it to `components/`.

## State and data

- The server is the source of truth for the bag, the wishlist, promos and orders. After a change, set state from the API response, not from a guess. An optimistic update is fine if it is corrected from the response, as `toggleWishlist` does.
- Derived values (counts, filtered lists, totals for display) use `useMemo`. Do not store them in separate state.
- Show API errors to the user (the toast, or inline `formErrors`). Never fail silently on actions the user took.
- The guest token comes only from `services/visitor.js`.

## Styling

- Use Tailwind utility classes. Do not add new CSS files unless Tailwind cannot do it.
- Use the brand palette only:

| Token | Hex | Use |
|---|---|---|
| Obsidian | `#141414` | text, primary buttons |
| Ivory | `#FAF9F6` | page background |
| Gold | `#C8A97E` | accents, focus, highlights |
| Bronze | `#9B7B4F` | eyebrow labels, hover text |
| Stone border | `#E7E2D8` | card and panel borders |

- Headings use `font-serif`. Body text uses `font-sans`. Small uppercase labels use `tracking-[0.2em]` or wider.
- Every image goes through `EditorialImage` so broken images show the branded fallback.
- Layouts must work from 360px wide upward.

## Config

- The API URL comes from `VITE_API_BASE_URL` (see `.env.example`). Never hard-code another host.
- Before a pull request, run `npm run build` and `npm run lint`. Both must pass.
