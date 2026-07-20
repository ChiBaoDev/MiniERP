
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

## Current Progress

- ✅ Challenge 0 - Project Setup

## Author

- Nguyen Chi Bao
