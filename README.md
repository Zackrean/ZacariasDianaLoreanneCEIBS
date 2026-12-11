# Campus Equipment Inventory & Borrowing System

ASP.NET Core MVC app using Entity Framework Core, SQLite, LINQ, and Bootstrap 5.

## Run locally

Requirements: .NET 11 SDK.

```powershell
cd CampusEquipmentInventory
dotnet restore
dotnet run
```

On first launch, EF Core applies the migration to `campus-inventory-fa4.db`. The database has no seeded categories, equipment, borrowers, or borrowing records. Add a category first, then add equipment. To create a fresh database, stop the app and remove `CampusEquipmentInventory/campus-inventory-fa4.db` (and its `-shm` / `-wal` files), then launch it again.

## Requirements implemented

- Equipment model with the ten specified fields, data annotations, unique asset tags, and category relationship.
- Category management (create, read, update, delete) so the empty database can be populated through the UI.
- Equipment create, read, search/filter by item name or asset tag and category, update, and delete.
- Borrower and borrowing record relationships. Borrowing is blocked for equipment under repair or with insufficient stock; checkout deducts stock and return restores it.
- Bootstrap 5 cards, tables, and status badges.
- EF Core SQLite migration in `CampusEquipmentInventory/Migrations`.

## Submission screenshots

See [`Screenshots/`](Screenshots/) for source code, app behavior, and GitHub workflow evidence. The `fa4-*.png` screenshots show category/equipment creation, inventory read, search/filter, update, delete, stock validation, return, the pushed GitHub branches, and the merged layout conflict. `source-*.png` screenshots cover models, DbContext, controllers, Razor views, and the migration.

## GitHub workflow

Repository: `ZacariasDianaLoreanneCEIBS`. The `main` and `ZacariasDianaLoreanne` branches are pushed. Commit `4a8a78d` merges the feature branch into `main` and resolves the deliberate conflict in `CampusEquipmentInventory/Views/Shared/_Layout.cshtml`.
