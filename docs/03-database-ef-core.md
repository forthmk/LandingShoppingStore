# 03 – Database: EF Core Code-First

The C# models are the source of truth for the database. **HeidiSQL or SSMS are for viewing data only:
never create, alter or drop tables there.** Hand-made changes are not in a migration, so other developers'
databases will not get them.

## Setup (once per machine)

```powershell
cd AureliaBackend
dotnet tool restore                                         # installs the pinned dotnet-ef
dotnet ef database update --project AureliaAtelier.Api      # creates AureliaAtelierDB with all tables and seed data
```

## Changing the schema

1. Edit or add the entity in `Models/`.
2. Configure it in `AppDbContext.OnModelCreating`:
   - strings: `HasMaxLength(n)`, plus `IsRequired()` when they are mandatory
   - money: `HasPrecision(18, 2)`; rates: `HasPrecision(5, 4)`
   - unique business keys: `HasIndex(...).IsUnique()`
   - relationships: state `OnDelete` explicitly. Use `Cascade` only from parent to its own children
     (Order → OrderItems, Cart → CartItems). Use `Restrict` toward catalog tables, which avoids SQL Server
     "multiple cascade paths" errors and keeps order history safe.
3. Create the migration with a PascalCase name that describes the change:
   ```powershell
   dotnet ef migrations add AddProductStock --project AureliaAtelier.Api --output-dir Data/Migrations
   ```
4. **Read the generated `Up()` and `Down()`.** Check for unexpected drops or renames. A rename often shows up as a drop plus an add, which loses data. If it does, fix the model or use `RenameColumn`.
5. Apply it locally and check in HeidiSQL:
   ```powershell
   dotnet ef database update --project AureliaAtelier.Api
   ```
6. Commit the model change and **all three** migration files (`*_Name.cs`, `*_Name.Designer.cs`, `AppDbContextModelSnapshot.cs`) together.

## Rules

- **Never edit or delete a migration that has been applied to a shared database or merged to `main`.** Add a new migration instead.
- Before your migration is merged, you may undo it with `dotnet ef migrations remove`. If it was already applied, first run `dotnet ef database update <PreviousMigration>`.
- One migration per logical change. Do not mix unrelated table changes.
- After merging `main`, run `dotnet ef database update` again to pick up other developers' migrations.
- If two branches both add migrations, the second to merge must remove its migration, merge `main`, and add it again so the snapshot stays correct.
- `dotnet ef migrations has-pending-model-changes --project AureliaAtelier.Api` must report no changes before you open a pull request.

## Seed data (`Data/SeedData.cs`)

- Use it only for reference and demo data the app needs: departments, categories, the starting catalog and promo codes.
- Ids are fixed and must never be reused or renumbered. Add new rows with the next free Id.
- Values must be deterministic: use `SeededAt`, never `DateTime.UtcNow`, or every migration will show a change.
- Changing seed data also needs a migration.

## Useful commands

```powershell
dotnet ef migrations list   --project AureliaAtelier.Api
dotnet ef migrations script --project AureliaAtelier.Api --idempotent -o aurelia.sql   # for a DBA or production
dotnet ef database update 0 --project AureliaAtelier.Api                               # local reset (drops all tables)
```
