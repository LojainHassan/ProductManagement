# Product Management

A production-style product catalog built with **ASP.NET Core Blazor**, **Onion Architecture**, **ASP.NET Identity**, and **SQL Server**.

The application manages categories and products behind authenticated access. Domain rules stay in the center of the solution, while persistence, Identity, and the UI remain replaceable outer layers.

---

## Highlights

- Onion Architecture with a strict inward dependency rule
- Blazor Web App using Razor Components and Interactive Server rendering
- ASP.NET Identity for registration, login, logout, lockout, and profile management
- Entity Framework Core with SQL Server migrations
- Cookie authentication and route-level authorization
- English and Arabic localization with a language switcher
- Right-to-left layout when Arabic is selected
- Seeded catalog data and a local development account

---

## Architecture

Dependencies point inward. The domain has no knowledge of EF Core, Identity, or the UI.

```text
Presentation   ProductManagement.Web
      │
      ▼
Infrastructure ProductManagement.Infrastructure
      │
      ▼
Application    ProductManagement.Application
      │
      ▼
Domain         ProductManagement.Domain
```

| Layer | Project | Responsibility |
| --- | --- | --- |
| Domain | `ProductManagement.Domain` | Entities, enums, domain exceptions, repository contracts |
| Application | `ProductManagement.Application` | DTOs, use-case services, account contracts |
| Infrastructure | `ProductManagement.Infrastructure` | EF Core, SQL Server, repositories, Identity stores |
| Presentation | `ProductManagement.Web` | Blazor UI, authentication cookies, HTTP pipeline |

### Dependency rules

- **Domain** depends on nothing else in the solution.
- **Application** depends only on Domain.
- **Infrastructure** implements Domain and Application contracts.
- **Web** composes the layers and hosts the user interface.

---

## Features

### Catalog

- Dashboard with product, category, and low-stock counts
- Product create, edit, delete, SKU uniqueness, and status tracking
- Category create, edit, and delete
- Protection against deleting a category that still has products

### Identity

- Registration with full name, email, and password confirmation
- Login with optional persistent cookie
- Logout through an antiforgery-protected POST
- User profile updates for name and phone number
- Password change for the signed-in user
- Account lockout after repeated failed sign-in attempts
- Automatic redirect of anonymous users to `/login`

### Localization

- English and Arabic user interface
- Language switcher on the login, registration, and main layouts
- Culture persisted in the `.AspNetCore.Culture` cookie
- Arabic pages render with `dir="rtl"`
- Localized Razor labels, navigation, statuses, validation, and error messages

---

## Technology stack

| Area | Choice |
| --- | --- |
| Runtime | .NET 11 |
| UI | ASP.NET Core Blazor Web App, Razor Components |
| Architecture | Onion Architecture |
| ORM | Entity Framework Core 11 |
| Database | SQL Server |
| Authentication | ASP.NET Identity with cookie authentication |
| Localization | ASP.NET Core request localization, `.resx` resources |
| Solution format | `.slnx` |

---

## Solution structure

```text
ProductManagement/
├── ProductManagement.slnx
├── README.md
└── src/
    ├── ProductManagement.Domain/
    │   ├── Common/
    │   ├── Entities/
    │   ├── Enums/
    │   ├── Exceptions/
    │   └── Interfaces/
    ├── ProductManagement.Application/
    │   ├── DTOs/
    │   ├── Interfaces/
    │   ├── Services/
    │   ├── ValidationMessages.resx
    │   └── ValidationMessages.ar.resx
    ├── ProductManagement.Infrastructure/
    │   ├── Identity/
    │   ├── Persistence/
    │   │   ├── Configurations/
    │   │   ├── Migrations/
    │   │   └── Seed/
    │   └── Repositories/
    └── ProductManagement.Web/
        ├── Components/
        │   ├── Account/
        │   ├── Layout/
        │   └── Pages/
        ├── Localization/
        ├── Resources/
        ├── Properties/
        └── wwwroot/
```

---

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB, SQL Server Express, or a full SQL Server instance
- Optional: EF Core CLI tools

```powershell
dotnet tool install --global dotnet-ef
```

Confirm the SDK:

```powershell
dotnet --version
```

---

## Getting started

Clone the repository and move to the solution root:

```powershell
git clone https://github.com/LojainHassan/ProductManagement.git
cd ProductManagement
git checkout feature/localization
```

Restore and build:

```powershell
dotnet restore ProductManagement.slnx
dotnet build ProductManagement.slnx
```

Run the web application:

```powershell
dotnet run --project src/ProductManagement.Web --launch-profile http
```

Then open [http://localhost:5023](http://localhost:5023).

On startup the application:

1. Applies pending EF Core migrations
2. Seeds catalog data if the database is empty
3. Seeds the local Identity account if it does not already exist

---

## Database

The default connection uses **SQL Server LocalDB**:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProductManagementDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Update `src/ProductManagement.Web/appsettings.json` and `appsettings.Development.json` if you use another SQL Server instance.

### Migrations

Migrations live in `src/ProductManagement.Infrastructure/Persistence/Migrations`.

Apply them manually when needed:

```powershell
dotnet ef database update `
  --project src/ProductManagement.Infrastructure/ProductManagement.Infrastructure.csproj `
  --startup-project src/ProductManagement.Web/ProductManagement.Web.csproj
```

Create a new migration after a model change:

```powershell
dotnet ef migrations add <MigrationName> `
  --project src/ProductManagement.Infrastructure/ProductManagement.Infrastructure.csproj `
  --startup-project src/ProductManagement.Web/ProductManagement.Web.csproj `
  --output-dir Persistence/Migrations
```

### Main tables

| Table | Purpose |
| --- | --- |
| `Categories` | Product categories |
| `Products` | Catalog items |
| `AspNetUsers` | Identity users |
| `AspNetRoles` | Identity roles |
| `AspNetUserRoles` | User-role assignments |
| `AspNetUserClaims` | User claims |
| `AspNetUserLogins` | External logins |
| `AspNetUserTokens` | Identity tokens |
| `__EFMigrationsHistory` | Applied migrations |

---

## Authentication

Identity is stored in SQL Server through `IdentityDbContext<ApplicationUser>`.

| Setting | Value |
| --- | --- |
| Login path | `/login` |
| Logout path | `/logout` |
| Password minimum length | 8 |
| Password rules | Uppercase, lowercase, and digit |
| Unique email | Required |
| Lockout threshold | 5 failed attempts |
| Lockout duration | 10 minutes |
| Cookie lifetime | 14 days, sliding expiration |

Catalog pages require an authenticated user. Login and registration remain anonymous.

### Local development account

This account is created only for local development:

| Field | Value |
| --- | --- |
| Email | `nina.v@example.com` |
| Password | `Admin123!` |

Change or remove this seed before any shared or production deployment.

---

## Application routes

| Route | Access | Description |
| --- | --- | --- |
| `/login` | Anonymous | Sign in |
| `/register` | Anonymous | Create an account |
| `/logout` | Authenticated POST | Sign out |
| `/` | Authenticated | Dashboard |
| `/products` | Authenticated | Product list |
| `/products/new` | Authenticated | Create a product |
| `/products/{id}` | Authenticated | Edit a product |
| `/categories` | Authenticated | Category management |
| `/profile` | Authenticated | Profile and password |
| `/culture/set` | Anonymous | Switch the UI language |

---

## Localization

The UI supports English and Arabic. The selected language is stored in a cookie and applied on the next request.

| Item | Value |
| --- | --- |
| Default culture | `en` |
| Supported cultures | `en`, `ar` |
| Cookie | `.AspNetCore.Culture` |
| English UI resources | `src/ProductManagement.Web/Resources/SharedResources.resx` |
| Arabic UI resources | `src/ProductManagement.Web/Resources/SharedResources.ar.resx` |
| Validation resources | `src/ProductManagement.Application/ValidationMessages.resx` |

Use the language switcher in the sidebar or on the authentication pages. Arabic switches the document direction to RTL.

To add a new UI string:

1. Add the key to both `.resx` files.
2. Read it in the Razor component with `IStringLocalizer<SharedResources>`.

---

## Configuration

| File | Purpose |
| --- | --- |
| `src/ProductManagement.Web/appsettings.json` | SQL Server connection string and logging |
| `src/ProductManagement.Web/appsettings.Development.json` | Development overrides |
| `src/ProductManagement.Web/Properties/launchSettings.json` | Local URLs |

Default local URLs:

- HTTP: `http://localhost:5023`
- HTTPS: `https://localhost:7443`

If Visual Studio reports that it cannot bind the HTTPS port, choose the `http` launch profile or assign another free port in `launchSettings.json`.

---

## Development notes

- Stop `ProductManagement.Web` before rebuilding if Visual Studio reports that a DLL is locked.
- Keep Domain free of EF Core and Identity references.
- Put new business rules in Domain or Application, not in Razor components.
- Add a migration whenever the SQL Server model changes.
- Keep English and Arabic resource keys in sync when changing Razor text.

---

## License

This repository does not currently declare a license.
