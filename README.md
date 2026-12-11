# Campus Equipment Inventory & Borrowing System

An ASP.NET Core MVC application for managing campus equipment, borrowers, and checkouts. The app uses EF Core with SQLite, server-side search and filters, and Bootstrap 5.

## Run locally

Requirements: .NET 11 SDK.

```powershell
cd CampusEquipmentInventory
dotnet restore
dotnet run
```

Open the local URL printed by `dotnet run`. SQLite creates `campus-inventory.db` on first launch and seeds sample categories, equipment, and two borrowers.

## Features

- Search equipment by item name or asset tag; filter by category and availability.
- Create, edit, and delete equipment. Equipment with borrowing history is retained and can be marked inactive.
- Record checkouts against a borrower name and student number. A student number identifies one borrower.
- Validate stock and update available quantities in the same database transaction as checkout or return.
- Search and filter active and returned borrowing records.
- Bootstrap layout with inventory, availability, and active loan summaries.

## Data model

- `Equipment` has ten fields, including a unique asset tag, quantity, available stock, category, unit cost, and active status.
- `Category` has many equipment items.
- `Borrower` has many borrowing records and a unique student number.
- `BorrowRecord` links one borrower to one equipment item and stores quantity, checkout date, and return status/date.

## Screenshots

Screenshots of the running inventory and borrowing pages and the main data/controller code are in [`Screenshots/`](Screenshots/).

## Activity branch workflow

The activity feature branch is `ZacariasDianaLoreanne`. Both it and `main` are pushed to the linked repository. The navbar/footer edits on each branch produced a content conflict in `CampusEquipmentInventory/Views/Shared/_Layout.cshtml`; the conflict was resolved and committed in the merge commit on `main`.
