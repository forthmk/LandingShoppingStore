# 01 – Project Structure

```
OnlineShopping/
├─ CLAUDE.md                      rules summary for AI assistants (points here)
├─ docs/                          these codebase rules
├─ .github/workflows/             deploys the backend to MonsterASP.NET after a merge into main
├─ AureliaBackend/
│  ├─ AureliaBackend.sln
│  ├─ dotnet-tools.json           pins dotnet-ef (run `dotnet tool restore`)
│  └─ AureliaAtelier.Api/
│     ├─ Program.cs               DI registration, CORS, Swagger, middleware. No business logic.
│     ├─ appsettings.json         connection string, CORS origins
│     ├─ Controller/              one controller per resource + StoreControllerBase
│     ├─ Repository/              I<Name>Repository + <Name>Repository, Pricing, StoreException
│     ├─ Models/                  EF entities, grouped by area (Catalog.cs, Shopping.cs, Orders.cs)
│     │  └─ Dtos/                 request/response classes, grouped by area (*Dtos.cs)
│     └─ Data/
│        ├─ AppDbContext.cs       DbSets + all table configuration (Fluent API)
│        ├─ SeedData.cs           HasData seed rows
│        └─ Migrations/           generated only by `dotnet ef`. Do not hand-edit.
└─ AureliaFrontend/
   └─ aurelia-storefront/
      ├─ src/App.jsx              page composition and state
      ├─ src/components/          reusable UI pieces
      └─ src/services/            all API calls, one file per area
```

## Where new code goes

| You are adding… | Put it in |
|---|---|
| A new table | entity class in `Models/<Area>.cs`, a `DbSet` and configuration in `AppDbContext`, then a migration |
| A new endpoint | an action in the matching `Controller/<Name>Controller.cs`, with the logic in its repository |
| New business rules (prices, stock, discounts) | a repository, or a static helper in `Repository/` such as `Pricing.cs` |
| A request/response shape | `Models/Dtos/<Area>Dtos.cs` |
| A new API call from the UI | `src/services/<area>.js` |
| A reusable UI block | `src/components/<Name>.jsx` |

Do not create new top-level folders such as `Services/`, `Helpers/` or `Utils/` without first updating this file.
