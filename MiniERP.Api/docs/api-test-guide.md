# Mini ERP - Hướng dẫn test toàn bộ API

File này hướng dẫn test toàn bộ API hiện có sau khi seed dữ liệu bằng `MiniERP.Api/database/challenge11_test_data.sql`.

## 1. Chuẩn bị database

Nếu database `MiniERP` chưa có bảng, chạy schema trước:

```powershell
psql -U postgres -d MiniERP -f .\MiniERP.Api\database\init.sql
```

Sau đó seed dữ liệu test đầy đủ:

```powershell
psql -U postgres -d MiniERP -f .\MiniERP.Api\database\challenge11_test_data.sql
```

Nếu dùng pgAdmin, mở Query Tool của database `MiniERP`, copy toàn bộ nội dung file `MiniERP.Api/database/challenge11_test_data.sql` rồi Execute.

Script seed có thể chạy lại nhiều lần để reset dữ liệu test.

## 2. Chạy API

Vì `Jwt:Key` không lưu trong `appsettings.json`, chạy kèm biến môi trường:

```powershell
$env:Jwt__Key="MiniERP_BackendChallenge_JwtSecretKey_2026_AtLeast32Characters"; dotnet run --project .\MiniERP.Api\MiniERP.Api.csproj
```

Swagger thường mở tại:

- `http://localhost:5180/swagger`
- `https://localhost:7231/swagger`

## 3. Tài khoản test

Mật khẩu chung: `P@ssw0rd123`

| Email                    | Role                | Dùng để test                                            |
| ------------------------ | ------------------- | ---------------------------------------------------------- |
| `admin11@erp.com`      | `ADMIN`           | Toàn quyền, roles, jobs, tất cả API theo policy        |
| `manager11@erp.com`    | `MANAGER`         | Confirm purchase/sales order, reports                      |
| `accountant11@erp.com` | `ACCOUNTANT`      | Payments, reports                                          |
| `staff11@erp.com`      | `STAFF`           | Inventory, tạo purchase/sales order                       |
| `norole11@erp.com`     | Không có role     | Test login được nhưng gọi API có role sẽ bị`403` |
| `rolechange11@erp.com` | `STAFF` ban đầu | Test đổi role bằng API admin                            |

## 4. Lấy token và test request bằng nhiều công cụ

Swagger chỉ là một cách test API. Có thể test cùng bộ endpoint trong file này bằng Swagger, Postman, Thunder Client/REST Client trong VS Code, `curl`, hoặc file `.http`.

### 4.1 Login để lấy token

API:

```http
POST /api/auth/login
```

Body ví dụ:

```json
{
  "email": "admin11@erp.com",
  "password": "P@ssw0rd123"
}
```

Kết quả trả về có `data.token`. Copy token này để gửi header `Authorization` cho các API cần đăng nhập.

### 4.2 Cách gửi token trong Swagger

Trong Swagger, bấm nút `Authorize` rồi nhập:

```text
Bearer <token>
```

Nếu Swagger chỉ yêu cầu token thuần, nhập riêng `<token>`.

### 4.3 Cách gửi token trong Postman hoặc Thunder Client

Chọn tab `Authorization`:

- Type: `Bearer Token`
- Token: dán giá trị `data.token` nhận được khi login

Hoặc thêm thủ công header:

```http
Authorization: Bearer <token>
Content-Type: application/json
```

### 4.4 Cách gửi token bằng `curl`

Ví dụ login:

```powershell
curl.exe -X POST "http://localhost:5180/api/auth/login" -H "Content-Type: application/json" -d "{\"email\":\"admin11@erp.com\",\"password\":\"P@ssw0rd123\"}"
```

Ví dụ gọi API cần token:

```powershell
curl.exe -X GET "http://localhost:5180/api/products" -H "Authorization: Bearer <token>"
```

Với API có body:

```powershell
curl.exe -X POST "http://localhost:5180/api/categories" -H "Content-Type: application/json" -d "{\"name\":\"Challenge 11 Category Created From Curl\"}"
```

### 4.5 Cách test bằng file `.http` trong VS Code

Có thể tạo request trong file `.http` hoặc dùng file có sẵn `MiniERP.Api/MiniERP.Api.http`.

Ví dụ:

```http
@baseUrl = http://localhost:5180
@token = paste_token_here

### Login
POST {{baseUrl}}/api/auth/login
Content-Type: application/json

{
  "email": "admin11@erp.com",
  "password": "P@ssw0rd123"
}

### Products
GET {{baseUrl}}/api/products
Authorization: Bearer {{token}}
```

### 4.6 Nhập request ở Postman/Thunder Client như thế nào?

Khi không dùng Swagger, mỗi API trong file này cần nhập theo 5 phần sau:

| Phần cần nhập | Nhập ở đâu trong Postman/Thunder Client | Cách điền                                                                                                      |
| ---------------- | ------------------------------------------- | ----------------------------------------------------------------------------------------------------------------- |
| Method           | Dropdown bên trái URL                     | Chọn`GET`, `POST`, `PUT`, hoặc `DELETE` đúng như tiêu đề API                                      |
| URL              | Ô URL                                      | Ghép`baseUrl` với endpoint, ví dụ `http://localhost:5180/api/products`                                    |
| Path param       | Ngay trong URL                              | Thay`{id}`, `{productId}`, `{salesOrderId}` bằng số ID thật, ví dụ `/api/products/5`                 |
| Query params     | Tab`Params` hoặc viết sau dấu `?`    | Ví dụ`search=C11`, `page=1`, `limit=10`; URL sẽ thành `/api/products?search=C11&page=1&limit=10`      |
| Headers          | Tab`Headers`                              | API có body cần`Content-Type: application/json`; API cần đăng nhập cần `Authorization: Bearer <token>` |
| Body             | Tab`Body` -> `raw` -> `JSON`          | Chỉ nhập với`POST`/`PUT` có body. Copy đúng JSON mẫu trong từng mục API                              |

Quy tắc nhanh:

- `GET` thường không có `Body`; nhập filter ở `Params`.
- `DELETE` thường không có `Body`; chỉ thay `{id}` trên URL.
- `POST`/`PUT` thường có `Body`; nhập JSON theo bảng thuộc tính bên dưới.
- Tên thuộc tính JSON dùng camelCase, ví dụ `categoryId`, `unitId`, `salesOrderId`.
- Thuộc tính có dấu `?` trong bảng là không bắt buộc; có thể bỏ hoặc để `null`.
- Thuộc tính kiểu `decimal` nhập số, không nhập dấu phẩy phân tách nghìn. Đúng: `700000`; sai: `700,000`.
- Thuộc tính ngày giờ có thể nhập dạng `2026-01-01` hoặc `2026-01-01T00:00:00`.

Ví dụ nhập một request `POST /api/products` trong Postman/Thunder Client:

- Method: `POST`
- URL: `http://localhost:5180/api/products`
- Authorization: `Bearer Token` rồi dán token của role được phép
- Headers: `Content-Type = application/json`
- Body -> raw -> JSON:

```json
{
  "name": "C11 Product Created From API",
  "sku": "C11-CREATED-FROM-API",
  "price": 123000,
  "categoryId": 1,
  "unitId": 1
}
```

### 4.7 Bảng thuộc tính cần nhập cho từng API

> Cột `Body JSON` là danh sách thuộc tính cần nhập trong tab `Body` khi API có body. Cột `Query Params` là thuộc tính nhập trong tab `Params`. Cột `Path Params` là phần cần thay trực tiếp trên URL.

| API                                           | Method     | Path Params          | Query Params                                                                                  | Body JSON cần nhập                                                                            | Ghi chú                                                                  |
| --------------------------------------------- | ---------- | -------------------- | --------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- |
| `/api/health`                               | `GET`    | Không               | Không                                                                                        | Không                                                                                          | Test API còn chạy không                                                |
| `/api/auth/register`                        | `POST`   | Không               | Không                                                                                        | `email` string, `password` string, `fullName` string?                                     | Không cần token                                                         |
| `/api/auth/login`                           | `POST`   | Không               | Không                                                                                        | `email` string, `password` string                                                           | Trả về`data.token`                                                    |
| `/api/auth/profile`                         | `GET`    | Không               | Không                                                                                        | Không                                                                                          | Cần`Authorization: Bearer <token>`                                     |
| `/api/roles`                                | `GET`    | Không               | Không                                                                                        | Không                                                                                          | Cần token`ADMIN`                                                       |
| `/api/users/{id}/roles`                     | `POST`   | `id` int           | Không                                                                                        | `role` string                                                                                 | `role` chỉ nên là `ADMIN`, `MANAGER`, `STAFF`, `ACCOUNTANT`  |
| `/api/categories`                           | `POST`   | Không               | Không                                                                                        | `name` string                                                                                 | Không cần token theo code hiện tại                                    |
| `/api/categories`                           | `GET`    | Không               | Không                                                                                        | Không                                                                                          | Lấy danh sách category và`id`                                        |
| `/api/categories/{id}`                      | `PUT`    | `id` int           | Không                                                                                        | `name` string                                                                                 | Thay`{id}` bằng ID thật                                               |
| `/api/categories/{id}`                      | `DELETE` | `id` int           | Không                                                                                        | Không                                                                                          | Thay`{id}` bằng ID thật                                               |
| `/api/units`                                | `POST`   | Không               | Không                                                                                        | `name` string                                                                                 | Không cần token theo code hiện tại                                    |
| `/api/units`                                | `GET`    | Không               | Không                                                                                        | Không                                                                                          | Lấy danh sách unit và`id`                                            |
| `/api/units/{id}`                           | `PUT`    | `id` int           | Không                                                                                        | `name` string                                                                                 | Thay`{id}` bằng ID thật                                               |
| `/api/units/{id}`                           | `DELETE` | `id` int           | Không                                                                                        | Không                                                                                          | Thay`{id}` bằng ID thật                                               |
| `/api/suppliers`                            | `POST`   | Không               | Không                                                                                        | `name` string, `email` string?, `phone` string?, `address` string?                      | `name` là chính; các field còn lại có thể bỏ nếu không test   |
| `/api/suppliers`                            | `GET`    | Không               | Không                                                                                        | Không                                                                                          | Lấy danh sách supplier và`id`                                        |
| `/api/suppliers/{id}`                       | `GET`    | `id` int           | Không                                                                                        | Không                                                                                          | Thay`{id}` bằng ID thật                                               |
| `/api/suppliers/{id}`                       | `PUT`    | `id` int           | Không                                                                                        | `name` string, `email` string?, `phone` string?, `address` string?                      | Cập nhật supplier                                                       |
| `/api/suppliers/{id}`                       | `DELETE` | `id` int           | Không                                                                                        | Không                                                                                          | Dùng supplier chưa bị order tham chiếu                                |
| `/api/customers`                            | `POST`   | Không               | Không                                                                                        | `name` string, `email` string?, `phone` string?, `address` string?                      | Cần token role hợp lệ                                                  |
| `/api/customers`                            | `GET`    | Không               | `search` string?, `page` int, `limit` int                                               | Không                                                                                          | Ví dụ`search=Challenge&page=1&limit=10`                               |
| `/api/customers/{id}`                       | `GET`    | `id` int           | Không                                                                                        | Không                                                                                          | Thay`{id}` bằng ID thật                                               |
| `/api/customers/{id}`                       | `PUT`    | `id` int           | Không                                                                                        | `name` string, `email` string?, `phone` string?, `address` string?                      | Cập nhật customer                                                       |
| `/api/customers/{id}`                       | `DELETE` | `id` int           | Không                                                                                        | Không                                                                                          | Dùng customer chưa bị order tham chiếu                                |
| `/api/products`                             | `POST`   | Không               | Không                                                                                        | `name` string, `sku` string, `price` decimal, `categoryId` int, `unitId` int          | Lấy`categoryId` từ `/api/categories`, `unitId` từ `/api/units` |
| `/api/products`                             | `GET`    | Không               | `search` string?, `categoryId` int?, `page` int, `limit` int                          | Không                                                                                          | Có thể chỉ nhập`page=1&limit=10`                                    |
| `/api/products/{id}`                        | `GET`    | `id` int           | Không                                                                                        | Không                                                                                          | Thay`{id}` bằng ID thật                                               |
| `/api/products/{id}`                        | `PUT`    | `id` int           | Không                                                                                        | `name` string, `sku` string, `price` decimal, `categoryId` int, `unitId` int          | Cập nhật product                                                        |
| `/api/products/{id}`                        | `DELETE` | `id` int           | Không                                                                                        | Không                                                                                          | Dùng product chưa bị inventory/order tham chiếu                       |
| `/api/inventory/import`                     | `POST`   | Không               | Không                                                                                        | `productId` int, `quantity` int                                                             | Cần token`ADMIN` hoặc `STAFF`                                       |
| `/api/inventory/export`                     | `POST`   | Không               | Không                                                                                        | `productId` int, `quantity` int                                                             | `quantity` không được lớn hơn tồn kho                            |
| `/api/inventory/products/{productId}`       | `GET`    | `productId` int    | Không                                                                                        | Không                                                                                          | Thay`{productId}` bằng ID product thật                                |
| `/api/inventory/transactions`               | `GET`    | Không               | Không                                                                                        | Không                                                                                          | Xem lịch sử nhập/xuất kho                                             |
| `/api/purchase-orders`                      | `POST`   | Không               | Không                                                                                        | `supplierId` int, `items` array gồm `productId` int, `quantity` int, `price` decimal | Cần token`ADMIN` hoặc `STAFF`                                       |
| `/api/purchase-orders`                      | `GET`    | Không               | `status` string?, `fromDate` DateTime?, `toDate` DateTime?, `page` int, `limit` int | Không                                                                                          | `status` ví dụ `Pending`, `Confirmed`, `Cancelled`              |
| `/api/purchase-orders/{id}`                 | `GET`    | `id` int           | Không                                                                                        | Không                                                                                          | Thay`{id}` bằng ID purchase order thật                                |
| `/api/purchase-orders/{id}/confirm`         | `POST`   | `id` int           | Không                                                                                        | Không                                                                                          | Cần token`ADMIN` hoặc `MANAGER`                                     |
| `/api/purchase-orders/{id}/cancel`          | `POST`   | `id` int           | Không                                                                                        | Không                                                                                          | Chỉ cancel order còn`Pending`                                         |
| `/api/sales-orders`                         | `POST`   | Không               | Không                                                                                        | `customerId` int, `items` array gồm `productId` int, `quantity` int, `price` decimal | Cần token`ADMIN` hoặc `STAFF`                                       |
| `/api/sales-orders`                         | `GET`    | Không               | `status` string?, `fromDate` DateTime?, `toDate` DateTime?, `page` int, `limit` int | Không                                                                                          | `status` ví dụ `Pending`, `Confirmed`, `Cancelled`              |
| `/api/sales-orders/{id}`                    | `GET`    | `id` int           | Không                                                                                        | Không                                                                                          | Thay`{id}` bằng ID sales order thật                                   |
| `/api/sales-orders/{id}/confirm`            | `POST`   | `id` int           | Không                                                                                        | Không                                                                                          | Cần token`ADMIN` hoặc `MANAGER`                                     |
| `/api/sales-orders/{id}/cancel`             | `POST`   | `id` int           | Không                                                                                        | Không                                                                                          | Chỉ cancel order còn`Pending`                                         |
| `/api/sales-orders/{salesOrderId}/payments` | `GET`    | `salesOrderId` int | Không                                                                                        | Không                                                                                          | Cần token`ADMIN` hoặc `ACCOUNTANT`                                  |
| `/api/sales-orders/{salesOrderId}/payments` | `POST`   | `salesOrderId` int | Không                                                                                        | `salesOrderId` int, `amount` decimal, `paymentMethod` string?, `note` string?           | Body`salesOrderId` có thể để `0`, controller lấy ID từ URL      |
| `/api/reports/revenue`                      | `GET`    | Không               | `fromDate` DateTime?, `toDate` DateTime?                                                  | Không                                                                                          | Cần token`ADMIN`, `MANAGER`, hoặc `ACCOUNTANT`                    |
| `/api/reports/inventory-low-stock`          | `GET`    | Không               | Không                                                                                        | Không                                                                                          | Cần token`ADMIN`, `MANAGER`, hoặc `ACCOUNTANT`                    |
| `/api/reports/sales/export`                 | `GET`    | Không               | `fromDate` DateTime?, `toDate` DateTime?                                                  | Không                                                                                          | Response là file CSV                                                     |
| `/api/jobs/daily-summary/run`               | `POST`   | Không               | Không                                                                                        | Không                                                                                          | Cần token`ADMIN`                                                       |

### 4.8 Mẫu body copy nhanh

#### Auth register

```json
{
  "email": "newuser11@erp.test",
  "password": "P@ssw0rd123",
  "fullName": "New User 11"
}
```

#### Auth login

```json
{
  "email": "admin11@erp.com",
  "password": "P@ssw0rd123"
}
```

#### Assign role

```json
{
  "role": "ACCOUNTANT"
}
```

#### Category hoặc unit

```json
{
  "name": "Challenge 11 Name From API"
}
```

#### Supplier hoặc customer

```json
{
  "name": "Challenge 11 Name From API",
  "email": "challenge11.name@erp.test",
  "phone": "0988999901",
  "address": "API Test Address"
}
```

#### Product

```json
{
  "name": "C11 Product Created From API",
  "sku": "C11-CREATED-FROM-API",
  "price": 123000,
  "categoryId": 1,
  "unitId": 1
}
```

#### Inventory import/export

```json
{
  "productId": 1,
  "quantity": 10
}
```

#### Purchase order

```json
{
  "supplierId": 1,
  "items": [
    {
      "productId": 1,
      "quantity": 3,
      "price": 150000
    }
  ]
}
```

#### Sales order

```json
{
  "customerId": 1,
  "items": [
    {
      "productId": 1,
      "quantity": 2,
      "price": 200000
    }
  ]
}
```

#### Payment

```json
{
  "salesOrderId": 0,
  "amount": 700000,
  "paymentMethod": "Bank Transfer",
  "note": "Pay remaining amount"
}
```

## 5. Cách lấy ID test

Vì ID là `SERIAL`, mỗi máy có thể khác nhau. Cách lấy ID nhanh nhất:

- Dùng API `GET` tương ứng bằng Swagger/Postman/Thunder Client/REST Client/`curl` rồi copy `id`.
- Hoặc chạy các câu SQL cuối file seed:

```sql
SELECT id, email, full_name FROM users WHERE email LIKE '%11@erp.com' ORDER BY id;
SELECT id, name, email FROM customers WHERE email LIKE 'challenge11.%@erp.test' ORDER BY id;
SELECT id, name, email FROM suppliers WHERE email LIKE 'challenge11.%@erp.test' ORDER BY id;
SELECT id, name, sku FROM products WHERE sku LIKE 'C11-%' ORDER BY id;
SELECT so.id, c.name, so.status, so.order_date FROM sales_orders so JOIN customers c ON c.id = so.customer_id WHERE c.email LIKE 'challenge11.%@erp.test' ORDER BY so.order_date DESC;
SELECT po.id, s.name, po.status, po.order_date FROM purchase_orders po JOIN suppliers s ON s.id = po.supplier_id WHERE s.email LIKE 'challenge11.%@erp.test' ORDER BY po.order_date DESC;
```

## 6. Quy ước role khi test

| Nhóm API                                            | Role được phép                                |
| ---------------------------------------------------- | ------------------------------------------------- |
| `api/auth/register`, `api/auth/login`            | Không cần token                                 |
| `api/auth/profile`                                 | Có token hợp lệ                                |
| `api/categories`, `api/units`, `api/suppliers` | Hiện tại không gắn`[Authorize]`             |
| `api/customers`, `api/products`                  | `ADMIN`, `STAFF`, `MANAGER`, `ACCOUNTANT` |
| `api/inventory/*`                                  | `ADMIN`, `STAFF`                              |
| Tạo purchase/sales order                            | `ADMIN`, `STAFF`                              |
| Confirm purchase/sales order                         | `ADMIN`, `MANAGER`                            |
| Cancel purchase/sales order                          | `ADMIN`, `STAFF`, `MANAGER`, `ACCOUNTANT` |
| Payments                                             | `ADMIN`, `ACCOUNTANT`                         |
| Roles                                                | `ADMIN`                                         |
| Reports                                              | `ADMIN`, `MANAGER`, `ACCOUNTANT`            |
| Jobs                                                 | `ADMIN`                                         |

## 7. Health API

### GET `/api/health`

Có thể test trước khi login.

Expected: API trả về trạng thái hoạt động.

## 8. Auth APIs

### POST `/api/auth/register`

Không cần token.

Body:

```json
{
  "email": "newuser11@erp.test",
  "password": "P@ssw0rd123",
  "fullName": "New User 11"
}
```

Expected: tạo user thành công. User mới chưa có role, nên login được nhưng gọi API yêu cầu role sẽ bị `403`.

### POST `/api/auth/login`

Body:

```json
{
  "email": "staff11@erp.com",
  "password": "P@ssw0rd123"
}
```

Expected: trả về token và danh sách role.

### GET `/api/auth/profile`

Cần token bất kỳ user đã login.

Expected: trả về thông tin user hiện tại.

## 9. Roles APIs

Dùng token `ADMIN`.

### GET `/api/roles`

Expected: trả về danh sách role:

```json
[
  "ADMIN",
  "MANAGER",
  "STAFF",
  "ACCOUNTANT"
]
```

### POST `/api/users/{id}/roles`

Lấy `id` của user `rolechange11@erp.com`, sau đó gọi:

```http
POST /api/users/{id}/roles
```

Body:

```json
{
  "role": "ACCOUNTANT"
}
```

Expected: user được đổi role. Sau khi đổi role, login lại `rolechange11@erp.com` để token mới chứa role mới.

Test lỗi:

```json
{
  "role": "INVALID_ROLE"
}
```

Expected: lỗi `400` với message `Invalid role`.

## 10. Categories APIs

Không cần token theo code hiện tại.

### POST `/api/categories`

Body:

```json
{
  "name": "Challenge 11 Category Created From API"
}
```

Expected: tạo category.

### GET `/api/categories`

Expected: thấy các category seed như `Challenge 11 Electronics`, `Challenge 11 Accessories`.

### PUT `/api/categories/{id}`

Dùng ID của `Challenge 11 CRUD Category`.

Body:

```json
{
  "name": "Challenge 11 CRUD Category Updated"
}
```

Expected: cập nhật thành công.

### DELETE `/api/categories/{id}`

Dùng ID của `Challenge 11 Delete Category` vì category này không bị product tham chiếu.

Expected: xóa thành công.

## 11. Units APIs

Không cần token theo code hiện tại.

### POST `/api/units`

Body:

```json
{
  "name": "Challenge 11 Unit Created From API"
}
```

### GET `/api/units`

Expected: thấy các unit seed như `Challenge 11 Piece`, `Challenge 11 Box`.

### PUT `/api/units/{id}`

Dùng ID của `Challenge 11 CRUD Unit`.

Body:

```json
{
  "name": "Challenge 11 CRUD Unit Updated"
}
```

### DELETE `/api/units/{id}`

Dùng ID của `Challenge 11 Delete Unit` vì unit này không bị product tham chiếu.

Expected: xóa thành công.

## 12. Suppliers APIs

Không cần token theo code hiện tại.

### POST `/api/suppliers`

Body:

```json
{
  "name": "Challenge 11 Supplier Created From API",
  "email": "challenge11.created.supplier@erp.test",
  "phone": "0977999901",
  "address": "API Test Address"
}
```

### GET `/api/suppliers`

Expected: thấy supplier seed.

### GET `/api/suppliers/{id}`

Dùng ID bất kỳ từ danh sách supplier.

### PUT `/api/suppliers/{id}`

Dùng ID của `Challenge 11 CRUD Supplier`.

Body:

```json
{
  "name": "Challenge 11 CRUD Supplier Updated",
  "email": "challenge11.crud.supplier.updated@erp.test",
  "phone": "0977111199",
  "address": "Updated Address"
}
```

### DELETE `/api/suppliers/{id}`

Dùng ID của `Challenge 11 Delete Supplier` vì supplier này không bị purchase order tham chiếu.

Expected: xóa thành công.

## 13. Customers APIs

Dùng token có role `ADMIN`, `STAFF`, `MANAGER`, hoặc `ACCOUNTANT`.

### POST `/api/customers`

Body:

```json
{
  "name": "Challenge 11 Customer Created From API",
  "email": "challenge11.created.customer@erp.test",
  "phone": "0988999901",
  "address": "API Test Address"
}
```

### GET `/api/customers`

Có thể test phân trang và search:

```http
GET /api/customers?search=Challenge&page=1&limit=10
```

### GET `/api/customers/{id}`

Dùng ID bất kỳ từ danh sách customer.

### PUT `/api/customers/{id}`

Dùng ID của `Challenge 11 CRUD Customer`.

Body:

```json
{
  "name": "Challenge 11 CRUD Customer Updated",
  "email": "challenge11.crud.customer.updated@erp.test",
  "phone": "0988111199",
  "address": "Updated Address"
}
```

### DELETE `/api/customers/{id}`

Dùng ID của `Challenge 11 Delete Customer` vì customer này không bị sales order tham chiếu.

Expected: xóa thành công.

## 14. Products APIs

Dùng token có role `ADMIN`, `STAFF`, `MANAGER`, hoặc `ACCOUNTANT`.

Trước khi tạo/cập nhật product, lấy `categoryId` và `unitId` từ `GET /api/categories`, `GET /api/units`.

### POST `/api/products`

Body mẫu, thay `categoryId` và `unitId` bằng ID thật:

```json
{
  "name": "C11 Product Created From API",
  "sku": "C11-CREATED-FROM-API",
  "price": 123000,
  "categoryId": 1,
  "unitId": 1
}
```

### GET `/api/products`

Test search, category filter, paging:

```http
GET /api/products?search=C11&page=1&limit=10
GET /api/products?categoryId=1&page=1&limit=10
```

### GET `/api/products/{id}`

Dùng ID bất kỳ từ danh sách product.

### PUT `/api/products/{id}`

Dùng ID của product `C11-UPDATE-PRODUCT`.

Body mẫu:

```json
{
  "name": "C11 Product Updated From API",
  "sku": "C11-UPDATE-PRODUCT-API",
  "price": 888000,
  "categoryId": 1,
  "unitId": 1
}
```

### DELETE `/api/products/{id}`

Dùng ID của product `C11-DELETE-PRODUCT` vì product này không bị order/inventory tham chiếu.

Expected: xóa thành công.

## 15. Inventory APIs

Dùng token `ADMIN` hoặc `STAFF`.

Dùng product `C11-INVENTORY-API` cho import/export.

### POST `/api/inventory/import`

Body:

```json
{
  "productId": 1,
  "quantity": 10
}
```

Expected: tồn kho tăng và tạo stock transaction `IMPORT_STOCK`.

### POST `/api/inventory/export`

Body:

```json
{
  "productId": 1,
  "quantity": 5
}
```

Expected: tồn kho giảm và tạo stock transaction `EXPORT_STOCK`.

Test lỗi: export số lượng lớn hơn tồn kho.

```json
{
  "productId": 1,
  "quantity": 999999
}
```

Expected: lỗi `Export quantity cannot exceed current inventory quantity`.

### GET `/api/inventory/products/{productId}`

Dùng ID của product `C11-INVENTORY-API`.

Expected: trả về quantity hiện tại.

### GET `/api/inventory/transactions`

Expected: thấy transaction seed và transaction mới sinh khi import/export/confirm order.

## 16. Purchase Orders APIs

### POST `/api/purchase-orders`

Dùng token `ADMIN` hoặc `STAFF`.

Lấy `supplierId` từ supplier `Challenge 11 Supplier A`, lấy `productId` từ product `C11-PO-API`.

Body:

```json
{
  "supplierId": 1,
  "items": [
    {
      "productId": 1,
      "quantity": 3,
      "price": 150000
    }
  ]
}
```

Expected: tạo PO trạng thái `Pending`.

### GET `/api/purchase-orders`

Dùng token role bất kỳ trong `ADMIN`, `STAFF`, `MANAGER`, `ACCOUNTANT`.

Test filter:

```http
GET /api/purchase-orders?page=1&limit=10
GET /api/purchase-orders?status=Pending&page=1&limit=10
GET /api/purchase-orders?fromDate=2026-01-01&toDate=2030-12-31&page=1&limit=10
```

### GET `/api/purchase-orders/{id}`

Dùng ID purchase order bất kỳ.

### POST `/api/purchase-orders/{id}/confirm`

Dùng token `ADMIN` hoặc `MANAGER`.

Dùng old pending PO của supplier `Challenge 11 PO Confirm Supplier`.

Expected:

- PO chuyển sang `Confirmed`.
- Inventory product `C11-PO-API` tăng.
- Có stock transaction `IMPORT_STOCK`.

### POST `/api/purchase-orders/{id}/cancel`

Dùng token role bất kỳ trong `ADMIN`, `STAFF`, `MANAGER`, `ACCOUNTANT`.

Dùng old pending PO của supplier `Challenge 11 PO Cancel Supplier`.

Expected: PO chuyển sang `Cancelled`.

## 17. Sales Orders APIs

### POST `/api/sales-orders`

Dùng token `ADMIN` hoặc `STAFF`.

Lấy `customerId` từ customer `Challenge 11 Customer A`, lấy `productId` từ product `C11-SO-API`.

Body:

```json
{
  "customerId": 1,
  "items": [
    {
      "productId": 1,
      "quantity": 2,
      "price": 200000
    }
  ]
}
```

Lưu ý: service dùng giá từ product trong database, field `price` trong request không quyết định giá bán.

Expected: tạo SO trạng thái `Pending`.

### GET `/api/sales-orders`

Dùng token role bất kỳ trong `ADMIN`, `STAFF`, `MANAGER`, `ACCOUNTANT`.

Test filter:

```http
GET /api/sales-orders?page=1&limit=10
GET /api/sales-orders?status=Pending&page=1&limit=10
GET /api/sales-orders?fromDate=2026-01-01&toDate=2030-12-31&page=1&limit=10
```

### GET `/api/sales-orders/{id}`

Dùng ID sales order bất kỳ.

### POST `/api/sales-orders/{id}/confirm`

Dùng token `ADMIN` hoặc `MANAGER`.

Dùng old pending SO của customer `Challenge 11 Sales Confirm Customer`.

Expected:

- SO chuyển sang `Confirmed`.
- Inventory product `C11-SO-API` giảm.
- Có stock transaction `EXPORT_STOCK`.

### POST `/api/sales-orders/{id}/cancel`

Dùng token role bất kỳ trong `ADMIN`, `STAFF`, `MANAGER`, `ACCOUNTANT`.

Dùng old pending SO của customer `Challenge 11 Sales Cancel Customer`.

Expected: SO chuyển sang `Cancelled`.

## 18. Payments APIs

Dùng token `ADMIN` hoặc `ACCOUNTANT`.

Dùng old confirmed SO của customer `Challenge 11 Payment Customer`.

Seed sẵn:

- Total amount: `1,000,000`
- Paid: `300,000`
- Còn có thể thanh toán thêm tối đa: `700,000`

### GET `/api/sales-orders/{salesOrderId}/payments`

Expected: thấy payment seed `300,000`, status `PARTIAL`.

### POST `/api/sales-orders/{salesOrderId}/payments`

Body:

```json
{
  "salesOrderId": 0,
  "amount": 700000,
  "paymentMethod": "Bank Transfer",
  "note": "Pay remaining amount"
}
```

Lưu ý: `salesOrderId` trong body sẽ bị controller set lại theo route, nên có thể để `0`.

Expected: tạo payment mới và status thành `PAID`.

Test lỗi vượt tổng tiền:

```json
{
  "salesOrderId": 0,
  "amount": 999999999,
  "paymentMethod": "Cash",
  "note": "Should fail"
}
```

Expected: lỗi `Total paid amount cannot exceed sales order total amount`.

## 19. Reports APIs

Dùng token `ADMIN`, `MANAGER`, hoặc `ACCOUNTANT`.

Nên test reports ngay sau khi seed và trước khi chạy API mutating như confirm/import/export/payment để expected ổn định.

### GET `/api/reports/revenue`

Test toàn bộ:

```http
GET /api/reports/revenue
```

Test hôm nay:

```http
GET /api/reports/revenue?fromDate=<today 00:00>&toDate=<today 23:59>
```

Expected hôm nay:

- Revenue chỉ tính order `Confirmed` và `Completed`.
- `18,900,000 + 5,750,000 = 24,650,000`
- `TotalOrders = 2`

### GET `/api/reports/inventory-low-stock`

Expected có 3 product:

- `C11 Laptop Pro` quantity `8`
- `C11 Mechanical Keyboard` quantity `5`
- `C11 USB-C Hub` quantity `0`

### GET `/api/reports/sales/export`

Expected: tải file `sales-report.csv`.

Test date range:

```http
GET /api/reports/sales/export?fromDate=2026-01-01&toDate=2030-12-31
```

CSV có các cột:

```text
OrderNumber,Customer,TotalAmount,PaymentStatus,CreatedDate
```

## 20. Jobs API

Dùng token `ADMIN`.

### POST `/api/jobs/daily-summary/run`

Expected ngay sau khi seed:

```json
{
  "totalSalesOrders": 4,
  "totalPurchaseOrders": 2,
  "totalRevenue": 24650000,
  "totalPayments": 2,
  "lowStockProducts": 3
}
```

Tên property có thể được serialize theo cấu hình mặc định của ASP.NET Core, thường là camelCase.

## 21. Test phân quyền nhanh

### Không gửi token

Gọi:

```http
GET /api/products
```

Expected: `401 Unauthorized`.

### Token user không có role

Login `norole11@erp.com`, gọi:

```http
GET /api/products
```

Expected: `403 Forbidden`.

### Token staff gọi API manager

Login `staff11@erp.com`, gọi:

```http
POST /api/sales-orders/{id}/confirm
```

Expected: `403 Forbidden`.

### Token manager gọi API staff-only

Login `manager11@erp.com`, gọi:

```http
POST /api/inventory/import
```

Expected: `403 Forbidden`.

### Token accountant gọi payment

Login `accountant11@erp.com`, gọi:

```http
GET /api/sales-orders/{salesOrderId}/payments
```

Expected: thành công.

## 22. Thứ tự test khuyến nghị

1. Chạy seed `MiniERP.Api/database/challenge11_test_data.sql`.
2. Chạy API bằng command có `Jwt__Key`.
3. Test `GET /api/health`.
4. Login đủ 4 role và lưu token.
5. Test auth/profile.
6. Test roles bằng admin.
7. Test GET/list toàn bộ master data.
8. Test reports và daily summary trước khi mutate data.
9. Test CRUD category/unit/supplier/customer/product.
10. Test inventory import/export.
11. Test create/confirm/cancel purchase order.
12. Test create/confirm/cancel sales order.
13. Test payment.
14. Test lại reports/job nếu muốn xem số liệu thay đổi sau nghiệp vụ.
15. Nếu muốn quay lại expected ban đầu, chạy lại seed.
