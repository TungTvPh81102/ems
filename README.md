# EMS — Enterprise Management Platform · Phase 1: IT Warehouse

Enterprise-grade warehouse management platform built with **ASP.NET Core MVC (.NET 9)**, **EF Core**, and **SQL Server 2022**, following a clean, layered architecture designed to scale to 20,000+ employees, 100,000+ assets, and millions of stock movements over a 10+ year maintenance horizon.

The UI defaults to **Vietnamese** and can be switched to **English** and **中文 (Chinese)** at runtime.

> Scope of this repository is **Phase 1 only**: the Core/Shared platform schema plus the full **IT Warehouse** module. The dynamic form/workflow engine and additional enterprise modules are intentionally represented only as schema/hooks so future modules can be added without modifying existing tables.

## Features

- **Master data**: Warehouses → Zones → Shelves → Bin Locations, Stock Item Categories, Units of Measure, Stock Items (with batch/serial tracking modes, reorder levels, asset-conversion hook).
- **Warehouse documents** with a draft → post lifecycle: Goods Receipt, Goods Issue, Stock Transfer, Stock Adjustment, Inventory Count.
- **Immutable stock ledger** (`StockMovement`) plus a materialized `StockLevel` balance table for fast reads. All posting is centralized in `StockPostingService` with quantity validation.
- **Dashboard** with KPI cards, movement-trend and stock-by-category charts (Chart.js), recent movements and low-stock tables.
- **Read-only views**: Stock Levels, Stock Movements, Employees.
- **Localization**: Vietnamese (default), English, Chinese — switchable via a cookie; JSON resource files.
- **Modern enterprise UI**: Bootstrap 5, sidebar/topbar shell, dark/light theme, DataTables (server-side), Select2, SweetAlert2, Toastr.
- **Security & multi-tenancy**: cookie authentication behind a swappable provider abstraction, row-level tenancy via `CompanyId` with EF global query filters, soft delete, audit fields, and `rowversion` optimistic concurrency.

## Architecture

Clean, dependency-inverted layering:

| Project | Responsibility |
| --- | --- |
| `Ems.Domain` | Entities, enums, base types. No EF/ASP.NET dependencies. |
| `Ems.Application` | Service abstractions, DTOs, posting & dashboard services. |
| `Ems.Persistence` | EF Core `DbContext`, entity configurations, migrations, seed data, audit interceptor. |
| `Ems.Infrastructure` | Current-user service, password hashing, local authentication provider. |
| `Ems.Web` | ASP.NET Core MVC presentation layer (controllers, Razor views, assets). |

Key platform conventions:

- `bigint IDENTITY` primary keys by default.
- Every business table carries `Id, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, IsDeleted, DeletedDate, DeletedBy, RowVersion`.
- `Employee` has **zero dependency** on the auth mechanism; credentials/principals live in `UserAccount (Provider, ExternalId)`, so AD/Azure AD/LDAP/JWT can be swapped later without touching `Employee`.
- Soft delete is enforced with EF global query filters; audit fields are populated by an EF `SaveChanges` interceptor.

## Prerequisites

- [.NET SDK 9](https://dotnet.microsoft.com/download)
- SQL Server 2022 (a Docker container works well for local dev)

## Getting started

### 1. Start SQL Server (Docker example)

```bash
docker run -d --name ems-sql \
  -e "ACCEPT_EULA=Y" \
  -e "MSSQL_SA_PASSWORD=<your-strong-password>" \
  -p 1433:1433 \
  mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Configure the connection string

The committed `src/Ems.Web/appsettings.json` contains a **placeholder** password and never stores a real credential. Provide the real connection string via either:

- `src/Ems.Web/appsettings.Development.json` (git-ignored), or
- the environment variable `ConnectionStrings__DefaultConnection`.

Example `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=EmsDb;User Id=sa;Password=<your-strong-password>;TrustServerCertificate=True;Encrypt=False"
  }
}
```

### 3. Run

```bash
cd src/Ems.Web
ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile
```

On first start the app applies EF migrations and seeds demo data automatically, then listens on the configured URL (e.g. `http://localhost:5080`).

### Demo accounts

| Username | Password | Role |
| --- | --- | --- |
| `admin` | `Admin@123` | Administrator |
| `warehouse` | `Admin@123` | Warehouse operator |

> These are development-only demo credentials.

## Build & test

```bash
dotnet build
```

## EF Core migrations

Migrations live in `Ems.Persistence`. Design-time tooling reads `EMS_MIGRATIONS_CONNECTION`, or composes a local connection using the `MSSQL_SA_PASSWORD` env var:

```bash
export MSSQL_SA_PASSWORD=<your-strong-password>
dotnet ef migrations add <Name> \
  --project src/Ems.Persistence --startup-project src/Ems.Web
```

## Security notes

- No credentials are committed. `appsettings.Development.json` and `.env` files are git-ignored.
- The local SA password and demo account passwords are for development only and must not be used in production.
- Production deployments should supply configuration via environment variables or a secret store and configure Data Protection key persistence.
