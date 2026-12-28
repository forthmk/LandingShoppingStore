# Codebase Rules

These rules keep the OnlineShopping (Aurelia Atelier) code consistent. The backend layout comes from
the LeaveManagementApp project. **Read the file for the area you are changing before you write code,
and follow it.** If a rule needs to change, change it here in the same pull request as the code.

| File | Covers |
|---|---|
| [01-project-structure.md](01-project-structure.md) | Folders, what goes where |
| [02-backend-conventions.md](02-backend-conventions.md) | Controllers, repositories, models, DTOs, naming, errors |
| [03-database-ef-core.md](03-database-ef-core.md) | Code-first models, migrations, seed data, `dotnet ef` commands |
| [04-api-conventions.md](04-api-conventions.md) | Routes, response shape, status codes, security rules |
| [05-frontend-conventions.md](05-frontend-conventions.md) | React components, services, styling |
| [06-workflow-checklist.md](06-workflow-checklist.md) | Branches, commits, pull requests, the pre-merge checklist |
| [07-hosting.md](07-hosting.md) | Putting the store online: Vercel, MonsterASP.NET, PayPal, order emails |

## The short version

1. **Backend layers:** `Controller` → `Repository` (interface + class) → `AppDbContext`. Controllers hold no queries or business rules.
2. **Every response** is `{ success: true, data }` or `{ success: false, message }`.
3. **The database is code-first.** Change a model, then `dotnet ef migrations add`, then `dotnet ef database update`. Never edit tables by hand in HeidiSQL or SSMS, and never edit a migration that is already applied or merged.
4. **Money is `decimal`**, configured with `HasPrecision(18, 2)`, and totals are always calculated on the server.
5. **The frontend calls the API only through `src/services/*`.** Components never call `fetch` directly.
6. **Never store or send full card numbers or CVCs.**
7. **One feature = one `feature/<name>` branch = one pull request into `main`, which the owner merges.** Never push to `main` directly. The build must pass, and a new migration must apply cleanly to an empty database.
