-- ==========================================
-- Challenge 11: Full API Test Data
-- Mini ERP Database
-- PostgreSQL
-- ==========================================
-- Purpose:
-- - Seed enough data to test all currently implemented APIs:
--   Auth, Roles, Categories, Units, Suppliers, Customers, Products,
--   Inventory, Purchase Orders, Sales Orders, Payments, Reports, Jobs.
-- - Keep Challenge 11 report/job expected results stable before mutating data.
--
-- Test login accounts:
-- - admin11@erp.com      / P@ssw0rd123 / ADMIN
-- - manager11@erp.com    / P@ssw0rd123 / MANAGER
-- - accountant11@erp.com / P@ssw0rd123 / ACCOUNTANT
-- - staff11@erp.com      / P@ssw0rd123 / STAFF
-- - norole11@erp.com     / P@ssw0rd123 / no role, useful for 403 tests
-- - rolechange11@erp.com / P@ssw0rd123 / STAFF initially, useful for role assignment test
--
-- Notes:
-- - Revenue report counts only Sales Orders with status Confirmed or Completed.
-- - Low stock report uses Inventory quantity < 10.
-- - Mutating APIs will change expected report/job results. Rerun this script to reset data.
-- - This script is safe to rerun: it removes previous Challenge 11 seed rows first.
-- ==========================================

BEGIN;

-- =========================
-- CLEAN PREVIOUS CHALLENGE 11 DATA
-- =========================

DELETE FROM payments
WHERE sales_order_id IN (
    SELECT so.id
    FROM sales_orders so
    WHERE so.customer_id IN (
        SELECT id
        FROM customers
        WHERE email LIKE 'challenge11.%@erp.test'
    )
    OR EXISTS (
        SELECT 1
        FROM sales_order_items soi
        JOIN products p ON p.id = soi.product_id
        WHERE soi.sales_order_id = so.id
          AND p.sku LIKE 'C11-%'
    )
);

DELETE FROM sales_order_items
WHERE sales_order_id IN (
    SELECT so.id
    FROM sales_orders so
    WHERE so.customer_id IN (
        SELECT id
        FROM customers
        WHERE email LIKE 'challenge11.%@erp.test'
    )
)
OR product_id IN (
    SELECT id
    FROM products
    WHERE sku LIKE 'C11-%'
);

DELETE FROM sales_orders
WHERE customer_id IN (
    SELECT id
    FROM customers
    WHERE email LIKE 'challenge11.%@erp.test'
);

DELETE FROM purchase_order_items
WHERE purchase_order_id IN (
    SELECT po.id
    FROM purchase_orders po
    WHERE po.supplier_id IN (
        SELECT id
        FROM suppliers
        WHERE email LIKE 'challenge11.%@erp.test'
    )
)
OR product_id IN (
    SELECT id
    FROM products
    WHERE sku LIKE 'C11-%'
);

DELETE FROM purchase_orders
WHERE supplier_id IN (
    SELECT id
    FROM suppliers
    WHERE email LIKE 'challenge11.%@erp.test'
);

DELETE FROM stock_transactions
WHERE product_id IN (
    SELECT id
    FROM products
    WHERE sku LIKE 'C11-%'
);

DELETE FROM inventory
WHERE product_id IN (
    SELECT id
    FROM products
    WHERE sku LIKE 'C11-%'
);

DELETE FROM products
WHERE sku LIKE 'C11-%';

DELETE FROM user_roles
WHERE user_id IN (
    SELECT id
    FROM users
    WHERE email IN (
        'admin11@erp.com',
        'manager11@erp.com',
        'accountant11@erp.com',
        'staff11@erp.com',
        'norole11@erp.com',
        'rolechange11@erp.com'
    )
);

DELETE FROM users
WHERE email IN (
    'admin11@erp.com',
    'manager11@erp.com',
    'accountant11@erp.com',
    'staff11@erp.com',
    'norole11@erp.com',
    'rolechange11@erp.com'
);

DELETE FROM customers
WHERE email LIKE 'challenge11.%@erp.test';

DELETE FROM suppliers
WHERE email LIKE 'challenge11.%@erp.test';

DELETE FROM categories
WHERE name LIKE 'Challenge 11%';

DELETE FROM units
WHERE name LIKE 'Challenge 11%';

-- =========================
-- ROLES
-- =========================

INSERT INTO roles (name)
VALUES
    ('ADMIN'),
    ('MANAGER'),
    ('STAFF'),
    ('ACCOUNTANT')
ON CONFLICT (name) DO NOTHING;

-- =========================
-- USERS FOR AUTHORIZATION TESTING
-- Password for all users: P@ssw0rd123
-- Compatible with ASP.NET Core PasswordHasher<User>
-- =========================

INSERT INTO users (email, password_hash, full_name, created_at)
VALUES
    (
        'admin11@erp.com',
        'AQAAAAIAAYagAAAAEAECAwQFBgcICQoLDA0ODxB2mkw/6aVP8IcVyS3v+TFHZv1HzpfIEzZKdzB2zX0d7g==',
        'Challenge 11 Admin',
        NOW()
    ),
    (
        'manager11@erp.com',
        'AQAAAAIAAYagAAAAEAECAwQFBgcICQoLDA0ODxB2mkw/6aVP8IcVyS3v+TFHZv1HzpfIEzZKdzB2zX0d7g==',
        'Challenge 11 Manager',
        NOW()
    ),
    (
        'accountant11@erp.com',
        'AQAAAAIAAYagAAAAEAECAwQFBgcICQoLDA0ODxB2mkw/6aVP8IcVyS3v+TFHZv1HzpfIEzZKdzB2zX0d7g==',
        'Challenge 11 Accountant',
        NOW()
    ),
    (
        'staff11@erp.com',
        'AQAAAAIAAYagAAAAEAECAwQFBgcICQoLDA0ODxB2mkw/6aVP8IcVyS3v+TFHZv1HzpfIEzZKdzB2zX0d7g==',
        'Challenge 11 Staff',
        NOW()
    ),
    (
        'norole11@erp.com',
        'AQAAAAIAAYagAAAAEAECAwQFBgcICQoLDA0ODxB2mkw/6aVP8IcVyS3v+TFHZv1HzpfIEzZKdzB2zX0d7g==',
        'Challenge 11 No Role User',
        NOW()
    ),
    (
        'rolechange11@erp.com',
        'AQAAAAIAAYagAAAAEAECAwQFBgcICQoLDA0ODxB2mkw/6aVP8IcVyS3v+TFHZv1HzpfIEzZKdzB2zX0d7g==',
        'Challenge 11 Role Change User',
        NOW()
    );

INSERT INTO user_roles (user_id, role_id)
SELECT u.id, r.id
FROM users u
JOIN roles r ON r.name = 'ADMIN'
WHERE u.email = 'admin11@erp.com'
ON CONFLICT (user_id, role_id) DO NOTHING;

INSERT INTO user_roles (user_id, role_id)
SELECT u.id, r.id
FROM users u
JOIN roles r ON r.name = 'MANAGER'
WHERE u.email = 'manager11@erp.com'
ON CONFLICT (user_id, role_id) DO NOTHING;

INSERT INTO user_roles (user_id, role_id)
SELECT u.id, r.id
FROM users u
JOIN roles r ON r.name = 'ACCOUNTANT'
WHERE u.email = 'accountant11@erp.com'
ON CONFLICT (user_id, role_id) DO NOTHING;

INSERT INTO user_roles (user_id, role_id)
SELECT u.id, r.id
FROM users u
JOIN roles r ON r.name = 'STAFF'
WHERE u.email = 'staff11@erp.com'
ON CONFLICT (user_id, role_id) DO NOTHING;

INSERT INTO user_roles (user_id, role_id)
SELECT u.id, r.id
FROM users u
JOIN roles r ON r.name = 'STAFF'
WHERE u.email = 'rolechange11@erp.com'
ON CONFLICT (user_id, role_id) DO NOTHING;

-- =========================
-- MASTER DATA FOR CRUD AND BUSINESS FLOWS
-- =========================

INSERT INTO categories (name)
VALUES
    ('Challenge 11 Electronics'),
    ('Challenge 11 Accessories'),
    ('Challenge 11 Office Supplies'),
    ('Challenge 11 CRUD Category'),
    ('Challenge 11 Delete Category')
ON CONFLICT (name) DO NOTHING;

INSERT INTO units (name)
VALUES
    ('Challenge 11 Piece'),
    ('Challenge 11 Box'),
    ('Challenge 11 Pack'),
    ('Challenge 11 CRUD Unit'),
    ('Challenge 11 Delete Unit')
ON CONFLICT (name) DO NOTHING;

INSERT INTO customers (name, phone, email, address)
VALUES
    ('Challenge 11 Customer A', '0988111101', 'challenge11.customer1@erp.test', 'Ho Chi Minh'),
    ('Challenge 11 Customer B', '0988111102', 'challenge11.customer2@erp.test', 'Ha Noi'),
    ('Challenge 11 Customer C', '0988111103', 'challenge11.customer3@erp.test', 'Da Nang'),
    ('Challenge 11 Sales Confirm Customer', '0988111104', 'challenge11.sales.confirm@erp.test', 'Can Tho'),
    ('Challenge 11 Sales Cancel Customer', '0988111105', 'challenge11.sales.cancel@erp.test', 'Hue'),
    ('Challenge 11 Payment Customer', '0988111106', 'challenge11.payment@erp.test', 'Nha Trang'),
    ('Challenge 11 CRUD Customer', '0988111107', 'challenge11.crud.customer@erp.test', 'Thu Duc'),
    ('Challenge 11 Delete Customer', '0988111108', 'challenge11.delete.customer@erp.test', 'Bien Hoa');

INSERT INTO suppliers (name, phone, email, address)
VALUES
    ('Challenge 11 Supplier A', '0977111101', 'challenge11.supplier1@erp.test', 'Ho Chi Minh'),
    ('Challenge 11 Supplier B', '0977111102', 'challenge11.supplier2@erp.test', 'Binh Duong'),
    ('Challenge 11 PO Confirm Supplier', '0977111103', 'challenge11.po.confirm@erp.test', 'Dong Nai'),
    ('Challenge 11 PO Cancel Supplier', '0977111104', 'challenge11.po.cancel@erp.test', 'Long An'),
    ('Challenge 11 CRUD Supplier', '0977111105', 'challenge11.crud.supplier@erp.test', 'Da Nang'),
    ('Challenge 11 Delete Supplier', '0977111106', 'challenge11.delete.supplier@erp.test', 'Ha Noi');

INSERT INTO products (name, sku, cost_price, selling_price, category_id, unit_id)
SELECT seed.name,
       seed.sku,
       seed.cost_price,
       seed.selling_price,
       c.id,
       u.id
FROM (
    VALUES
        ('C11 Laptop Pro', 'C11-LAPTOP-PRO', 17000000.00, 18000000.00, 'Challenge 11 Electronics', 'Challenge 11 Piece'),
        ('C11 Wireless Mouse', 'C11-MOUSE', 400000.00, 450000.00, 'Challenge 11 Accessories', 'Challenge 11 Piece'),
        ('C11 Mechanical Keyboard', 'C11-KEYBOARD', 780000.00, 850000.00, 'Challenge 11 Accessories', 'Challenge 11 Piece'),
        ('C11 Monitor 27 inch', 'C11-MONITOR', 3000000.00, 3200000.00, 'Challenge 11 Electronics', 'Challenge 11 Piece'),
        ('C11 USB-C Hub', 'C11-USB-C-HUB', 200000.00, 250000.00, 'Challenge 11 Accessories', 'Challenge 11 Piece'),
        ('C11 Inventory API Product', 'C11-INVENTORY-API', 80000.00, 100000.00, 'Challenge 11 Office Supplies', 'Challenge 11 Piece'),
        ('C11 Purchase Order API Product', 'C11-PO-API', 120000.00, 150000.00, 'Challenge 11 Office Supplies', 'Challenge 11 Box'),
        ('C11 Sales Order API Product', 'C11-SO-API', 150000.00, 200000.00, 'Challenge 11 Accessories', 'Challenge 11 Piece'),
        ('C11 Payment API Product', 'C11-PAYMENT-API', 900000.00, 1000000.00, 'Challenge 11 Electronics', 'Challenge 11 Piece'),
        ('C11 Product For Update', 'C11-UPDATE-PRODUCT', 800000.00, 999000.00, 'Challenge 11 CRUD Category', 'Challenge 11 CRUD Unit'),
        ('C11 Product For Delete', 'C11-DELETE-PRODUCT', 90000.00, 111000.00, 'Challenge 11 CRUD Category', 'Challenge 11 CRUD Unit')
) AS seed(name, sku, cost_price, selling_price, category_name, unit_name)
JOIN categories c ON c.name = seed.category_name
JOIN units u ON u.name = seed.unit_name
ON CONFLICT (sku) DO UPDATE
SET name = EXCLUDED.name,
    cost_price = EXCLUDED.cost_price,
    selling_price = EXCLUDED.selling_price,
    category_id = EXCLUDED.category_id,
    unit_id = EXCLUDED.unit_id;

-- =========================
-- INVENTORY
-- Low stock threshold in code: quantity < 10
-- Low stock products here: Laptop Pro = 8, Keyboard = 5, USB-C Hub = 0
-- Additional products have enough stock for inventory/order API tests.
-- =========================

INSERT INTO inventory (product_id, quantity)
SELECT p.id, seed.quantity
FROM (
    VALUES
        ('C11-LAPTOP-PRO', 8),
        ('C11-MOUSE', 120),
        ('C11-KEYBOARD', 5),
        ('C11-MONITOR', 15),
        ('C11-USB-C-HUB', 0),
        ('C11-INVENTORY-API', 40),
        ('C11-PO-API', 20),
        ('C11-SO-API', 80),
        ('C11-PAYMENT-API', 25)
) AS seed(sku, quantity)
JOIN products p ON p.sku = seed.sku
ON CONFLICT (product_id) DO UPDATE
SET quantity = EXCLUDED.quantity;

-- =========================
-- PURCHASE ORDERS
-- Used by purchase-order APIs and daily summary job.
-- Today has exactly 2 Purchase Orders for stable Challenge 11 daily summary.
-- Old pending purchase orders are available for confirm/cancel tests.
-- =========================

-- Today Completed order for daily summary.
WITH po AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT id, NOW() - INTERVAL '2 hours', 'Completed'
    FROM suppliers
    WHERE email = 'challenge11.supplier1@erp.test'
    RETURNING id
)
INSERT INTO purchase_order_items (purchase_order_id, product_id, quantity, price)
SELECT po.id, p.id, 10, 17000000.00
FROM po
JOIN products p ON p.sku = 'C11-LAPTOP-PRO';

-- Today Pending order for daily summary.
WITH po AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT id, NOW() - INTERVAL '1 hour', 'Pending'
    FROM suppliers
    WHERE email = 'challenge11.supplier2@erp.test'
    RETURNING id
)
INSERT INTO purchase_order_items (purchase_order_id, product_id, quantity, price)
SELECT po.id, p.id, 30, 400000.00
FROM po
JOIN products p ON p.sku = 'C11-MOUSE';

-- Previous-day Purchase Order for date-range testing.
WITH po AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT id, NOW() - INTERVAL '1 day', 'Completed'
    FROM suppliers
    WHERE email = 'challenge11.supplier1@erp.test'
    RETURNING id
)
INSERT INTO purchase_order_items (purchase_order_id, product_id, quantity, price)
SELECT po.id, p.id, 20, 780000.00
FROM po
JOIN products p ON p.sku = 'C11-KEYBOARD';

-- Old Pending Purchase Order: use this one for POST /api/purchase-orders/{id}/confirm.
WITH po AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT id, NOW() - INTERVAL '3 days', 'Pending'
    FROM suppliers
    WHERE email = 'challenge11.po.confirm@erp.test'
    RETURNING id
)
INSERT INTO purchase_order_items (purchase_order_id, product_id, quantity, price)
SELECT po.id, p.id, 10, 150000.00
FROM po
JOIN products p ON p.sku = 'C11-PO-API';

-- Old Pending Purchase Order: use this one for POST /api/purchase-orders/{id}/cancel.
WITH po AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT id, NOW() - INTERVAL '3 days 1 hour', 'Pending'
    FROM suppliers
    WHERE email = 'challenge11.po.cancel@erp.test'
    RETURNING id
)
INSERT INTO purchase_order_items (purchase_order_id, product_id, quantity, price)
SELECT po.id, p.id, 5, 150000.00
FROM po
JOIN products p ON p.sku = 'C11-PO-API';

-- =========================
-- SALES ORDERS + ITEMS + PAYMENTS
-- Used by sales-order APIs, payment APIs, revenue report, sales export, and daily summary job.
-- Today revenue should count only Confirmed/Completed orders.
-- Pending/Cancelled orders are intentionally included to verify filtering.
-- Old pending/payment orders are available for mutating API tests without changing today's expected summary.
-- =========================

-- Today Completed order: 1 Laptop + 2 Mouse = 18,900,000; Paid full.
WITH so AS (
    INSERT INTO sales_orders (customer_id, order_date, status, payment_status)
    SELECT id, NOW() - INTERVAL '4 hours', 'Completed', 'Paid'
    FROM customers
    WHERE email = 'challenge11.customer1@erp.test'
    RETURNING id
), items AS (
    INSERT INTO sales_order_items (sales_order_id, product_id, quantity, price)
    SELECT so.id, p.id, 1, 18000000.00
    FROM so
    JOIN products p ON p.sku = 'C11-LAPTOP-PRO'
    UNION ALL
    SELECT so.id, p.id, 2, 450000.00
    FROM so
    JOIN products p ON p.sku = 'C11-MOUSE'
)
INSERT INTO payments (sales_order_id, amount, payment_method, payment_date)
SELECT so.id, 18900000.00, 'Cash', NOW() - INTERVAL '3 hours'
FROM so;

-- Today Confirmed order: 3 Keyboard + 1 Monitor = 5,750,000; Paid partial 2,000,000.
WITH so AS (
    INSERT INTO sales_orders (customer_id, order_date, status, payment_status)
    SELECT id, NOW() - INTERVAL '2 hours', 'Confirmed', 'Partial'
    FROM customers
    WHERE email = 'challenge11.customer2@erp.test'
    RETURNING id
), items AS (
    INSERT INTO sales_order_items (sales_order_id, product_id, quantity, price)
    SELECT so.id, p.id, 3, 850000.00
    FROM so
    JOIN products p ON p.sku = 'C11-KEYBOARD'
    UNION ALL
    SELECT so.id, p.id, 1, 3200000.00
    FROM so
    JOIN products p ON p.sku = 'C11-MONITOR'
)
INSERT INTO payments (sales_order_id, amount, payment_method, payment_date)
SELECT so.id, 2000000.00, 'Bank Transfer', NOW() - INTERVAL '90 minutes'
FROM so;

-- Today Pending order: 2 Monitor = 6,400,000; should NOT count in revenue.
WITH so AS (
    INSERT INTO sales_orders (customer_id, order_date, status, payment_status)
    SELECT id, NOW() - INTERVAL '1 hour', 'Pending', 'Unpaid'
    FROM customers
    WHERE email = 'challenge11.customer3@erp.test'
    RETURNING id
)
INSERT INTO sales_order_items (sales_order_id, product_id, quantity, price)
SELECT so.id, p.id, 2, 3200000.00
FROM so
JOIN products p ON p.sku = 'C11-MONITOR';

-- Today Cancelled order: should NOT count in revenue.
WITH so AS (
    INSERT INTO sales_orders (customer_id, order_date, status, payment_status)
    SELECT id, NOW() - INTERVAL '30 minutes', 'Cancelled', 'Unpaid'
    FROM customers
    WHERE email = 'challenge11.customer1@erp.test'
    RETURNING id
)
INSERT INTO sales_order_items (sales_order_id, product_id, quantity, price)
SELECT so.id, p.id, 4, 250000.00
FROM so
JOIN products p ON p.sku = 'C11-USB-C-HUB';

-- Yesterday Completed order: 5 Mouse + 4 USB-C Hub = 3,250,000; Paid full.
WITH so AS (
    INSERT INTO sales_orders (customer_id, order_date, status, payment_status)
    SELECT id, NOW() - INTERVAL '1 day', 'Completed', 'Paid'
    FROM customers
    WHERE email = 'challenge11.customer2@erp.test'
    RETURNING id
), items AS (
    INSERT INTO sales_order_items (sales_order_id, product_id, quantity, price)
    SELECT so.id, p.id, 5, 450000.00
    FROM so
    JOIN products p ON p.sku = 'C11-MOUSE'
    UNION ALL
    SELECT so.id, p.id, 4, 250000.00
    FROM so
    JOIN products p ON p.sku = 'C11-USB-C-HUB'
)
INSERT INTO payments (sales_order_id, amount, payment_method, payment_date)
SELECT so.id, 3250000.00, 'Cash', NOW() - INTERVAL '1 day'
FROM so;

-- 7 days ago Completed order: 1 Monitor = 3,200,000; Paid full.
WITH so AS (
    INSERT INTO sales_orders (customer_id, order_date, status, payment_status)
    SELECT id, NOW() - INTERVAL '7 days', 'Completed', 'Paid'
    FROM customers
    WHERE email = 'challenge11.customer3@erp.test'
    RETURNING id
), items AS (
    INSERT INTO sales_order_items (sales_order_id, product_id, quantity, price)
    SELECT so.id, p.id, 1, 3200000.00
    FROM so
    JOIN products p ON p.sku = 'C11-MONITOR'
)
INSERT INTO payments (sales_order_id, amount, payment_method, payment_date)
SELECT so.id, 3200000.00, 'Bank Transfer', NOW() - INTERVAL '7 days'
FROM so;

-- Old Pending Sales Order: use this one for POST /api/sales-orders/{id}/confirm.
WITH so AS (
    INSERT INTO sales_orders (customer_id, order_date, status, payment_status)
    SELECT id, NOW() - INTERVAL '3 days', 'Pending', 'Unpaid'
    FROM customers
    WHERE email = 'challenge11.sales.confirm@erp.test'
    RETURNING id
)
INSERT INTO sales_order_items (sales_order_id, product_id, quantity, price)
SELECT so.id, p.id, 2, 200000.00
FROM so
JOIN products p ON p.sku = 'C11-SO-API';

-- Old Pending Sales Order: use this one for POST /api/sales-orders/{id}/cancel.
WITH so AS (
    INSERT INTO sales_orders (customer_id, order_date, status, payment_status)
    SELECT id, NOW() - INTERVAL '3 days 1 hour', 'Pending', 'Unpaid'
    FROM customers
    WHERE email = 'challenge11.sales.cancel@erp.test'
    RETURNING id
)
INSERT INTO sales_order_items (sales_order_id, product_id, quantity, price)
SELECT so.id, p.id, 1, 200000.00
FROM so
JOIN products p ON p.sku = 'C11-SO-API';

-- Old Confirmed Sales Order for payment API: total = 1,000,000; paid partial = 300,000.
WITH so AS (
    INSERT INTO sales_orders (customer_id, order_date, status, payment_status)
    SELECT id, NOW() - INTERVAL '5 days', 'Confirmed', 'Partial'
    FROM customers
    WHERE email = 'challenge11.payment@erp.test'
    RETURNING id
), items AS (
    INSERT INTO sales_order_items (sales_order_id, product_id, quantity, price)
    SELECT so.id, p.id, 1, 1000000.00
    FROM so
    JOIN products p ON p.sku = 'C11-PAYMENT-API'
)
INSERT INTO payments (sales_order_id, amount, payment_method, payment_date)
SELECT so.id, 300000.00, 'Cash', NOW() - INTERVAL '5 days'
FROM so;

-- =========================
-- STOCK TRANSACTIONS
-- Optional data for inventory history screens.
-- Mutating inventory/order APIs will add more transactions.
-- =========================

INSERT INTO stock_transactions (product_id, transaction_type, quantity, created_at)
SELECT id, 'IMPORT_STOCK', 20, NOW() - INTERVAL '2 days'
FROM products
WHERE sku = 'C11-LAPTOP-PRO';

INSERT INTO stock_transactions (product_id, transaction_type, quantity, created_at)
SELECT id, 'IMPORT_STOCK', 150, NOW() - INTERVAL '2 days'
FROM products
WHERE sku = 'C11-MOUSE';

INSERT INTO stock_transactions (product_id, transaction_type, quantity, created_at)
SELECT id, 'EXPORT_STOCK', 12, NOW() - INTERVAL '4 hours'
FROM products
WHERE sku = 'C11-LAPTOP-PRO';

INSERT INTO stock_transactions (product_id, transaction_type, quantity, created_at)
SELECT id, 'EXPORT_STOCK', 30, NOW() - INTERVAL '3 hours'
FROM products
WHERE sku = 'C11-MOUSE';

INSERT INTO stock_transactions (product_id, transaction_type, quantity, created_at)
SELECT id, 'IMPORT_STOCK', 40, NOW() - INTERVAL '1 day'
FROM products
WHERE sku = 'C11-INVENTORY-API';

COMMIT;

-- ==========================================
-- Quick expected results before running mutating API tests
-- ==========================================
-- Login:
-- POST /api/auth/login
-- Body: { "email": "admin11@erp.com", "password": "P@ssw0rd123" }
--
-- Revenue today:
-- GET /api/reports/revenue?fromDate=<today 00:00>&toDate=<today 23:59>
-- Expected revenue today from Completed/Confirmed orders:
-- 18,900,000 + 5,750,000 = 24,650,000
-- Expected total orders today for revenue report: 2
--
-- Low stock:
-- GET /api/reports/inventory-low-stock
-- Expected low-stock products: C11 Laptop Pro, C11 Mechanical Keyboard, C11 USB-C Hub
-- Expected count: 3
--
-- Export:
-- GET /api/reports/sales/export
-- Expected download: sales-report.csv
--
-- Daily summary job:
-- POST /api/jobs/daily-summary/run
-- Expected today summary roughly:
-- TotalSalesOrders = 4
-- TotalPurchaseOrders = 2
-- TotalRevenue = 24,650,000
-- TotalPayments = 2
-- LowStockProducts = 3
--
-- Useful lookup queries if you test outside Swagger:
-- SELECT id, email, full_name FROM users WHERE email LIKE '%11@erp.com' ORDER BY id;
-- SELECT id, name, email FROM customers WHERE email LIKE 'challenge11.%@erp.test' ORDER BY id;
-- SELECT id, name, email FROM suppliers WHERE email LIKE 'challenge11.%@erp.test' ORDER BY id;
-- SELECT id, name, sku FROM products WHERE sku LIKE 'C11-%' ORDER BY id;
-- SELECT so.id, c.name, so.status, so.order_date FROM sales_orders so JOIN customers c ON c.id = so.customer_id WHERE c.email LIKE 'challenge11.%@erp.test' ORDER BY so.order_date DESC;
-- SELECT po.id, s.name, po.status, po.order_date FROM purchase_orders po JOIN suppliers s ON s.id = po.supplier_id WHERE s.email LIKE 'challenge11.%@erp.test' ORDER BY po.order_date DESC;
