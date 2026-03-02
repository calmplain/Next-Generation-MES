-- ============================================================
-- 数据库：mes_material（物料管理模块）
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================
SELECT 'CREATE DATABASE mes_material' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'mes_material')\gexec
\c mes_material;

-- 物料主档
CREATE TABLE IF NOT EXISTS mat_material (
    id            BIGSERIAL    PRIMARY KEY,
    mat_code      VARCHAR(64)  NOT NULL UNIQUE,
    mat_name      VARCHAR(128) NOT NULL,
    mat_type      VARCHAR(32)  DEFAULT 'raw',   -- raw/semi/finished/consumable
    unit          VARCHAR(16)  NOT NULL DEFAULT 'PCS',
    spec          VARCHAR(256),                  -- 规格型号
    brand         VARCHAR(64),
    supplier_code VARCHAR(64),
    safety_stock  NUMERIC(18,4) DEFAULT 0,
    is_enabled    BOOLEAN      NOT NULL DEFAULT TRUE,
    description   TEXT,
    created_by    VARCHAR(64),
    created_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted    BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE mat_material IS '物料主档';

-- 物料批次
CREATE TABLE IF NOT EXISTS mat_batch (
    id           BIGSERIAL    PRIMARY KEY,
    mat_id       BIGINT       NOT NULL,
    batch_code   VARCHAR(64)  NOT NULL UNIQUE,
    qty          NUMERIC(18,4) NOT NULL DEFAULT 0,
    mfg_date     DATE,
    exp_date     DATE,
    supplier     VARCHAR(128),
    status       VARCHAR(16)  DEFAULT 'active', -- active/consumed/scrapped
    created_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted   BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE mat_batch IS '物料批次表';

-- 物料出入库记录
CREATE TABLE IF NOT EXISTS mat_transaction (
    id          BIGSERIAL    PRIMARY KEY,
    mat_id      BIGINT       NOT NULL,
    batch_id    BIGINT,
    tx_type     VARCHAR(16)  NOT NULL,           -- in/out/adjust/scrap
    qty         NUMERIC(18,4) NOT NULL,
    ref_no      VARCHAR(64),                     -- 关联单号
    location    VARCHAR(64),                     -- 库位
    operator    VARCHAR(64),
    remark      TEXT,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);
COMMENT ON TABLE mat_transaction IS '物料出入库流水';

CREATE INDEX IF NOT EXISTS idx_mat_type    ON mat_material(mat_type);
CREATE INDEX IF NOT EXISTS idx_batch_mat   ON mat_batch(mat_id);
CREATE INDEX IF NOT EXISTS idx_tx_mat      ON mat_transaction(mat_id);
CREATE INDEX IF NOT EXISTS idx_tx_created  ON mat_transaction(created_at);
