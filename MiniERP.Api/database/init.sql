-- ==========================================
-- Challenge 1: Database Design
-- Mini ERP Database Schema
-- PostgreSQL
-- ==========================================


-- =========================
-- ROLES
-- =========================

CREATE TABLE roles (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);


-- =========================
-- USERS
-- =========================

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    email VARCHAR(150) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    full_name VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);


-- =========================
-- USER ROLES (Many-to-Many)
-- =========================

CREATE TABLE user_roles (
    user_id INT NOT NULL,
    role_id INT NOT NULL,

    PRIMARY KEY(user_id, role_id),

    CONSTRAINT fk_user_roles_user
        FOREIGN KEY(user_id)
        REFERENCES users(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_user_roles_role
        FOREIGN KEY(role_id)
        REFERENCES roles(id)
        ON DELETE CASCADE
);



-- =========================
-- CUSTOMERS
-- =========================

CREATE TABLE customers (
    id SERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    phone VARCHAR(20) UNIQUE,
    email VARCHAR(150) UNIQUE,
    address VARCHAR(255),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_by VARCHAR(100),
    updated_at TIMESTAMP,
    updated_by VARCHAR(100)
);

CREATE INDEX idx_customers_name
ON customers(name);

CREATE INDEX idx_customers_is_deleted
ON customers(is_deleted);



-- =========================
-- SUPPLIERS
-- =========================

CREATE TABLE suppliers (
    id SERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    phone VARCHAR(20) UNIQUE,
    email VARCHAR(150) UNIQUE,
    address VARCHAR(255),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_by VARCHAR(100),
    updated_at TIMESTAMP,
    updated_by VARCHAR(100)
);

CREATE INDEX idx_suppliers_is_deleted
ON suppliers(is_deleted);



-- =========================
-- CATEGORIES
-- =========================

CREATE TABLE categories (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_by VARCHAR(100),
    updated_at TIMESTAMP,
    updated_by VARCHAR(100)
);

CREATE INDEX idx_categories_is_deleted
ON categories(is_deleted);



-- =========================
-- UNITS
-- =========================

CREATE TABLE units (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    deleted_at TIMESTAMP,
    deleted_by VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    created_by VARCHAR(100),
    updated_at TIMESTAMP,
    updated_by VARCHAR(100)
);

CREATE INDEX idx_units_is_deleted
ON units(is_deleted);



-- =========================
-- PRODUCTS
-- =========================

CREATE TABLE products (
    id SERIAL PRIMARY KEY,

    name VARCHAR(150) NOT NULL,

    sku VARCHAR(50) NOT NULL UNIQUE,

    cost_price DECIMAL(18,2) NOT NULL DEFAULT 0,

    selling_price DECIMAL(18,2) NOT NULL DEFAULT 0,

    category_id INT NOT NULL,

    unit_id INT NOT NULL,

    is_active BOOLEAN NOT NULL DEFAULT TRUE,

    is_deleted BOOLEAN NOT NULL DEFAULT FALSE,

    deleted_at TIMESTAMP,

    deleted_by VARCHAR(100),

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    created_by VARCHAR(100),

    updated_at TIMESTAMP,

    updated_by VARCHAR(100),


    CONSTRAINT ck_products_cost_price_non_negative
        CHECK (cost_price >= 0),

    CONSTRAINT ck_products_selling_price_non_negative
        CHECK (selling_price >= 0),

    CONSTRAINT fk_product_category
        FOREIGN KEY(category_id)
        REFERENCES categories(id),


    CONSTRAINT fk_product_unit
        FOREIGN KEY(unit_id)
        REFERENCES units(id)
);



CREATE INDEX idx_products_category
ON products(category_id);

CREATE INDEX idx_products_name
ON products(name);

CREATE INDEX idx_products_is_active
ON products(is_active);

CREATE INDEX idx_products_is_deleted
ON products(is_deleted);



-- =========================
-- INVENTORY
-- =========================

CREATE TABLE inventory (
    id SERIAL PRIMARY KEY,

    product_id INT NOT NULL UNIQUE,

    quantity INT NOT NULL DEFAULT 0,

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    created_by VARCHAR(100),

    updated_at TIMESTAMP,

    updated_by VARCHAR(100),


    CONSTRAINT fk_inventory_product
        FOREIGN KEY(product_id)
        REFERENCES products(id)
);



-- =========================
-- PURCHASE ORDERS
-- =========================

CREATE TABLE purchase_orders (

    id SERIAL PRIMARY KEY,

    supplier_id INT NOT NULL,

    order_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    status VARCHAR(50) NOT NULL,

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    created_by VARCHAR(100),

    updated_at TIMESTAMP,

    updated_by VARCHAR(100),


    CONSTRAINT fk_purchase_supplier
        FOREIGN KEY(supplier_id)
        REFERENCES suppliers(id)

);



CREATE INDEX idx_purchase_orders_supplier
ON purchase_orders(supplier_id);

CREATE INDEX idx_purchase_orders_status
ON purchase_orders(status);

CREATE INDEX idx_purchase_orders_order_date
ON purchase_orders(order_date);



-- =========================
-- PURCHASE ORDER ITEMS
-- =========================

CREATE TABLE purchase_order_items (

    id SERIAL PRIMARY KEY,

    purchase_order_id INT NOT NULL,

    product_id INT NOT NULL,

    quantity INT NOT NULL,

    price DECIMAL(18,2) NOT NULL,


    CONSTRAINT fk_purchase_item_order
        FOREIGN KEY(purchase_order_id)
        REFERENCES purchase_orders(id)
        ON DELETE CASCADE,


    CONSTRAINT fk_purchase_item_product
        FOREIGN KEY(product_id)
        REFERENCES products(id)

);



CREATE INDEX idx_purchase_items_order
ON purchase_order_items(purchase_order_id);



-- =========================
-- SALES ORDERS
-- =========================

CREATE TABLE sales_orders (

    id SERIAL PRIMARY KEY,

    customer_id INT NOT NULL,

    order_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    status VARCHAR(50) NOT NULL,

    payment_status VARCHAR(50) NOT NULL DEFAULT 'Unpaid',

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    created_by VARCHAR(100),

    updated_at TIMESTAMP,

    updated_by VARCHAR(100),


    CONSTRAINT fk_sales_customer
        FOREIGN KEY(customer_id)
        REFERENCES customers(id)

);



CREATE INDEX idx_sales_orders_customer
ON sales_orders(customer_id);

CREATE INDEX idx_sales_orders_status
ON sales_orders(status);

CREATE INDEX idx_sales_orders_payment_status
ON sales_orders(payment_status);

CREATE INDEX idx_sales_orders_order_date
ON sales_orders(order_date);



-- =========================
-- SALES ORDER ITEMS
-- =========================

CREATE TABLE sales_order_items (

    id SERIAL PRIMARY KEY,

    sales_order_id INT NOT NULL,

    product_id INT NOT NULL,

    quantity INT NOT NULL,

    price DECIMAL(18,2) NOT NULL,


    CONSTRAINT fk_sales_item_order
        FOREIGN KEY(sales_order_id)
        REFERENCES sales_orders(id)
        ON DELETE CASCADE,


    CONSTRAINT fk_sales_item_product
        FOREIGN KEY(product_id)
        REFERENCES products(id)

);



CREATE INDEX idx_sales_items_order
ON sales_order_items(sales_order_id);



-- =========================
-- PAYMENTS
-- =========================

CREATE TABLE payments (

    id SERIAL PRIMARY KEY,

    sales_order_id INT NOT NULL,

    amount DECIMAL(18,2) NOT NULL,

    payment_method VARCHAR(50),

    payment_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    note VARCHAR(500),

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    created_by VARCHAR(100),

    updated_at TIMESTAMP,

    updated_by VARCHAR(100),


    CONSTRAINT fk_payment_sales_order
        FOREIGN KEY(sales_order_id)
        REFERENCES sales_orders(id)

);



-- =========================
-- STOCK TRANSACTIONS
-- =========================

CREATE TABLE stock_transactions (

    id SERIAL PRIMARY KEY,

    product_id INT NOT NULL,

    transaction_type VARCHAR(50) NOT NULL,

    quantity INT NOT NULL,

    reference_type VARCHAR(50),

    reference_id INT,

    stock_before INT,

    stock_after INT,

    reason VARCHAR(255),

    note VARCHAR(500),

    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    created_by VARCHAR(100),

    updated_at TIMESTAMP,

    updated_by VARCHAR(100),


    CONSTRAINT fk_stock_product
        FOREIGN KEY(product_id)
        REFERENCES products(id)

);



CREATE INDEX idx_stock_transactions_product
ON stock_transactions(product_id);

CREATE INDEX idx_stock_transactions_reference
ON stock_transactions(reference_type, reference_id);
