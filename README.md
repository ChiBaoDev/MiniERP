# MiniERP Backend API

MiniERP is a backend Web API project built with ASP.NET Core for the VietProDev Backend Challenge roadmap. The project focuses on authentication, master data, inventory, purchase orders, sales orders, payments, reporting, and daily summary job simulation.

## Technologies

- ASP.NET Core 9 Web API
- C#
- Entity Framework Core
- PostgreSQL with Npgsql
- FluentValidation
- JWT Bearer Authentication
- Swagger / OpenAPI

## Project Structure

```text
BackendChallenge/
├── README.md
└── MiniERP.Api/
    ├── Common/
    ├── Controllers/
    ├── Data/
    ├── database/
    ├── DTOs/
    ├── Middleware/
    ├── Models/
    ├── Repositories/
    ├── Services/
    └── Validators/
```

## Configuration

The API intentionally does not keep local secrets in `appsettings.json`.

Required runtime configuration:

- `ConnectionStrings:DefaultConnection`
- `Jwt:Key`

The non-secret JWT metadata is kept in `MiniERP.Api/appsettings.json`:

```json
{
  "Jwt": {
    "Issuer": "MiniERP.Api",
    "Audience": "MiniERP.Client",
    "ExpiresInMinutes": 60
  }
}
```

If either the database connection string or JWT key is missing, the application fails fast at startup with a clear configuration error.

### Option 1: Configure with user secrets for local development

Run these commands from the `MiniERP.Api` project folder:

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=MiniERP;Username=postgres;Password=your-local-password"
dotnet user-secrets set "Jwt:Key" "your-local-development-jwt-secret-key-at-least-32-characters"
```

### Option 2: Configure with environment variables

PowerShell example:

```powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=MiniERP;Username=postgres;Password=your-local-password"
$env:Jwt__Key="your-local-development-jwt-secret-key-at-least-32-characters"
```

## Database Setup

Create a PostgreSQL database named `MiniERP`, then run the initialization script:

```text
MiniERP.Api/database/init.sql
```

For an existing local database created before the mentor-review fix branch, run the upgrade script instead of recreating the database:

```text
MiniERP.Api/database/commit2_upgrade_existing_db.sql
```

Optional index helper script for query/search/filter performance:

```text
MiniERP.Api/database/add_indexes.sql
```

## Run Project

From the repository root:

```powershell
dotnet restore .\MiniERP.Api\MiniERP.Api.csproj
dotnet build .\MiniERP.Api\MiniERP.Api.csproj
dotnet run --project .\MiniERP.Api\MiniERP.Api.csproj
```

Or from the API project folder:

```powershell
dotnet restore
dotnet build
dotnet run
```

Swagger URLs after startup:

```text
https://localhost:{port}/swagger
http://localhost:{port}/swagger
```

Health check endpoint:

```http
GET /api/health
```

Expected response:

```json
{
  "status": "success",
  "message": "MiniERP API is running"
}
```

## Authentication and Authorization

The API uses JWT Bearer authentication and role-based authorization policies.

| Policy                 | Roles                                             |
| ---------------------- | ------------------------------------------------- |
| `AdminOnly`          | `ADMIN`                                         |
| `StaffAccess`        | `ADMIN`, `STAFF`                              |
| `ManagerAccess`      | `ADMIN`, `MANAGER`                            |
| `AccountantAccess`   | `ADMIN`, `ACCOUNTANT`                         |
| `AuthenticatedRoles` | `ADMIN`, `STAFF`, `MANAGER`, `ACCOUNTANT` |

Main auth endpoints:

| Method   | Endpoint               | Description                       |
| -------- | ---------------------- | --------------------------------- |
| `POST` | `/api/auth/register` | Register a user                   |
| `POST` | `/api/auth/login`    | Login and receive JWT token       |
| `GET`  | `/api/auth/profile`  | Get current authenticated profile |

## Core API Areas

| Area            | Endpoints                                     |
| --------------- | --------------------------------------------- |
| Customers       | `/api/customers`                            |
| Suppliers       | `/api/suppliers`                            |
| Categories      | `/api/categories`                           |
| Units           | `/api/units`                                |
| Products        | `/api/products`                             |
| Inventory       | `/api/inventory`                            |
| Purchase Orders | `/api/purchase-orders`                      |
| Sales Orders    | `/api/sales-orders`                         |
| Payments        | `/api/sales-orders/{salesOrderId}/payments` |
| Reports         | `/api/reports/*`                            |
| Jobs            | `/api/jobs/daily-summary/run`               |

## Sales Order Confirm Transaction

When confirming a sales order, the system uses an EF Core database transaction so inventory deduction, stock transaction creation, and order status update are atomic.

```text
Begin Transaction
        │
Validate sales order status and active products
        │
Lock inventory row with SELECT ... FOR UPDATE
        │
Deduct inventory
        │
Insert stock transaction with reference and stock balance
        │
Conditionally update order status
        │
Commit
```

If any step fails, the transaction is rolled back:

```text
Rollback everything
```

This means no partial data is saved. Inventory, stock transactions, and order status are either all updated successfully or all reverted.

## Purchase Order Confirm Transaction

Purchase order confirmation follows the same atomic pattern:

```text
Begin Transaction
        │
Validate pending status and active products
        │
Conditionally update order status
        │
Lock or create inventory rows
        │
Increase inventory
        │
Insert stock transactions with purchase order reference
        │
Commit
```

Duplicate purchase order items for the same product are merged. If duplicate rows use different prices, validation rejects the request.

## Payment Transaction

Payment creation is transactional and status-aware:

```text
Begin Transaction
        │
Lock sales order row with SELECT ... FOR UPDATE
        │
Validate sales order is Confirmed or Completed
        │
Recalculate total paid inside the transaction
        │
Reject overpayment
        │
Insert payment
        │
Update sales order payment status
        │
Commit
```

Payment status values:

| Status      | Meaning                                                   |
| ----------- | --------------------------------------------------------- |
| `Unpaid`  | No payment has been recorded                              |
| `Partial` | Total paid is greater than zero and less than order total |
| `Paid`    | Total paid equals order total                             |

Allowed payment methods:

- `Cash`
- `Bank Transfer`

Concurrent overpayment protection is handled by locking the sales order row and recalculating the paid amount before insert.

## Business Rule Notes

- Pending purchase orders and sales orders can be cancelled.
- Confirmed purchase orders and confirmed sales orders are not cancelled in this version because reversing them requires explicit inventory reversal rules.
- Product delete uses soft delete when the product has inventory, purchase order items, sales order items, or stock transactions.
- Customer and supplier delete uses soft delete when there is related order history.
- Categories and units with product references are soft-deleted instead of hard-deleted.

## Mentor Review Fix Summary

This branch fixes the mentor feedback for Challenges 0-9 while keeping changes split into small reviewable commits.

### Already implemented before this fix branch

These items already existed in the project and were preserved:

- Global exception middleware for consistent error responses.
- Unique constraint handling for duplicate database values.
- Basic JWT authentication and role-based authorization.
- Login response includes role information.
- Basic pagination/listing for product, customer, purchase order, and sales order APIs.
- Basic inventory import/export and order confirmation flows.
- Reports and daily summary job simulation for the later challenge scope.

### Fixed in this branch

| Challenge   | Fix summary                                                                                                           |
| ----------- | --------------------------------------------------------------------------------------------------------------------- |
| Challenge 0 | Repository hygiene, local plan ignore rule, safer configuration posture                                               |
| Challenge 1 | Externalized connection string/JWT secret, audit fields, schema upgrade script, stock transaction balance fields      |
| Challenge 2 | Master data duplicate/not-found/conflict errors, soft delete/inactive filtering, supplier pagination/search           |
| Challenge 3 | Product cost/selling price model, active category/unit validation, soft delete for referenced product data            |
| Challenge 4 | Inventory transaction traceability, stock before/after, reason/note, stock transaction filters, row locking           |
| Challenge 5 | Common constants/custom exception model and consistent authorization/error behavior foundation                        |
| Challenge 6 | Purchase order duplicate item handling, atomic confirm, double-confirm protection, stock references                   |
| Challenge 7 | Sales order atomic confirm, oversell/double-confirm protection, explicit product active checks, stock references      |
| Challenge 8 | Payment transaction, persisted payment status, method validation, note persistence, concurrent overpayment protection |
| Challenge 9 | Query validators, max pagination limit, date range validation, no-tracking query review, index script polish          |

## Manual Test Evidence Checklist

Use this checklist after configuring the database and secrets.

### 1. Project startup

```powershell
dotnet build .\MiniERP.Api\MiniERP.Api.csproj
dotnet run --project .\MiniERP.Api\MiniERP.Api.csproj
```

Expected:

- Build succeeds with `0 Error(s)`.
- Application starts after user secrets or environment variables are configured.
- Swagger is available at `/swagger`.
- `GET /api/health` returns success.

### 2. Authentication

Test:

```http
POST /api/auth/register
POST /api/auth/login
GET /api/auth/profile
```

Expected:

- Register succeeds for a new email.
- Duplicate email is rejected.
- Login returns JWT token and role information.
- Profile requires a valid bearer token.

### 3. Master data APIs

Test list/search/pagination:

```http
GET /api/customers?search=test&page=1&limit=10
GET /api/suppliers?search=test&page=1&limit=10
GET /api/products?search=test&page=1&limit=10
```

Expected:

- Response uses consistent pagination metadata.
- `limit` greater than `100` is rejected by validation.
- Soft-deleted or inactive rows are not returned in normal list results.

Test duplicate handling:

```http
POST /api/customers
POST /api/suppliers
POST /api/products
```

Expected:

- Duplicate customer phone/email returns conflict.
- Duplicate supplier phone/email returns conflict.
- Duplicate product SKU returns conflict.

### 4. Inventory APIs

Test:

```http
POST /api/inventory/import
POST /api/inventory/export
GET /api/inventory/transactions?productId=1&page=1&limit=10
```

Expected:

- Import increases stock and writes stock transaction.
- Export decreases stock only when inventory remains non-negative.
- Stock transactions include reference type, stock before, stock after, reason, and note.
- Date range filter rejects `fromDate` greater than `toDate`.

### 5. Purchase order APIs

Test:

```http
POST /api/purchase-orders
POST /api/purchase-orders/{id}/confirm
POST /api/purchase-orders/{id}/cancel
```

Expected:

- Duplicate items for the same product are merged when price is the same.
- Duplicate items with different prices are rejected.
- Confirm changes status from `Pending` to `Confirmed` once.
- Re-confirming the same purchase order returns conflict.
- Confirm increases inventory and writes stock transactions referencing the purchase order.
- Only pending purchase orders can be cancelled.

### 6. Sales order APIs

Test:

```http
POST /api/sales-orders
POST /api/sales-orders/{id}/confirm
POST /api/sales-orders/{id}/cancel
```

Expected:

- Sales order creation validates active customer, active products, and enough inventory.
- Confirm changes status from `Pending` to `Confirmed` once.
- Re-confirming the same sales order returns conflict.
- Confirm deducts inventory and writes stock transactions referencing the sales order.
- Oversell is prevented by inventory row locking and stock validation.
- Only pending sales orders can be cancelled.

### 7. Payment APIs

Test:

```http
GET /api/sales-orders/{salesOrderId}/payments
POST /api/sales-orders/{salesOrderId}/payments
```

Valid request example:

```json
{
  "amount": 700000,
  "paymentMethod": "Bank Transfer",
  "note": "Pay remaining amount"
}
```

Expected:

- Payment is allowed only for `Confirmed` or `Completed` sales orders.
- Payment method must be `Cash` or `Bank Transfer`.
- Partial payment sets order payment status to `Partial`.
- Full payment sets order payment status to `Paid`.
- Overpayment returns validation error and does not insert a payment.
- Concurrent payment requests cannot overpay the same sales order.
- Payment note is saved and returned in the response.

### 8. Reports and daily summary job

Test:

```http
GET /api/reports/revenue?fromDate=&toDate=
GET /api/reports/inventory-low-stock
GET /api/reports/sales/export
POST /api/jobs/daily-summary/run
```

Expected:

- Report APIs are available for `ADMIN`, `MANAGER`, and `ACCOUNTANT`.
- `STAFF` cannot access report APIs.
- Daily summary job logs start, completion, and failure details.

## Repo Hygiene

The API project `.gitignore` excludes:

- Build outputs: `bin/`, `obj/`
- Local planning files: `plans/`
- Local environment files: `.env`
- Local IDE files and logs

Do not commit local secrets, local planning files, build output, or generated temporary files.

## Author

- Nguyen Chi Bao
