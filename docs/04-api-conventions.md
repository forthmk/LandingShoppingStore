# 04 – API Conventions

## Routes

- Base path: `/api/<resource>`, with the resource in lowercase singular: `product`, `cart`, `order`, `promo`, `wishlist`.
- Collection actions use the same verb names as LeaveManagementApp, such as `getAll` and `getById/{id}`.
- Guest-owned resources take the guest token in the route: `/api/cart/{token:guid}/items/{cartItemId:int}`.
- Add route constraints (`:guid`, `:int`) to typed parameters.
- HTTP verbs: `GET` reads, `POST` creates or performs an action, `PUT` replaces or sets a value, `DELETE` removes.

## Response shape (always)

```json
{ "success": true,  "data": { } }
{ "success": false, "message": "Size 'XXL' is not available for this piece." }
```

Inherit from `StoreControllerBase` and return `Run(...)` so every endpoint follows this.

| Status | When |
|---|---|
| 200 | success |
| 400 | validation or business-rule failure (`StoreException` default) |
| 401 | not signed in, or the sign-in is no longer valid |
| 403 | signed in, but the role does not allow it |
| 404 | the item does not exist (`new StoreException(msg, 404)`) |
| 500 | an unexpected error (generic message, logged on the server) |

## Security rules

- **Never trust totals or prices from the client.** The server reads prices from `Products` and calculates
  every total with `Pricing`.
- **Never accept, log or store full card numbers or CVCs.** Shoppers type them into PayPal's own form.
  An order keeps only the brand and last 4 digits.
- **An order is placed in only two ways:** PayPal confirms the payment (`OrderRepository.CapturePaymentAsync`), or the shopper chooses
  Cash on Delivery (`PlaceCashOnDeliveryAsync`), which is saved as `Due on delivery` and never as `Paid`. Add no other way,
  and never trust the browser's word that a payment succeeded.
- Endpoints that return personal data need a second factor: an order lookup needs the order's email.
  Do not add "list all orders" or customer endpoints without authentication.
- Staff endpoints (`/api/admin/*`) name who may use them with a constant from `Roles`, such as
  `[Authorize(Roles = Roles.ManageProducts)]`. Never write a role name as a string, and mirror a new rule in `canUse`
  in `src/services/admin.js` so the UI hides what the API refuses.
- Validate every request field you use: required fields, ranges (quantity 1–20) and allowed values.
- Do not return entity classes. Return DTOs only.

## Documenting

- Put a comment showing the HTTP verb and example route above each action, as the existing controllers do.
- Add new endpoints to the endpoint table in `AureliaBackend/README.md`.
- Swagger is available at `/swagger` in Development. Check new endpoints there.
