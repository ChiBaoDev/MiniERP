
CREATE INDEX IF NOT EXISTS idx_products_name
ON products(name);

CREATE INDEX IF NOT EXISTS idx_products_category
ON products(category_id);

-- Customers
-- customers.phone already has a UNIQUE constraint, which creates an index automatically.
CREATE INDEX IF NOT EXISTS idx_customers_name
ON customers(name);

-- Sales Orders
CREATE INDEX IF NOT EXISTS idx_sales_orders_status
ON sales_orders(status);

CREATE INDEX IF NOT EXISTS idx_sales_orders_order_date
ON sales_orders(order_date);

-- Purchase Orders
CREATE INDEX IF NOT EXISTS idx_purchase_orders_status
ON purchase_orders(status);

CREATE INDEX IF NOT EXISTS idx_purchase_orders_order_date
ON purchase_orders(order_date);
