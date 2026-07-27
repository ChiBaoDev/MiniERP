# MiniERP Backend API

MiniERP Backend API là dự án Web API cho bài VietProDev .NET Backend Challenge. Dự án mô phỏng phần backend của một hệ thống ERP nhỏ, tập trung vào quản lý master data, tồn kho, đơn mua hàng, đơn bán hàng, thanh toán, phân quyền, báo cáo và job tổng hợp hằng ngày.

## Mục lục

- [Giới thiệu project](#giới-thiệu-project)
- [Công nghệ sử dụng](#công-nghệ-sử-dụng)
- [Cấu trúc project](#cấu-trúc-project)
- [Cấu hình runtime](#cấu-hình-runtime)
- [Cách chạy local](#cách-chạy-local)
- [Cách chạy Docker](#cách-chạy-docker)
- [Database design](#database-design)
- [API document](#api-document)
- [Purchase order flow](#purchase-order-flow)
- [Sales order flow](#sales-order-flow)
- [Transaction handling](#transaction-handling)
- [Role & permission](#role--permission)
- [Report/background job](#reportbackground-job)
- [Dữ liệu test](#dữ-liệu-test)
- [Repo hygiene](#repo-hygiene)

## Giới thiệu project

MiniERP Backend API cung cấp các chức năng chính:

- Đăng ký, đăng nhập, lấy profile bằng JWT.
- Quản lý role và gán role cho user.
- Quản lý customers, suppliers, categories, units, products.
- Quản lý inventory import/export và lịch sử stock transactions.
- Quản lý purchase orders: tạo, xem danh sách, xem chi tiết, confirm, cancel.
- Quản lý sales orders: tạo, xem danh sách, xem chi tiết, confirm, cancel.
- Quản lý payments theo sales order.
- Báo cáo revenue, low-stock inventory, export sales CSV.
- Job tổng hợp số liệu hằng ngày.

Mục tiêu của project là thể hiện backend flow thực tế: validation, business rules, database transaction, role-based authorization, error handling thống nhất và Docker deployment.

## Công nghệ sử dụng

- ASP.NET Core 9 Web API.
- C#.
- Entity Framework Core.
- PostgreSQL.
- Npgsql Entity Framework Core Provider.
- FluentValidation.
- JWT Bearer Authentication.
- Swagger/OpenAPI.
- Docker.
- Docker Compose.

## Cấu trúc project

```text
BackendChallenge/
├── README.md
├── docker-compose.yml
└── MiniERP.Api/
    ├── Common/
    ├── Controllers/
    ├── Data/
    ├── database/
    ├── docs/
    ├── DTOs/
    ├── Middleware/
    ├── Models/
    ├── Repositories/
    ├── Services/
    ├── Validators/
    ├── Dockerfile
    ├── .dockerignore
    └── MiniERP.Api.csproj
```

Ý nghĩa các thư mục chính:

| Thư mục | Vai trò |
|---|---|
| `Common/` | Response wrapper, exception type, business constants, pagination response. |
| `Controllers/` | REST API endpoints. |
| `Data/` | EF Core DbContext và mapping database. |
| `database/` | SQL schema, seed data, upgrade script, index script. |
| `docs/` | API guide, Swagger document, database analysis, ERD. |
| `DTOs/` | Request/response models cho API. |
| `Middleware/` | Global exception middleware. |
| `Models/` | Entity models mapping với database tables. |
| `Repositories/` | Data access layer. |
| `Services/` | Business logic layer. |
| `Validators/` | FluentValidation validators. |

## Cấu hình runtime

Project không lưu secret thật trong `appsettings.json`.

Các cấu hình bắt buộc khi chạy app:

| Key | Ý nghĩa |
|---|---|
| `ConnectionStrings:DefaultConnection` | PostgreSQL connection string. |
| `Jwt:Key` | Secret key dùng để ký JWT. |

Thông tin JWT không nhạy cảm được giữ trong `MiniERP.Api/appsettings.json`:

```json
{
  "Jwt": {
    "Issuer": "MiniERP.Api",
    "Audience": "MiniERP.Client",
    "ExpiresInMinutes": 60
  }
}
```

Nếu thiếu connection string hoặc JWT key, app sẽ fail fast khi startup để tránh chạy sai cấu hình.

## Cách chạy local

### Yêu cầu local

- Cài .NET SDK 9.
- Cài PostgreSQL local.
- Tạo database tên `MiniERP`.

### Tạo database local

Tạo database `MiniERP` trong PostgreSQL local, sau đó chạy script schema:

```powershell
psql -U postgres -d MiniERP -f .\MiniERP.Api\database\init.sql
```

Chạy thêm index script:

```powershell
psql -U postgres -d MiniERP -f .\MiniERP.Api\database\add_indexes.sql
```

Seed dữ liệu test đầy đủ:

```powershell
psql -U postgres -d MiniERP -f .\MiniERP.Api\database\challenge11_test_data.sql
```

Nếu đang có database cũ theo schema cũ, có thể chạy upgrade script:

```powershell
psql -U postgres -d MiniERP -f .\MiniERP.Api\database\commit2_upgrade_existing_db.sql
```

### Cấu hình local bằng user secrets

Chạy trong thư mục `MiniERP.Api`:

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=MiniERP;Username=postgres;Password=your-local-password"
dotnet user-secrets set "Jwt:Key" "your-local-development-jwt-secret-key-at-least-32-characters"
```

Hoặc dùng environment variables bằng PowerShell:

```powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=MiniERP;Username=postgres;Password=your-local-password"
$env:Jwt__Key="your-local-development-jwt-secret-key-at-least-32-characters"
```

### Build và run local

Chạy từ root project:

```powershell
dotnet restore .\MiniERP.Api\MiniERP.Api.csproj
dotnet build .\MiniERP.Api\MiniERP.Api.csproj
dotnet run --project .\MiniERP.Api\MiniERP.Api.csproj
```

Hoặc chạy từ thư mục `MiniERP.Api`:

```powershell
dotnet restore
dotnet build
dotnet run
```

Sau khi app chạy, mở Swagger theo URL mà terminal hiển thị, thường là:

```text
https://localhost:{port}/swagger
http://localhost:{port}/swagger
```

Health check:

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

## Cách chạy Docker

Project đã có Docker setup gồm:

- `MiniERP.Api/Dockerfile`: build, publish và chạy API bằng .NET runtime image.
- `MiniERP.Api/.dockerignore`: loại bỏ `bin/`, `obj/` và file local khỏi Docker build context.
- `docker-compose.yml`: chạy PostgreSQL container và API container.
- `.env.example`: file mẫu cấu hình Docker/local, không chứa secret thật.

### Docker services

| Service | Vai trò | Healthcheck |
|---|---|---|
| `postgres` | PostgreSQL container dùng image `postgres:16`. | `pg_isready` kiểm tra database ready. |
| `minierp-api` | ASP.NET Core API container được build từ `MiniERP.Api/Dockerfile`. | Gọi `GET /api/health` bằng `curl`. |

`minierp-api` dùng `depends_on` với `condition: service_healthy`, vì vậy API chỉ start sau khi PostgreSQL container báo healthy.

### Cấu hình Docker bằng `.env`

`docker-compose.yml` không hard-code password/JWT secret. Trước khi chạy Docker, copy file mẫu:

```powershell
Copy-Item .\.env.example .\.env
```

Sau đó mở `.env` và đổi các giá trị secret:

| Biến | Ý nghĩa |
|---|---|
| `POSTGRES_USER` | Username PostgreSQL trong container. |
| `POSTGRES_PASSWORD` | Password PostgreSQL, phải đổi sang giá trị mạnh. |
| `POSTGRES_DB` | Database name. |
| `API_HTTP_PORT` | Port publish API ra máy host, mặc định 8080. |
| `ASPNETCORE_ENVIRONMENT` | Môi trường chạy API. |
| `REPORT_TIME_ZONE_ID` | Timezone report/job, mặc định `Asia/Ho_Chi_Minh`. |
| `JWT_KEY` | JWT signing key, phải dài tối thiểu 32 ký tự và không dùng default yếu. |

File `.env` thật đã được ignore bởi root `.gitignore`; chỉ commit `.env.example`.

### Cách Docker Compose khởi tạo database

Khi PostgreSQL volume mới/rỗng, Compose mount các script vào `/docker-entrypoint-initdb.d/` để PostgreSQL tự chạy theo thứ tự:

1. `MiniERP.Api/database/init.sql`: tạo schema và table.
2. `MiniERP.Api/database/add_indexes.sql`: tạo thêm index.
3. `MiniERP.Api/database/challenge11_test_data.sql`: seed data test đầy đủ.

Lưu ý: PostgreSQL chỉ tự chạy các file trong `/docker-entrypoint-initdb.d/` khi volume database chưa tồn tại. Nếu volume đã có dữ liệu, các script này không tự chạy lại. Khi schema đổi, dùng một trong hai cách:

- Reset volume Docker nếu chỉ là môi trường demo/dev.
- Dùng migration/upgrade script như `MiniERP.Api/database/commit2_upgrade_existing_db.sql` nếu cần giữ dữ liệu.

### Chạy Docker lần đầu

Mở Docker Desktop, tạo `.env`, sau đó chạy tại root project:

```powershell
docker compose up --build
```

Swagger Docker URL:

```text
http://localhost:8080/swagger
```

Health Docker URL:

```text
http://localhost:8080/api/health
```

### Chạy Docker ở background

```powershell
docker compose up -d --build
```

### Dừng Docker

```powershell
docker compose down
```

### Reset database Docker từ đầu

Cẩn thận: lệnh này xoá volume database và mất dữ liệu Docker database hiện tại.

```powershell
docker compose down -v
docker compose up --build
```

### Kiểm tra container và health status

```powershell
docker compose ps
```

Kỳ vọng có 2 container healthy/running:

- `minierp-api`.
- `minierp-postgres`.

Kiểm tra API health từ host:

```powershell
Invoke-RestMethod http://localhost:8080/api/health
```

### Vào PostgreSQL container

```powershell
docker exec -it minierp-postgres psql -U $env:POSTGRES_USER -d $env:POSTGRES_DB
```

Nếu đang dùng giá trị trong `.env.example`:

```powershell
docker exec -it minierp-postgres psql -U minierp -d minierp
```

Kiểm tra tables trong `psql`:

```sql
\dt
```

Thoát `psql`:

```sql
\q
```

### Xem logs

```powershell
docker compose logs -f minierp-api
docker compose logs -f postgres
```

### Docker evidence checklist cho mentor

Sau khi chạy Docker thật, chụp hoặc copy output các bước sau:

| Evidence | Command/URL | Expected |
|---|---|---|
| Compose build/run | `docker compose up --build` | API và PostgreSQL start thành công, không lỗi secret/config. |
| Container healthy | `docker compose ps` | `minierp-api` và `minierp-postgres` healthy/running. |
| API health OK | `Invoke-RestMethod http://localhost:8080/api/health` | Response success từ health API. |
| Swagger mở được | `http://localhost:8080/swagger` | Swagger UI load được. |
| DB connect OK | `docker exec -it minierp-postgres psql -U minierp -d minierp` | Vào được PostgreSQL và xem được tables bằng `\dt`. |
| Report API chạy được | `GET /api/reports/revenue?fromDate=2026-01-01&toDate=2026-12-31` | 200 với token role `ADMIN`, `MANAGER`, hoặc `ACCOUNTANT`. |

## Database design

Database dùng PostgreSQL và được thiết kế quanh các nhóm nghiệp vụ chính.

### Nhóm authentication/authorization

| Table | Ý nghĩa |
|---|---|
| `users` | Lưu user, email, password hash, full name, created time. |
| `roles` | Lưu role hệ thống. |
| `user_roles` | Bảng many-to-many giữa users và roles. |

### Nhóm master data

| Table | Ý nghĩa |
|---|---|
| `customers` | Khách hàng. |
| `suppliers` | Nhà cung cấp. |
| `categories` | Danh mục sản phẩm. |
| `units` | Đơn vị tính. |
| `products` | Sản phẩm, SKU, cost price, selling price, category, unit. |

Các bảng master data có hỗ trợ audit fields và soft delete fields như `is_active`, `is_deleted`, `created_at`, `updated_at`, `deleted_at` tuỳ bảng.

### Nhóm inventory

| Table | Ý nghĩa |
|---|---|
| `inventory` | Số lượng tồn kho hiện tại theo product. |
| `stock_transactions` | Lịch sử nhập/xuất kho, stock before/after, reference type/id, reason, note. |

### Nhóm purchase order

| Table | Ý nghĩa |
|---|---|
| `purchase_orders` | Header đơn mua hàng. |
| `purchase_order_items` | Chi tiết sản phẩm trong đơn mua hàng. |

### Nhóm sales order/payment

| Table | Ý nghĩa |
|---|---|
| `sales_orders` | Header đơn bán hàng, status và payment status. |
| `sales_order_items` | Chi tiết sản phẩm trong đơn bán hàng. |
| `payments` | Thanh toán theo sales order. |

### Database scripts

| File | Mục đích |
|---|---|
| `MiniERP.Api/database/init.sql` | Tạo schema chính. |
| `MiniERP.Api/database/add_indexes.sql` | Bổ sung indexes cho filter/search/report. |
| `MiniERP.Api/database/challenge11_test_data.sql` | Seed data test đầy đủ cho API hiện tại. |
| `MiniERP.Api/database/sample_data.sql` | Dữ liệu mẫu cơ bản. |
| `MiniERP.Api/database/commit2_upgrade_existing_db.sql` | Upgrade database cũ lên schema mới. |

ERD và phân tích database nằm trong:

- `MiniERP.Api/docs/erd.png`.
- `MiniERP.Api/docs/database_analysis.md`.

## API document

Swagger UI chạy tại:

- Local: `https://localhost:{port}/swagger` hoặc `http://localhost:{port}/swagger`.
- Docker: `http://localhost:8080/swagger`.

Tài liệu API có sẵn trong project:

- `MiniERP.Api/docs/swagger.md`.
- `MiniERP.Api/docs/swagger-challenge-02.json`.
- `MiniERP.Api/docs/api-test-guide.md`.

### API groups

| Nhóm API | Endpoint chính | Mô tả |
|---|---|---|
| Health | `GET /api/health` | Kiểm tra API đang chạy. |
| Auth | `POST /api/auth/register`, `POST /api/auth/login`, `GET /api/auth/profile` | Đăng ký, đăng nhập, profile. |
| Roles | `GET /api/roles`, `POST /api/users/{id}/roles` | Xem role, gán role. |
| Customers | `/api/customers` | CRUD khách hàng. |
| Suppliers | `/api/suppliers` | CRUD nhà cung cấp. |
| Categories | `/api/categories` | CRUD danh mục. |
| Units | `/api/units` | CRUD đơn vị tính. |
| Products | `/api/products` | CRUD sản phẩm. |
| Inventory | `/api/inventory` | Import/export kho, xem tồn kho, xem stock transactions. |
| Purchase Orders | `/api/purchase-orders` | Tạo, xem, confirm, cancel đơn mua. |
| Sales Orders | `/api/sales-orders` | Tạo, xem, confirm, cancel đơn bán. |
| Payments | `/api/sales-orders/{salesOrderId}/payments` | Tạo và xem thanh toán. |
| Reports | `/api/reports` | Revenue, low stock, sales export. |
| Jobs | `/api/jobs/daily-summary/run` | Chạy daily summary job thủ công. |

## Purchase order flow

Purchase order dùng cho nghiệp vụ nhập hàng từ supplier.

### Tạo purchase order

Endpoint:

```http
POST /api/purchase-orders
```

Luồng xử lý:

1. Kiểm tra supplier tồn tại và còn active.
2. Kiểm tra danh sách items không rỗng.
3. Kiểm tra product tồn tại và còn active.
4. Merge duplicate product items nếu cùng giá nhập.
5. Reject duplicate product nếu cùng product nhưng khác giá nhập.
6. Tạo purchase order với status `Pending`.

### Confirm purchase order

Endpoint:

```http
POST /api/purchase-orders/{id}/confirm
```

Luồng xử lý:

1. Bắt đầu database transaction.
2. Kiểm tra purchase order tồn tại.
3. Chỉ cho confirm nếu status đang là `Pending`.
4. Update status từ `Pending` sang `Confirmed` bằng conditional update để chống double confirm.
5. Group items theo product.
6. Lock hoặc tạo inventory row theo product.
7. Tăng inventory quantity.
8. Ghi stock transaction loại `IMPORT_STOCK`, reference type `PURCHASE_ORDER`.
9. Commit transaction.
10. Nếu lỗi ở bất kỳ bước nào thì rollback.

### Cancel purchase order

Endpoint:

```http
POST /api/purchase-orders/{id}/cancel
```

Chỉ purchase order đang `Pending` mới được cancel. Confirmed purchase order không được cancel trong version này vì cần rule đảo kho rõ ràng.

## Sales order flow

Sales order dùng cho nghiệp vụ bán hàng cho customer.

### Tạo sales order

Endpoint:

```http
POST /api/sales-orders
```

Luồng xử lý:

1. Kiểm tra customer tồn tại và còn active.
2. Kiểm tra danh sách items không rỗng.
3. Merge duplicate product items.
4. Kiểm tra product tồn tại và còn active.
5. Kiểm tra inventory hiện tại đủ hàng.
6. Lấy selling price từ database product, không tin giá từ client.
7. Tạo sales order với status `Pending` và payment status `Unpaid`.

### Confirm sales order

Endpoint:

```http
POST /api/sales-orders/{id}/confirm
```

Luồng xử lý:

1. Bắt đầu database transaction.
2. Kiểm tra sales order tồn tại.
3. Chỉ cho confirm nếu status đang là `Pending`.
4. Update status từ `Pending` sang `Confirmed` bằng conditional update để chống double confirm.
5. Group items theo product.
6. Lock inventory row bằng query update-safe.
7. Kiểm tra tồn kho đủ hàng ngay trong transaction.
8. Trừ inventory quantity.
9. Ghi stock transaction loại `EXPORT_STOCK`, reference type `SALES_ORDER`.
10. Commit transaction.
11. Nếu lỗi ở bất kỳ bước nào thì rollback.

### Cancel sales order

Endpoint:

```http
POST /api/sales-orders/{id}/cancel
```

Chỉ sales order đang `Pending` mới được cancel. Confirmed sales order không được cancel trong version này vì cần rule hoàn kho rõ ràng.

## Transaction handling

Project dùng transaction để bảo vệ các nghiệp vụ có nhiều bước ghi database.

### Nguyên tắc chung

Một nghiệp vụ quan trọng phải đảm bảo atomic:

- Hoặc tất cả thay đổi cùng thành công.
- Hoặc khi lỗi thì rollback toàn bộ.
- Không lưu dữ liệu nửa vời.

### Các flow có transaction

| Flow | Tác dụng transaction |
|---|---|
| Confirm purchase order | Update status, tăng inventory, ghi stock transactions cùng một transaction. |
| Confirm sales order | Update status, trừ inventory, ghi stock transactions cùng một transaction. |
| Create payment | Lock sales order, kiểm tra overpayment, insert payment, update payment status cùng một transaction. |

### Chống race condition

Project xử lý các lỗi cạnh tranh dữ liệu bằng các cách sau:

- Conditional status update: chỉ update từ `Pending` sang `Confirmed` hoặc `Cancelled` nếu trạng thái hiện tại vẫn đúng.
- Row lock inventory khi confirm order để tránh oversell.
- Row lock sales order khi tạo payment để tránh overpayment đồng thời.
- Recalculate total paid trong transaction trước khi insert payment.

### Payment transaction

Endpoint:

```http
POST /api/sales-orders/{salesOrderId}/payments
```

Luồng xử lý:

1. Kiểm tra amount lớn hơn 0.
2. Chuẩn hoá payment method.
3. Bắt đầu transaction.
4. Lock sales order row.
5. Chỉ cho payment nếu sales order là `Confirmed` hoặc `Completed`.
6. Tính order total từ sales order items.
7. Tính tổng đã thanh toán từ payments hiện có.
8. Reject nếu thanh toán mới làm tổng paid vượt order total.
9. Insert payment.
10. Update payment status của sales order thành `Unpaid`, `Partial` hoặc `Paid`.
11. Commit transaction.

Payment methods hợp lệ:

- `Cash`.
- `Bank Transfer`.

## Role & permission

Project dùng JWT Bearer Authentication và role-based authorization.

### Roles

Các role hợp lệ:

| Role | Ý nghĩa |
|---|---|
| `ADMIN` | Quản trị hệ thống, có quyền cao nhất. |
| `MANAGER` | Quản lý nghiệp vụ order/report. |
| `STAFF` | Nhân viên thao tác master data, inventory, order cơ bản. |
| `ACCOUNTANT` | Kế toán, thao tác payment và report. |

### Authorization policies

| Policy | Roles |
|---|---|
| `AdminOnly` | `ADMIN` |
| `StaffAccess` | `ADMIN`, `STAFF` |
| `ManagerAccess` | `ADMIN`, `MANAGER` |
| `AccountantAccess` | `ADMIN`, `ACCOUNTANT` |
| `ReportAccess` | `ADMIN`, `MANAGER`, `ACCOUNTANT` |
| `AuthenticatedRoles` | `ADMIN`, `STAFF`, `MANAGER`, `ACCOUNTANT` |

Role name và policy name được gom vào constants trong `MiniERP.Api/Common/BusinessConstants.cs` để tránh hard-code string rải rác trong controller/service.

### Role management API

| Endpoint | Quyền | Ghi chú |
|---|---|---|
| `GET /api/roles` | `AdminOnly` | Trả dữ liệu bằng response format chung `ApiResponse`. |
| `POST /api/users/{id}/roles` | `AdminOnly` | Endpoint này là replace role hiện tại của user bằng role mới, không phải append thêm role. |

Rule bảo vệ quyền quản trị:

- Không cho replace role nếu thao tác đó làm mất ADMIN cuối cùng trong hệ thống.
- Role input được validate bằng FluentValidation, chỉ nhận `ADMIN`, `STAFF`, `MANAGER`, `ACCOUNTANT`.
- Lỗi user không tồn tại trả 404, role không hợp lệ trả 400, conflict như mất ADMIN cuối cùng trả 409 qua custom exception.

Lưu ý JWT:

- Role nằm trong JWT claim nên token đã phát hành vẫn giữ quyền cũ đến khi hết hạn.
- Với production nên dùng token ngắn hạn kết hợp refresh token, security stamp/token version hoặc kiểm tra DB bổ sung ở API quan trọng.

### Permission summary

| Area | Permission |
|---|---|
| Auth register/login | Allow anonymous. |
| Auth profile | Authenticated user. |
| Roles management | `ADMIN`. |
| Inventory import/export/history | `ADMIN` hoặc `STAFF`. |
| Purchase order create | `ADMIN` hoặc `STAFF`. |
| Purchase order confirm | `ADMIN` hoặc `MANAGER`. |
| Sales order create | `ADMIN` hoặc `STAFF`. |
| Sales order confirm | `ADMIN` hoặc `MANAGER`. |
| Payments | `ADMIN` hoặc `ACCOUNTANT`. |
| Reports | `ADMIN`, `MANAGER`, `ACCOUNTANT`. |
| Daily summary job | `ADMIN`. |

### Tài khoản test

Sau khi seed `challenge11_test_data.sql`, có thể dùng các tài khoản:

| Email | Password | Role |
|---|---|---|
| `admin11@erp.com` | `P@ssw0rd123` | `ADMIN` |
| `manager11@erp.com` | `P@ssw0rd123` | `MANAGER` |
| `accountant11@erp.com` | `P@ssw0rd123` | `ACCOUNTANT` |
| `staff11@erp.com` | `P@ssw0rd123` | `STAFF` |
| `norole11@erp.com` | `P@ssw0rd123` | Không có role, dùng để test 403. |
| `rolechange11@erp.com` | `P@ssw0rd123` | `STAFF` ban đầu, dùng test assign role. |

## Report/background job

### Report APIs

| Endpoint | Mô tả |
|---|---|
| `GET /api/reports/revenue?fromDate=&toDate=` | Báo cáo doanh thu theo ngày. |
| `GET /api/reports/inventory-low-stock?threshold=` | Danh sách sản phẩm tồn kho thấp, cho phép truyền threshold. |
| `GET /api/reports/sales/export?fromDate=&toDate=` | Export sales report dạng CSV. |

Validation áp dụng cho report:

- `fromDate` phải nhỏ hơn hoặc bằng `toDate`.
- `threshold` phải lớn hơn hoặc bằng 0.
- Query report/export dùng read-only query với `AsNoTracking()` để giảm overhead tracking khi dữ liệu lớn.

Revenue report hiện là doanh thu theo đơn hàng, không phải doanh thu thực thu theo payment. Công thức đang tính tổng order items của sales orders có status:

- `Confirmed`.
- `Completed`.

Nếu cần báo cáo thực thu kế toán, nên tạo report riêng dựa trên bảng payments.

Low stock report dùng threshold mặc định là quantity nhỏ hơn 10. Có thể override bằng query:

```http
GET /api/reports/inventory-low-stock?threshold=5
```

Sales export trả về file CSV gồm order number, customer, total amount, payment status và created date. CSV export đã escape comma/quote/newline và sanitize CSV injection bằng cách prefix apostrophe cho cell text có nội dung bắt đầu bằng `=`, `+`, `-`, hoặc `@` khi mở bằng Excel.

### Daily summary job

Endpoint chạy job thủ công:

```http
POST /api/jobs/daily-summary/run
```

Trong version này, Daily Summary là manual trigger simulation qua API, chưa phải background job tự động hằng ngày. Nếu yêu cầu chạy tự động production, có thể nâng cấp sang `BackgroundService`, `IHostedService`, Hangfire hoặc Quartz.

Job tổng hợp trong ngày:

- Total sales orders.
- Total purchase orders.
- Total revenue.
- Total payments.
- Low stock products.

Job có log khi bắt đầu, khi hoàn thành và khi lỗi. Endpoint này yêu cầu role `ADMIN`.

Daily summary dùng timezone cấu hình qua key `Report:TimeZoneId`, mặc định là `Asia/Ho_Chi_Minh`. Có thể override bằng environment variable:

```powershell
$env:Report__TimeZoneId="Asia/Ho_Chi_Minh"
```

### Report test evidence checklist

Các case cần test và gửi mentor sau khi chạy API:

| Case | Endpoint/command | Expected |
|---|---|---|
| Revenue report success | `GET /api/reports/revenue?fromDate=2026-01-01&toDate=2026-12-31` | 200 và response `ApiResponse` có danh sách revenue theo ngày. |
| Revenue date invalid | `GET /api/reports/revenue?fromDate=2026-12-31&toDate=2026-01-01` | 400, message `fromDate must be less than or equal to toDate`. |
| Low stock default | `GET /api/reports/inventory-low-stock` | 200, dùng threshold mặc định 10. |
| Low stock custom threshold | `GET /api/reports/inventory-low-stock?threshold=5` | 200, dùng threshold 5. |
| Low stock invalid threshold | `GET /api/reports/inventory-low-stock?threshold=-1` | 400, message `threshold must be greater than or equal to 0`. |
| CSV export success | `GET /api/reports/sales/export?fromDate=2026-01-01&toDate=2026-12-31` | 200, response content type `text/csv`, có UTF-8 BOM. |
| Daily summary success | `POST /api/jobs/daily-summary/run` | 200 và log job completed. |
| Job/API fail evidence | Chạy khi thiếu DB hoặc sai connection string trong môi trường test riêng | Log error từ job/middleware, không lộ secret. |

## Dữ liệu test

File seed đầy đủ là:

```text
MiniERP.Api/database/challenge11_test_data.sql
```

File này tạo data phục vụ test:

- Auth và role-based authorization.
- CRUD master data.
- Inventory import/export/history.
- Purchase order confirm/cancel.
- Sales order confirm/cancel.
- Payment partial/full/overpayment.
- Revenue report.
- Low stock report.
- Sales export.
- Daily summary job.

Nếu muốn reset test data trong database đã có schema, chạy lại:

```powershell
psql -U postgres -d MiniERP -f .\MiniERP.Api\database\challenge11_test_data.sql
```

Với Docker container đang chạy:

```powershell
Get-Content -Raw -Path .\MiniERP.Api\database\challenge11_test_data.sql | docker exec -i minierp-postgres psql -v ON_ERROR_STOP=1 -U minierp -d minierp
```

## Repo hygiene

Không commit các file/thư mục sau:

- `bin/`.
- `obj/`.
- `.vs/`.
- `.env`.
- `.env.*` trừ `.env.example`.
- Local secrets.
- Local logs hoặc temporary files.

Root `.gitignore` chặn file môi trường thật và build output ở toàn repo. Docker build context đã được bảo vệ bằng `MiniERP.Api/.dockerignore` để tránh copy `bin/` và `obj/` từ Windows vào Linux container.

## Lệnh commit gợi ý cho Challenge 12

```powershell
git status --short
git add .gitignore .env.example README.md docker-compose.yml MiniERP.Api/Dockerfile
git commit -m "chore: externalize docker secrets and add container healthchecks"
```

## Author

- Nguyen Chi Bao
