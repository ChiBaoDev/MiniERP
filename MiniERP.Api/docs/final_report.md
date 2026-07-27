# MiniERP Final Report

## Project Overview

MiniERP Backend API is a small ERP backend system built for the VietProDev .NET Backend Challenge roadmap. The project focuses on core backend skills through a practical business domain: authentication, role-based authorization, master data management, inventory, purchase orders, sales orders, payments, reports, background job simulation, and Docker deployment.

The system is structured as an ASP.NET Core Web API with layered responsibilities:

- Controllers expose REST API endpoints.
- DTOs define request and response contracts.
- Validators enforce input rules.
- Services contain business logic.
- Repositories handle database access.
- Entity Framework Core maps C# models to PostgreSQL tables.
- Middleware standardizes API error responses.

The final project can run locally with PostgreSQL or through Docker Compose with two containers: one API container and one PostgreSQL container.

## Challenges Completed

The project completed the main backend challenge areas:

1. Project setup and repository hygiene.
2. PostgreSQL database schema design for MiniERP.
3. Master data APIs for customers, suppliers, categories, units, and products.
4. Inventory import/export with stock transaction history.
5. Authentication with JWT.
6. Role-based authorization for ADMIN, MANAGER, STAFF, and ACCOUNTANT.
7. Purchase order creation, confirmation, cancellation, and stock import flow.
8. Sales order creation, confirmation, cancellation, and stock export flow.
9. Payment handling with partial/full payment status.
10. Transaction handling for inventory and payment consistency.
11. Reports for revenue, low-stock products, and sales export.
12. Daily summary background job simulation.
13. Swagger/OpenAPI documentation.
14. Dockerfile for building and running the API.
15. Docker Compose setup for API and PostgreSQL.
16. Project documentation in README.
17. Final report documentation.

## Technologies Used

The project uses the following technologies:

- .NET 9.
- ASP.NET Core Web API.
- C#.
- Entity Framework Core.
- PostgreSQL.
- Npgsql Entity Framework Core Provider.
- FluentValidation.
- JWT Bearer Authentication.
- Swagger/OpenAPI.
- Docker.
- Docker Compose.
- PowerShell for local development commands.
- Git for version control.

## Lessons Learned

Key lessons learned during the project:

- How to design relational database tables for a real business domain.
- How to separate API layers into controllers, services, repositories, DTOs, validators, and models.
- How to use PostgreSQL with Entity Framework Core.
- How to protect sensitive runtime configuration by using environment variables or user secrets.
- How to implement JWT authentication and role-based authorization.
- How to validate business rules before writing data to the database.
- How to use database transactions for multi-step business operations.
- How to prevent inconsistent inventory data during purchase order and sales order confirmation.
- How to prevent payment overpayment by locking and recalculating data inside a transaction.
- How to standardize API responses and error handling.
- How to expose API documentation with Swagger.
- How to containerize an ASP.NET Core API with Dockerfile.
- How to run multiple services with Docker Compose.
- How Docker volumes preserve PostgreSQL data.
- Why PostgreSQL image versions should be pinned instead of using latest.
- Why .dockerignore is important to avoid copying local bin/obj build artifacts into Docker images.

## Future Improvements

Possible improvements for future versions:

- Add EF Core migrations instead of relying only on SQL scripts.
- Add automated unit tests and integration tests.
- Add CI/CD pipeline for build, test, and Docker image validation.
- Add refresh token support for authentication.
- Add password reset/change password flow.
- Add more detailed audit logging for create/update/delete actions.
- Add user management APIs for admin users.
- Add order completion flow after confirmation.
- Add inventory reversal rules for cancelling confirmed purchase orders or sales orders.
- Add scheduled background jobs with a real job scheduler such as Hangfire or Quartz.NET.
- Add structured logging and monitoring.
- Add API versioning.
- Add rate limiting.
- Add production-ready Docker configuration with environment-specific secrets.
- Add database backup and restore instructions.
