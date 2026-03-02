-- ============================================================
-- 数据库：mes_quality（质量管理模块）
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================
SELECT 'CREATE DATABASE mes_quality' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'mes_quality')\gexec
\c mes_quality;

-- 检验项目
CREATE TABLE IF NOT EXISTS qc_item (
    id          BIGSERIAL    PRIMARY KEY,
    item_code   VARCHAR(32)  NOT NULL UNIQUE,
    item_name   VARCHAR(64)  NOT NULL,
    item_type   VARCHAR(16)  DEFAULT 'measure',  -- measure/attribute
    unit        VARCHAR(16),
    std_value   NUMERIC(18,4),
    upper_limit NUMERIC(18,4),
    lower_limit NUMERIC(18,4),
    is_enabled  BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted  BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE qc_item IS '检验项目表';

-- 检验单
CREATE TABLE IF NOT EXISTS qc_inspection (
    id          BIGSERIAL    PRIMARY KEY,
    ins_no      VARCHAR(64)  NOT NULL UNIQUE,
    ins_type    VARCHAR(16)  DEFAULT 'ipqc',     -- iqc/ipqc/oqc/fqc
    wo_no       VARCHAR(64),
    product_code VARCHAR(64),
    batch_code  VARCHAR(64),
    sample_qty  INT          DEFAULT 0,
    pass_qty    INT          DEFAULT 0,
    fail_qty    INT          DEFAULT 0,
    result      VARCHAR(16)  DEFAULT 'pending',  -- pending/pass/fail/conditional
    inspector   VARCHAR(64),
    ins_time    TIMESTAMPTZ  DEFAULT NOW(),
    remark      TEXT,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted  BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE qc_inspection IS '检验单';

-- 检验明细
CREATE TABLE IF NOT EXISTS qc_inspection_detail (
    id          BIGSERIAL    PRIMARY KEY,
    ins_id      BIGINT       NOT NULL,
    item_id     BIGINT       NOT NULL,
    actual_value NUMERIC(18,4),
    result      VARCHAR(16)  DEFAULT 'pass',
    remark      TEXT,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);
COMMENT ON TABLE qc_inspection_detail IS '检验明细';

-- 不良记录
CREATE TABLE IF NOT EXISTS qc_defect (
    id           BIGSERIAL    PRIMARY KEY,
    ins_id       BIGINT,
    wo_no        VARCHAR(64),
    sn           VARCHAR(128),
    defect_code  VARCHAR(32)  NOT NULL,
    defect_name  VARCHAR(64),
    defect_qty   INT          DEFAULT 1,
    location     VARCHAR(64),
    cause        TEXT,
    action       TEXT,
    status       VARCHAR(16)  DEFAULT 'open',    -- open/rework/scrap/closed
    created_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted   BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE qc_defect IS '不良记录表';

CREATE INDEX IF NOT EXISTS idx_ins_type    ON qc_inspection(ins_type);
CREATE INDEX IF NOT EXISTS idx_ins_wo      ON qc_inspection(wo_no);
CREATE INDEX IF NOT EXISTS idx_detail_ins  ON qc_inspection_detail(ins_id);
CREATE INDEX IF NOT EXISTS idx_defect_wo   ON qc_defect(wo_no);
