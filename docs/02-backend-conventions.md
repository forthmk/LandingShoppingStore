# 02 – Backend Conventions (ASP.NET Core, .NET 10)

## Layers

```
HTTP → Controller → I<Name>Repository → AppDbContext (EF Core) → SQL Server
```

- **Controller:** routing, binding the request, and choosing the response. One line per action where possible:
  ```csharp
  [HttpGet("getAll")]
  public Task<IActionResult> GetAll([FromQuery] ProductQuery query) => Run(() => _repo.GetAllAsync(query));
  ```
  No `_db` and no LINQ in controllers.
- **Repository:** all EF queries and business rules. Each repository has an interface in the same file and is
  registered in `Program.cs`:
  ```csharp
  builder.Services.AddScoped<IProductRepository, ProductRepository>();
  ```
  Inject `AppDbContext` or another repository's interface. Never `new` up a repository.
- **AppDbContext** is scoped (the default for `AddDbContext`). Do not keep it in static fields or singletons.

## Naming

| Thing | Rule | Example |
|---|---|---|
| Namespaces | `AureliaAtelier.Api.<Folder>` | `AureliaAtelier.Api.Repository` |
| Entities | singular PascalCase | `Product`, `CartItem` |
| DbSets / tables | plural | `Products`, `CartItems` |
| Primary key | `Id` (int identity) | |
| Foreign key | `<Entity>Id` plus a navigation property | `ProductId`, `Product` |
| Public product key | `Code` (string, unique) | `aur-w-01` |
| Repository | `I<Name>Repository` / `<Name>Repository` | `ICartRepository` |
| Async methods | end in `Async` | `GetByCodeAsync` |
| DTOs | `<Thing>Dto`, `<Action>Request` | `CartDto`, `AddCartItemRequest` |
| Constants | static class of `const string` | `PaymentMethods.Card` |

Properties are PascalCase in C#. The JSON serializer turns them into camelCase for the frontend, so do not
use `snake_case` in new code.

## Entities vs DTOs

- Entities (`Models/`) are never returned from controllers. Map them to DTOs in the repository
  (`ToDto` static methods).
- DTOs are shaped for the client. The storefront expects `id` to be the product code, `image`, `reviews`, and so on.
- `Nullable` is enabled. Initialize strings with `= string.Empty` and lists with `= new()`.

## Errors

- Throw `StoreException("message for the shopper", statusCode)` for rule violations such as an invalid size,
  an empty bag or a missing product. The message is shown to the user, so write it as a full sentence.
- `StoreControllerBase.Run` turns a `StoreException` into `{ success: false, message }` with its status code.
  It logs any other exception and returns a generic 500. **Never return `ex.Message` from an unexpected exception.**

## Audit log

- Every repository method that changes something for `/api/admin/*` calls `IAuditRepository.RecordAsync` **before** its
  `SaveChangesAsync`, so the change and its entry are saved together. If the entry needs a new id, wrap both saves in a transaction.
- Write the summary as a full sentence without the actor ("Paused the discount Winter Sale."), and list old and new
  values as `AuditChange`. Never record passwords, tokens or invite links.

## Money and calculations

- Use `decimal` for every price and total, never `double` or `float`.
- Round with `Pricing.Round` (2 places, away from zero) so the server matches the UI.
- Shipping, tax and discount rules live only in `Repository/Pricing.cs`. Do not repeat the numbers elsewhere on the server.

## Async and queries

- Use `async`/`await` all the way down. Never call `.Result` or `.Wait()`.
- Use `AsNoTracking()` for read-only queries.
- Use `Include`/`ThenInclude` for navigations you will map, and `AsSplitQuery()` when there are several collections.
- Filter in the query (`Where` before `ToListAsync`), not in memory.
- For a transaction, use `_db.InTransactionAsync(async () => { ... })`, never `BeginTransactionAsync`. The database connection
  retries after a dropped connection, and EF Core refuses transactions it cannot run again. Load what you change inside it,
  and send emails after it.

## Emails

- Emails are sent only through an `I...EmailSender` in `Repository/`, after the data is saved. A sender logs failures and
  returns `false`; it never fails the shopper's request.
- A sender delivers through `IEmailService` (Gmail or Postmark), which throws when an email is not accepted.
- Templates are static classes in `Repository/` with an HTML and a text version. HTML-encode every value.

## Configuration

- Read connection strings from `ConnectionStrings:DefaultConnection`. Do not commit production secrets.
  Production uses the `ConnectionStrings__DefaultConnection` environment variable.
- The Gmail app password and the Postmark token are secrets: `dotnet user-secrets` locally, `Gmail__AppPassword` or
  `Postmark__ServerToken` in production.
- The PayPal secret is a secret too: `PayPal:ClientSecret` in user-secrets, `PayPal__ClientSecret` in production.
- Allowed CORS origins go in `Cors:AllowedOrigins`.
