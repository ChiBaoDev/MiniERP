
# MiniERP

MiniERP is a Backend Web API project built with ASP.NET Core as part of the VietProDev Backend Challenge.

## Technologies

- ASP.NET Core 9 Web API
- C#
- Swagger (OpenAPI)
- SQL Server (Coming Soon)

## Project Structure

```
MiniERP/
├── MiniERP.Api
└── MiniERP.sln
```

## Getting Started

### Clone repository

```bash
git clone https://github.com/ChiBaoDev/MiniERP.git
```

### Run project

```bash
cd MiniERP.Api
dotnet restore
dotnet run
```

### Swagger

```
https://localhost:xxxx/swagger
```

or

```
http://localhost:xxxx/swagger
```

## Sales Order Confirm Transaction

When confirming a Sales Order, the system uses an EF Core database transaction to make sure all related updates are atomic.

```text
Begin Transaction
        │
Update Inventory
        │
Insert Stock Transaction
        │
Update Order Status
        │
Commit
```

If any step fails, the transaction is rolled back:

```text
Rollback toàn bộ
```

This means no partial data is saved. Inventory, stock transactions, and order status are either all updated successfully or all reverted.

## Reports and Daily Summary Job

The reporting feature provides revenue, low-stock inventory, sales export, and a basic daily summary job simulation.

### Report APIs

Report APIs are handled by `ReportsController` and are protected for `ADMIN`, `MANAGER`, and `ACCOUNTANT` roles. `STAFF` cannot access report APIs.

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/reports/revenue?fromDate=&toDate=` | Returns revenue report by date range. |
| GET | `/api/reports/inventory-low-stock` | Returns products whose stock is below the low-stock threshold. |
| GET | `/api/reports/sales/export` | Exports sales report as `sales-report.csv`. |

### Daily Summary Job

The daily summary job is a basic background-job simulation. It is triggered manually by API for the challenge requirement.

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/api/jobs/daily-summary/run` | Runs the daily summary job. |

The job flow:

```text
POST /api/jobs/daily-summary/run
              ↓
JobsController
              ↓
DailySummaryJob
              ↓
ReportService
              ↓
ReportRepository
              ↓
Database
```

`DailySummaryJob` does not query the database directly. It calls `ReportService.GenerateDailySummary()`, and the service gets data from `ReportRepository`.

The summary includes:

- Total revenue today.
- Number of Sales Orders today.
- Number of Purchase Orders today.
- Number of Payments today.
- Number of low-stock products.

Logging behavior:

- Logs when the job starts: `Daily summary job started...`
- Logs when the job completes: `Daily summary job completed.`
- Logs errors with exception details: `Daily summary job failed.`

## Current Progress

- ✅ Challenge 0 - Project Setup

## Author

- Nguyen Chi Bao
