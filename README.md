# OnlineShopping – Aurelia Atelier

Online clothing store: an ASP.NET Core Web API (.NET 10, Entity Framework Core code-first, SQL Server)
and a React storefront (Vite + Tailwind).

- `AureliaBackend/` – store API, EF Core models, migrations and seed data (see its README)
- `AureliaFrontend/` – React storefront (see its README)
- `docs/` – **codebase rules: read before developing** (structure, naming, EF migrations, API and frontend conventions, PR checklist)

## Quick start (Windows, SQL Server Express)

```powershell
cd AureliaBackend
dotnet tool restore
dotnet ef database update --project AureliaAtelier.Api     # creates AureliaAtelierDB + tables + seed data
cd AureliaAtelier.Api; dotnet run --launch-profile http     # http://localhost:5080/swagger

cd ..\..\AureliaFrontend\aurelia-storefront
npm install; npm run dev                                    # http://localhost:5173
```

Edit the connection string in `AureliaBackend/AureliaAtelier.Api/appsettings.json` if your SQL Server
instance is not `.\SQLEXPRESS`. After changing a model:

```powershell
dotnet ef migrations add <Name> --project AureliaAtelier.Api --output-dir Data/Migrations
dotnet ef database update --project AureliaAtelier.Api
```
