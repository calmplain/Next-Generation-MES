-- ============================================================
-- 数据库：mes_warehouse（仓储管理模块）
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================
SELECT 'CREATE DATABASE mes_warehouse' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'mes_warehouse')\gexec
\c mes_warehouse;

-- 仓库
CREATE TABLE IF NOT EXISTS wh_warehouse (
    id          BIGSERIAL    PRIMARY KEY,
    wh_code     VARCHAR(32)  NOT NULL UNIQUE,
    wh_name     VARCHAR(64)  NOT NULL,
    wh_type     VARCHAR(32)  DEFAULT 'raw',      -- raw/wip/finished/tool
    manager     VARCHAR(64),
    location    VARCHAR(128),
    is_enabled  BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted  BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE wh_warehouse IS '仓库档案';

-- 库位
CREATE TABLE IF NOT EXISTS wh_location (
    id          BIGSERIAL    PRIMARY KEY,
    wh_id       BIGINT       NOT NULL,
    loc_code    VARCHAR(32)  NOT NULL UNIQUE,
    loc_name    VARCHAR(64),
    row_no      INT,
    col_no      INT,
    layer_no    INT,
    capacity    NUMERIC(18,4) DEFAULT 0,
    is_enabled  BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted  BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE wh_location IS '库位表';

-- 库存
CREATE TABLE IF NOT EXISTS wh_inventory (
    id          BIGSERIAL    PRIMARY KEY,
    wh_id       BIGINT       NOT NULL,
    loc_id      BIGINT,
    mat_code    VARCHAR(64)  NOT NULL,
    batch_code  VARCHAR(64),
    qty         NUMERIC(18,4) NOT NULL DEFAULT 0,
    unit        VARCHAR(16)  DEFAULT 'PCS',
    updated_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);
COMMENT ON TABLE wh_inventory IS '库存表';

-- 出入库单
CREATE TABLE IF NOT EXISTS wh_inout_order (
    id          BIGSERIAL    PRIMARY KEY,
    order_no    VARCHAR(64)  NOT NULL UNIQUE,
    order_type  VARCHAR(16)  NOT NULL,           -- in/out/transfer/adjust
    wh_id       BIGINT       NOT NULL,
    ref_no      VARCHAR(64),
    status      VARCHAR(16)  DEFAULT 'pending',  -- pending/done/cancelled
    operator    VARCHAR(64),
    remark      TEXT,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted  BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE wh_inout_order IS '出入库单';

-- 出入库明细
CREATE TABLE IF NOT EXISTS wh_inout_detail (
    id          BIGSERIAL    PRIMARY KEY,
    order_id    BIGINT       NOT NULL,
    mat_code    VARCHAR(64)  NOT NULL,
    batch_code  VARCHAR(64),
    loc_id      BIGINT,
    plan_qty    NUMERIC(18,4) DEFAULT 0,
    actual_qty  NUMERIC(18,4) DEFAULT 0,
    unit        VARCHAR(16)  DEFAULT 'PCS',
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);
COMMENT ON TABLE wh_inout_detail IS '出入库明细';

CREATE INDEX IF NOT EXISTS idx_inv_wh     ON wh_inventory(wh_id);
CREATE INDEX IF NOT EXISTS idx_inv_mat    ON wh_inventory(mat_code);
CREATE INDEX IF NOT EXISTS idx_order_type ON wh_inout_order(order_type);
CREATE INDEX IF NOT EXISTS idx_detail_ord ON wh_inout_detail(order_id);
