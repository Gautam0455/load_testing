# Webosphere — AngularJS + .NET Framework 4.8 Web API + IIS + SQL Server

A full-stack **Webosphere** business operations replica built with **AngularJS 1.8.3**, **ASP.NET Web API 2 on .NET Framework 4.8 (IIS)**, and **Microsoft SQL Server**.

> **Scope note:** This repository contains **application/project code only** (no performance-testing scripts added).

## Tech Stack

- **Frontend:** AngularJS 1.8.3 (`ngRoute`, custom directives, HTTP auth interceptor, responsive sidebar & dashboard)
- **Backend:** ASP.NET Web API 2 on **.NET Framework 4.8** (IIS / IIS Express)
- **Authentication:** Dual **JWT Bearer token** + **HttpOnly session cookie** (`webosphere_session`) backed by `dbo.user_sessions` (supports Login, Logout, Active Sessions list, and Logout All)
- **Database:** Microsoft SQL Server / SQL Server Express (`System.Data.SqlClient`, parameterized queries, foreign keys, indexes, database name `load_testing`)

## Project Structure

```text
load_testing/
├── database/
│   ├── schema.sql                # Creates load_testing + 10 core CRUD tables + user_sessions, documents, integration_logs
│   └── seed.sql                  # Sample records for all modules + demo users + sample integration logs
├── backend/
│   ├── CoreOps.Api.sln           # Visual Studio solution
│   ├── NuGet.Config              # Package sources configuration
│   └── CoreOps.Api/
│       ├── CoreOps.Api.csproj    # .NET Framework 4.8 Web Application project
│       ├── Web.config            # SQL Server connection string, JWT/cookie config, upload limits, CORS
│       ├── App_Start/WebApiConfig.cs
│       ├── Infrastructure/       # DbHelper, PasswordHasher, TokenService (with jti), SessionCookieHelper, JwtAuthAttribute, ApiExceptionFilter
│       ├── Models/               # Entities.cs + WebosphereModels.cs
│       └── Controllers/
│           ├── AuthController.cs          # login, register, logout, logout-all, sessions, me
│           ├── DashboardController.cs     # health, dashboard/summary (DB-heavy aggregations)
│           ├── SearchController.cs        # global search across all 11 modules
│           ├── ReportsController.cs       # sales, invoices, inventory, tickets, employees + CSV/JSON export
│           ├── FilesController.cs         # upload, list, download, delete documents
│           ├── IntegrationsController.cs  # mock payment-verify, shipping-track, exchange-rates (cached), logs
│           └── ...                        # 10 full CRUD controllers (Users, Departments, Employees, Categories, Suppliers, Products, Customers, Orders, Invoices, Tickets)
└── frontend/
    ├── index.html                # AngularJS 1.8.3 SPA entry point
    ├── web.config                # IIS hosting configuration
    ├── server.js                 # Zero-dependency Node dev server (port 4200)
    ├── lib/                      # Local vendored angular.min.js & angular-route.min.js
    ├── css/styles.css            # Webosphere UI theme
    ├── js/
    │   ├── config.js             # API URL + all 10 CRUD module schemas
    │   ├── app.js                # Module, routes, authInterceptor, route guard, filters
    │   ├── services/             # auth.service.js, api.service.js, toast.service.js
    │   ├── directives/           # file-model.directive.js
    │   └── controllers/          # shell, auth, dashboard, crud, search, reports, files, integrations, sessions
    └── views/                    # HTML templates for every page
```

## Included Features & Routes

| Section | Route | API Endpoint |
|---|---|---|
| **Login** | `#/login` | `POST /api/auth/login` (returns JWT + sets HttpOnly cookie) |
| **Register** | `#/register` | `POST /api/auth/register` |
| **Dashboard** | `#/dashboard` | `GET /api/dashboard/summary` |
| **Global Search** | `#/search` | `GET /api/search?q=&module=&limit=` |
| **Reports & Exports** | `#/reports` | `GET /api/reports/{sales\|invoices\|inventory\|tickets\|employees}` & `/export/{type}?format=csv\|json` |
| **Documents & Files** | `#/files` | `GET /api/files`, `POST /api/files/upload`, `GET /api/files/{id}/download`, `DELETE /api/files/{id}` |
| **Integrations (Mock)** | `#/integrations` | `POST /api/integrations/payment-verify`, `POST /api/integrations/shipping-track`, `GET /api/integrations/exchange-rates`, `GET /api/integrations/logs` |
| **Active Sessions** | `#/sessions` | `GET /api/auth/sessions`, `POST /api/auth/logout`, `POST /api/auth/logout-all` |
| **10 CRUD Modules** | `#/users`, `#/departments`, `#/employees`, `#/categories`, `#/suppliers`, `#/products`, `#/customers`, `#/orders`, `#/invoices`, `#/tickets` | Full CRUD + lookup + search + pagination |

## Demo Login Credentials

- **Email:** `admin@coreops.local`
- **Password:** `Admin@123`

*(Other seeded accounts `priya@coreops.local`, `rohan@coreops.local`, `neha@coreops.local` also use `Admin@123`.)*

## Setup & Run Guide

### 1. Run SQL Server Scripts

Execute in order against `localhost\SQLEXPRESS`:

```powershell
sqlcmd -S "localhost\SQLEXPRESS" -E -i database\schema.sql
sqlcmd -S "localhost\SQLEXPRESS" -E -i database\seed.sql
```

*(Both scripts are idempotent and safe to re-run on an existing `load_testing` database.)*

### 2. Build & Run the .NET Framework 4.8 Web API

```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" backend\CoreOps.Api.sln /t:Restore,Build /p:Configuration=Debug
```

Open `backend/CoreOps.Api.sln` in Visual Studio 2022 and run via **IIS Express** (or deploy `backend/CoreOps.Api` to **IIS** with an Integrated .NET v4.0 application pool on `http://localhost:51500/`).

Health check: `GET http://localhost:51500/api/health`

### 3. Run the AngularJS Frontend

```powershell
cd frontend
npm.cmd install
npm.cmd start
```

Open **http://localhost:4200** in your browser (or deploy the `frontend/` folder directly as an **IIS** static site using the included `frontend/web.config`).
