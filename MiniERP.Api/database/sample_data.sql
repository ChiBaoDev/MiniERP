-- ==========================================
-- Challenge 1: Database Sample Data
-- Mini ERP Database
-- PostgreSQL
-- ==========================================


-- =========================
-- ROLES
-- =========================

INSERT INTO roles (name)
VALUES
('Admin'),
('Manager'),
('Staff');



-- =========================
-- USERS
-- =========================

INSERT INTO users 
(email, password_hash, full_name)
VALUES
('admin@erp.com', 'hashed_password_123', 'System Admin'),
('manager@erp.com', 'hashed_password_456', 'ERP Manager'),
('staff@erp.com', 'hashed_password_789', 'Warehouse Staff');



-- =========================
-- USER ROLES
-- =========================

INSERT INTO user_roles(user_id, role_id)
VALUES
(1,1),
(2,2),
(3,3);



-- =========================
-- CUSTOMERS
-- =========================

INSERT INTO customers
(name, phone, email, address)
VALUES
('Nguyen Van An', '0901000001', 'an@gmail.com', 'Dong Nai'),
('Tran Thi Binh', '0901000002', 'binh@gmail.com', 'Ho Chi Minh');



-- =========================
-- SUPPLIERS
-- =========================

INSERT INTO suppliers
(name, phone, email, address)
VALUES
('Tech Supplier Vietnam', '0911000001', 'supplier1@gmail.com', 'Ho Chi Minh'),
('ABC Electronics', '0911000002', 'supplier2@gmail.com', 'Binh Duong');



-- =========================
-- CATEGORIES
-- =========================

INSERT INTO categories(name)
VALUES
('Laptop'),
('Smart Phone'),
('Accessories');



-- =========================
-- UNITS
-- =========================

INSERT INTO units(name)
VALUES
('Piece'),
('Box');



-- =========================
-- PRODUCTS
-- =========================

INSERT INTO products
(name, sku, cost_price, selling_price, category_id, unit_id)
VALUES
('Dell Laptop Inspiron', 'DL001', 14000000, 15000000, 1, 1),
('iPhone 15', 'IP15', 21000000, 22000000, 2, 1),
('Wireless Mouse', 'WM001', 400000, 500000, 3, 1);



-- =========================
-- INVENTORY
-- =========================

INSERT INTO inventory
(product_id, quantity)
VALUES
(1, 20),
(2, 15),
(3, 100);



-- =========================
-- PURCHASE ORDERS
-- =========================

INSERT INTO purchase_orders
(supplier_id, status)
VALUES
(1, 'Completed'),
(2, 'Pending');



-- =========================
-- PURCHASE ORDER ITEMS
-- =========================

INSERT INTO purchase_order_items
(purchase_order_id, product_id, quantity, price)
VALUES
(1,1,10,14000000),
(1,3,50,400000),
(2,2,5,21000000);



-- =========================
-- SALES ORDERS
-- =========================

INSERT INTO sales_orders
(customer_id, status, payment_status)
VALUES
(1,'Completed','Paid'),
(2,'Pending','Paid');



-- =========================
-- SALES ORDER ITEMS
-- =========================

INSERT INTO sales_order_items
(sales_order_id, product_id, quantity, price)
VALUES
(1,1,1,15000000),
(1,3,2,500000),
(2,2,1,22000000);



-- =========================
-- PAYMENTS
-- =========================

INSERT INTO payments
(sales_order_id, amount, payment_method, note)
VALUES
(1,16000000,'Cash','Full payment for sample completed order'),
(2,22000000,'Bank Transfer','Full payment for sample pending order');



-- =========================
-- STOCK TRANSACTIONS
-- =========================

INSERT INTO stock_transactions
(product_id, transaction_type, quantity, reference_type, reference_id, stock_before, stock_after, reason)
VALUES
(1,'IMPORT',20,'OPENING_BALANCE',NULL,0,20,'Initial sample stock'),
(2,'IMPORT',15,'OPENING_BALANCE',NULL,0,15,'Initial sample stock'),
(3,'IMPORT',100,'OPENING_BALANCE',NULL,0,100,'Initial sample stock'),
(1,'EXPORT',1,'SALES_ORDER',1,20,19,'Sample sales order export'),
(3,'EXPORT',2,'SALES_ORDER',1,100,98,'Sample sales order export');
