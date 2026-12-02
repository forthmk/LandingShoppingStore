# CLAUDE.md

This is the Aurelia Atelier online store: `AureliaBackend/` (ASP.NET Core .NET 10, EF Core code-first,
SQL Server) and `AureliaFrontend/aurelia-storefront/` (React, Vite, Tailwind).

**Before changing code, read `docs/README.md` and the docs file for the area you are touching, and follow them.**

Non-negotiables:
- **Every feature gets its own branch (`feature/<short-name>`, from an up-to-date `main`) and its own pull request into `main`.** Never push to `main` directly, and never merge your own pull request: the project owner reviews and merges. See `docs/06-workflow-checklist.md`.
- Backend layers are Controller → Repository (interface + class, registered in `Program.cs`) → `AppDbContext`. There are no queries in controllers.
- Responses are `{ success, data }` / `{ success: false, message }` via `StoreControllerBase.Run`.
- Schema changes are made in the model, then `dotnet ef migrations add <Name> --project AureliaAtelier.Api --output-dir Data/Migrations`, then `dotnet ef database update`. Never hand-edit applied migrations or the database.
- Money is `decimal`, and totals are calculated on the server (`Repository/Pricing.cs`).
- The frontend calls the API only through `src/services/*`.
- Never accept or store full card numbers or CVCs.
- Checks to run: `dotnet build` (in `AureliaBackend/`), `npm run build && npm run lint` (in the storefront).
