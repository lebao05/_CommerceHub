CREATE TABLE IF NOT EXISTS promotions (
    id uuid PRIMARY KEY, name varchar(160) NOT NULL, type varchar(16) NOT NULL,
    discount_type varchar(16) NOT NULL, discount_value numeric(18,4) NOT NULL CHECK (discount_value > 0),
    minimum_order_amount numeric(18,4), maximum_discount_amount numeric(18,4), total_usage_limit integer,
    category_ids uuid[] NOT NULL DEFAULT '{}', product_ids uuid[] NOT NULL DEFAULT '{}', code varchar(64) UNIQUE,
    start_at timestamptz NOT NULL, end_at timestamptz NOT NULL, active boolean NOT NULL,
    CHECK (end_at > start_at)
);
ALTER TABLE promotions ADD COLUMN IF NOT EXISTS product_ids uuid[] NOT NULL DEFAULT '{}';
CREATE TABLE IF NOT EXISTS promotion_reservations (
    id uuid PRIMARY KEY, promotion_id uuid NOT NULL REFERENCES promotions(id),
    order_id uuid NOT NULL UNIQUE, customer_id uuid NOT NULL, request_hash text NOT NULL,
    discount_amount numeric(18,4) NOT NULL CHECK (discount_amount > 0),
    status varchar(16) NOT NULL CHECK (status IN ('held','redeemed','released')),
    expires_at timestamptz NOT NULL, created_at timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX IF NOT EXISTS ix_promotion_reservations_usage ON promotion_reservations(promotion_id, status, expires_at);
CREATE TABLE IF NOT EXISTS promotion_order_workflows (
    order_id uuid PRIMARY KEY, decision jsonb, settlement varchar(16)
);
CREATE TABLE IF NOT EXISTS promotion_outbox (
    id uuid PRIMARY KEY, event_type text NOT NULL, payload jsonb NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(), published_at timestamptz
);
CREATE INDEX IF NOT EXISTS ix_promotion_outbox_pending ON promotion_outbox(created_at) WHERE published_at IS NULL;
