
-- Products
CREATE INDEX IF NOT EXISTS idx_products_name
ON products(name);

CREATE INDEX IF NOT EXISTS idx_products_category
ON products(category_id);

CREATE INDEX IF NOT EXISTS idx_products_is_active
ON products(is_active);

CREATE INDEX IF NOT EXISTS idx_products_is_deleted
ON products(is_deleted);

-- Customers
-- customers.phone and customers.email already have UNIQUE constraints, which create indexes automatically.
CREATE INDEX IF NOT EXISTS idx_customers_name
ON customers(name);

CREATE INDEX IF NOT EXISTS idx_customers_is_deleted
ON customers(is_deleted);

-- Suppliers
-- suppliers.phone and suppliers.email already have UNIQUE constraints, which create indexes automatically.
CREATE INDEX IF NOT EXISTS idx_suppliers_name
ON suppliers(name);

CREATE INDEX IF NOT EXISTS idx_suppliers_is_deleted
ON suppliers(is_deleted);

-- Sales Orders
CREATE INDEX IF NOT EXISTS idx_sales_orders_customer
ON sales_orders(customer_id);

CREATE INDEX IF NOT EXISTS idx_sales_orders_status
ON sales_orders(status);

CREATE INDEX IF NOT EXISTS idx_sales_orders_payment_status
ON sales_orders(payment_status);

CREATE INDEX IF NOT EXISTS idx_sales_orders_order_date
ON sales_orders(order_date);

-- Purchase Orders
CREATE INDEX IF NOT EXISTS idx_purchase_orders_supplier
ON purchase_orders(supplier_id);

CREATE INDEX IF NOT EXISTS idx_purchase_orders_status
ON purchase_orders(status);

CREATE INDEX IF NOT EXISTS idx_purchase_orders_order_date
ON purchase_orders(order_date);

-- Stock Transactions
CREATE INDEX IF NOT EXISTS idx_stock_transactions_product
ON stock_transactions(product_id);

CREATE INDEX IF NOT EXISTS idx_stock_transactions_type
ON stock_transactions(transaction_type);

CREATE INDEX IF NOT EXISTS idx_stock_transactions_created_at
ON stock_transactions(created_at);

CREATE INDEX IF NOT EXISTS idx_stock_transactions_reference
ON stock_transactions(reference_type, reference_id);
