-- ==========================================
-- Commit 2 Upgrade Script
-- Mini ERP Database Schema Foundation
-- PostgreSQL
-- ==========================================
-- Purpose:
-- - Upgrade an existing local database created from the old schema.
-- - Preserve existing product prices by copying products.price into
--   products.cost_price and products.selling_price before dropping products.price.
-- - Add audit, soft-delete, payment status, payment note, and stock traceability fields.
-- - Safe to rerun: uses IF NOT EXISTS where PostgreSQL supports it.
-- ==========================================

BEGIN;

-- =========================
-- CUSTOMERS
-- =========================

ALTER TABLE customers
    ADD COLUMN IF NOT EXISTS is_active BOOLEAN NOT NULL DEFAULT TRUE,
    ADD COLUMN IF NOT EXISTS is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS deleted_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS deleted_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_by VARCHAR(100);

CREATE INDEX IF NOT EXISTS idx_customers_is_deleted
ON customers(is_deleted);

-- =========================
-- SUPPLIERS
-- =========================

ALTER TABLE suppliers
    ADD COLUMN IF NOT EXISTS is_active BOOLEAN NOT NULL DEFAULT TRUE,
    ADD COLUMN IF NOT EXISTS is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS deleted_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS deleted_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_by VARCHAR(100);

CREATE INDEX IF NOT EXISTS idx_suppliers_is_deleted
ON suppliers(is_deleted);

-- =========================
-- CATEGORIES
-- =========================

ALTER TABLE categories
    ADD COLUMN IF NOT EXISTS is_active BOOLEAN NOT NULL DEFAULT TRUE,
    ADD COLUMN IF NOT EXISTS is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS deleted_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS deleted_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_by VARCHAR(100);

CREATE INDEX IF NOT EXISTS idx_categories_is_deleted
ON categories(is_deleted);

-- =========================
-- UNITS
-- =========================

ALTER TABLE units
    ADD COLUMN IF NOT EXISTS is_active BOOLEAN NOT NULL DEFAULT TRUE,
    ADD COLUMN IF NOT EXISTS is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS deleted_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS deleted_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_by VARCHAR(100);

CREATE INDEX IF NOT EXISTS idx_units_is_deleted
ON units(is_deleted);

-- =========================
-- PRODUCTS
-- =========================

ALTER TABLE products
    ADD COLUMN IF NOT EXISTS cost_price DECIMAL(18,2),
    ADD COLUMN IF NOT EXISTS selling_price DECIMAL(18,2),
    ADD COLUMN IF NOT EXISTS is_active BOOLEAN NOT NULL DEFAULT TRUE,
    ADD COLUMN IF NOT EXISTS is_deleted BOOLEAN NOT NULL DEFAULT FALSE,
    ADD COLUMN IF NOT EXISTS deleted_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS deleted_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_by VARCHAR(100);

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = current_schema()
          AND table_name = 'products'
          AND column_name = 'price'
    ) THEN
        EXECUTE 'UPDATE products SET cost_price = price WHERE cost_price IS NULL';
        EXECUTE 'UPDATE products SET selling_price = price WHERE selling_price IS NULL';
    END IF;
END $$;

UPDATE products
SET cost_price = 0
WHERE cost_price IS NULL;

UPDATE products
SET selling_price = 0
WHERE selling_price IS NULL;

ALTER TABLE products
    ALTER COLUMN cost_price SET DEFAULT 0,
    ALTER COLUMN cost_price SET NOT NULL,
    ALTER COLUMN selling_price SET DEFAULT 0,
    ALTER COLUMN selling_price SET NOT NULL;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'ck_products_cost_price_non_negative'
    ) THEN
        ALTER TABLE products
            ADD CONSTRAINT ck_products_cost_price_non_negative
            CHECK (cost_price >= 0);
    END IF;

    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'ck_products_selling_price_non_negative'
    ) THEN
        ALTER TABLE products
            ADD CONSTRAINT ck_products_selling_price_non_negative
            CHECK (selling_price >= 0);
    END IF;
END $$;

ALTER TABLE products
    DROP COLUMN IF EXISTS price;

CREATE INDEX IF NOT EXISTS idx_products_is_active
ON products(is_active);

CREATE INDEX IF NOT EXISTS idx_products_is_deleted
ON products(is_deleted);

-- =========================
-- INVENTORY
-- =========================

ALTER TABLE inventory
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_by VARCHAR(100);

-- =========================
-- PURCHASE ORDERS
-- =========================

ALTER TABLE purchase_orders
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_by VARCHAR(100);

-- =========================
-- SALES ORDERS
-- =========================

ALTER TABLE sales_orders
    ADD COLUMN IF NOT EXISTS payment_status VARCHAR(50),
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_by VARCHAR(100);

UPDATE sales_orders so
SET payment_status = CASE
    WHEN COALESCE((
        SELECT SUM(p.amount)
        FROM payments p
        WHERE p.sales_order_id = so.id
    ), 0) <= 0 THEN 'Unpaid'
    WHEN COALESCE((
        SELECT SUM(p.amount)
        FROM payments p
        WHERE p.sales_order_id = so.id
    ), 0) < COALESCE((
        SELECT SUM(soi.quantity * soi.price)
        FROM sales_order_items soi
        WHERE soi.sales_order_id = so.id
    ), 0) THEN 'Partial'
    ELSE 'Paid'
END
WHERE so.payment_status IS NULL
   OR so.payment_status = '';

ALTER TABLE sales_orders
    ALTER COLUMN payment_status SET DEFAULT 'Unpaid',
    ALTER COLUMN payment_status SET NOT NULL;

CREATE INDEX IF NOT EXISTS idx_sales_orders_payment_status
ON sales_orders(payment_status);

-- =========================
-- PAYMENTS
-- =========================

ALTER TABLE payments
    ADD COLUMN IF NOT EXISTS note VARCHAR(500),
    ADD COLUMN IF NOT EXISTS created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ADD COLUMN IF NOT EXISTS created_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_by VARCHAR(100);

-- =========================
-- STOCK TRANSACTIONS
-- =========================

ALTER TABLE stock_transactions
    ADD COLUMN IF NOT EXISTS reference_type VARCHAR(50),
    ADD COLUMN IF NOT EXISTS reference_id INT,
    ADD COLUMN IF NOT EXISTS stock_before INT,
    ADD COLUMN IF NOT EXISTS stock_after INT,
    ADD COLUMN IF NOT EXISTS reason VARCHAR(255),
    ADD COLUMN IF NOT EXISTS note VARCHAR(500),
    ADD COLUMN IF NOT EXISTS created_by VARCHAR(100),
    ADD COLUMN IF NOT EXISTS updated_at TIMESTAMP,
    ADD COLUMN IF NOT EXISTS updated_by VARCHAR(100);

CREATE INDEX IF NOT EXISTS idx_stock_transactions_reference
ON stock_transactions(reference_type, reference_id);

COMMIT;

-- ==========================================
-- Optional verification after running this script
-- ==========================================
-- SELECT id, name, sku, cost_price, selling_price, is_active, is_deleted FROM products ORDER BY id;
-- SELECT id, status, payment_status FROM sales_orders ORDER BY id;
-- SELECT id, transaction_type, reference_type, reference_id, stock_before, stock_after FROM stock_transactions ORDER BY id;
