# CoreOps — Angular + .NET Framework 4.7.2 Web Service + SQL Server

A full-stack business operations suite featuring **Login & Register authentication**, a **collapsible responsive sidebar menu**, and **10 complete CRUD modules** backed by a **.NET Framework 4.7.2 ASP.NET Web API 2** service and **SQL Server** database.

## Tech Stack

- **Frontend:** Angular 17 (Standalone Components, Signals, Reactive/Template Forms, HTTP Interceptor, Auth Guards)
- **Backend:** ASP.NET Web API 2 on **.NET Framework 4.7.2** (Visual Studio 2022 / IIS Express)
- **Authentication:** Custom pure-BCL HMAC-SHA256 JWT + PBKDF2-SHA256 salted password hashing
- **Database:** SQL Server / SQL Server Express (`System.Data.SqlClient`, parameterized queries, foreign keys, indexes)

## Project Structure

```text
Load-testing/
├── database/
│   ├── schema.sql                # Creates load_testing and all 10 relational tables (T-SQL)
│   └── seed.sql                  # Sample records for all 10 modules + demo users
├── backend/
│   ├── CoreOps.Api.sln           # Visual Studio solution
│   ├── NuGet.Config              # Package sources configuration
│   └── CoreOps.Api/
│       ├── CoreOps.Api.csproj    # .NET Framework 4.7.2 Web Application project
│       ├── Web.config            # SQL Server connection string, JWT secret, CORS settings
│       ├── App_Start/WebApiConfig.cs
│       ├── Infrastructure/       # DbHelper, PasswordHasher, TokenService, JwtAuthAttribute, ApiExceptionFilter
│       ├── Models/Entities.cs    # DTOs & validated request models
│       └── Controllers/          # AuthController + 10 full CRUD controllers
└── frontend/
    ├── package.json
    ├── angular.json
    └── src/
        ├── environments/environment.ts
        ├── styles.css
        └── app/
            ├── layout/shell.component.ts          # Responsive sidebar menu (10 modules) & topbar
            ├── shared/components/crud-page.component.ts
            ├── config/pages.config.ts
            └── pages/
                ├── auth/login.component.ts        # Login page
                ├── auth/register.component.ts     # Register page
                ├── users/                         # 1. Users CRUD
                ├── departments/                   # 2. Departments CRUD
                ├── employees/                     # 3. Employees CRUD
                ├── categories/                    # 4. Categories CRUD
                ├── suppliers/                     # 5. Suppliers CRUD
                ├── products/                      # 6. Products CRUD
                ├── customers/                     # 7. Customers CRUD
                ├── orders/                        # 8. Orders CRUD
                ├── invoices/                      # 9. Invoices CRUD
                └── tickets/                       # 10. Support Tickets CRUD
```

## Included Pages (All with Full CRUD)

| # | Sidebar Menu Page | Route | API Endpoint | Key Relationships |
|---|---|---|---|---|
| — | **Login** | `/login` | `POST /api/auth/login` | Issues Bearer JWT |
| — | **Register** | `/register` | `POST /api/auth/register` | Creates user & logs in |
| 1 | **Users** | `/users` | `/api/users` | Login accounts & roles |
| 2 | **Departments** | `/departments` | `/api/departments` | Divisions & budgets |
| 3 | **Employees** | `/employees` | `/api/employees` | FK → Departments |
| 4 | **Categories** | `/categories` | `/api/categories` | Product groupings |
| 5 | **Suppliers** | `/suppliers` | `/api/suppliers` | Vendor directory & ratings |
| 6 | **Products** | `/products` | `/api/products` | FK → Categories, Suppliers |
| 7 | **Customers** | `/customers` | `/api/customers` | CRM client directory |
| 8 | **Orders** | `/orders` | `/api/orders` | FK → Customers |
| 9 | **Invoices** | `/invoices` | `/api/invoices` | FK → Orders, Customers |
| 10 | **Support Tickets** | `/tickets` | `/api/tickets` | FK → Customers, Employees |

Every CRUD page supports:
- **Create** (validated modal form with dynamic foreign-key dropdowns)
- **Read** (paginated table, live debounced search, status filter, KPI summary cards, details modal)
- **Update** (edit modal prefilled with current values)
- **Delete** (confirmation modal with friendly foreign-key constraint handling)

## Demo Login Credentials

After importing `database/seed.sql`:

- **Email:** `admin@coreops.local`
- **Password:** `Admin@123`

*(Other seeded accounts `priya@coreops.local`, `rohan@coreops.local`, `neha@coreops.local` also use `Admin@123`.)*

## Setup & Run Guide

### 1. Import the SQL Server Database

Open **SQL Server Management Studio**, connect to `localhost\SQLEXPRESS`, then execute in order:

1. `database/schema.sql`
2. `database/seed.sql`

Or using `sqlcmd`:

```powershell
sqlcmd -S "localhost\SQLEXPRESS" -E -i database\schema.sql
sqlcmd -S "localhost\SQLEXPRESS" -E -i database\seed.sql
```

### 2. Configure & Run the .NET Framework 4.7.2 Web API

1. Open `backend/CoreOps.Api/Web.config` and confirm the `CoreOpsDb` connection string:
   ```xml
   <add name="CoreOpsDb"
        connectionString="Server=localhost\SQLEXPRESS;Database=load_testing;Integrated Security=True;TrustServerCertificate=True;"
        providerName="System.Data.SqlClient" />
   ```
   *(Update `JwtSecret` before deploying to production.)*
2. Open `backend/CoreOps.Api.sln` in **Visual Studio 2022** (or 2019).
3. Press **F5** (or run via IIS Express on `http://localhost:51500/`).

To build from the command line:

```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" backend\CoreOps.Api.sln /t:Restore,Build /p:Configuration=Debug
```

> **Note:** On this machine the `.NET Framework 4.7.2` targeting pack is installed (`v4.7.2`), which is the in-place supported 4.7.x release.

### 3. Run the Angular Frontend

Verify the API URL in `frontend/src/environments/environment.ts` matches your backend (`http://localhost:51500/api`), then run:

```powershell
cd frontend
npm.cmd install
npm.cmd start
```

Open **http://localhost:4200** in your browser. Unauthenticated users are redirected to `/login`; sign in with `admin@coreops.local` / `Admin@123` or click **Create an account** to register a new user.

## API Conventions

All resource endpoints (`/api/{resource}`) require `Authorization: Bearer <token>` and expose:

- `GET /api/{resource}?search=&status=&page=1&pageSize=10` → `{ items, totalCount, page, pageSize, stats }`
- `GET /api/{resource}/lookup` → `[{ id, label, extra }]`
- `GET /api/{resource}/{id}` → single record DTO
- `POST /api/{resource}` → creates record (`201 Created`)
- `PUT /api/{resource}/{id}` → updates record (`200 OK`)
- `DELETE /api/{resource}/{id}` → deletes record (`200 OK`, or `409 Conflict` if referenced by another table)
