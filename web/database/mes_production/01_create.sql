-- ============================================================
-- 数据库：mes_production（生产管理模块）
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================
SELECT 'CREATE DATABASE mes_production' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'mes_production')\gexec
\c mes_production;

-- 生产工单
CREATE TABLE IF NOT EXISTS prod_work_order (
    id           BIGSERIAL    PRIMARY KEY,
    wo_no        VARCHAR(64)  NOT NULL UNIQUE,   -- 工单号
    product_code VARCHAR(64)  NOT NULL,
    product_name VARCHAR(128),
    plan_qty     INT          NOT NULL DEFAULT 0,
    actual_qty   INT          NOT NULL DEFAULT 0,
    ng_qty       INT          NOT NULL DEFAULT 0,
    route_code   VARCHAR(32),
    line_code    VARCHAR(32),
    shift_code   VARCHAR(32),
    plan_start   TIMESTAMPTZ,
    plan_end     TIMESTAMPTZ,
    actual_start TIMESTAMPTZ,
    actual_end   TIMESTAMPTZ,
    status       VARCHAR(16)  NOT NULL DEFAULT 'pending', -- pending/running/paused/done/closed
    priority     INT          DEFAULT 5,
    created_by   VARCHAR(64),
    created_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted   BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE prod_work_order IS '生产工单';

-- 生产过站记录（SFC）
CREATE TABLE IF NOT EXISTS prod_sfc_record (
    id          BIGSERIAL    PRIMARY KEY,
    wo_id       BIGINT       NOT NULL,
    sn          VARCHAR(128) NOT NULL,            -- 序列号/条码
    op_code     VARCHAR(32)  NOT NULL,            -- 工序代码
    station     VARCHAR(64),
    result      VARCHAR(16)  DEFAULT 'pass',      -- pass/fail/rework
    operator    VARCHAR(64),
    start_at    TIMESTAMPTZ,
    end_at      TIMESTAMPTZ,
    cycle_time  NUMERIC(10,2),                    -- 实际工时（秒）
    remark      TEXT,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);
COMMENT ON TABLE prod_sfc_record IS '生产过站记录';

-- 报工记录
CREATE TABLE IF NOT EXISTS prod_report (
    id          BIGSERIAL    PRIMARY KEY,
    wo_id       BIGINT       NOT NULL,
    report_qty  INT          NOT NULL DEFAULT 0,
    ng_qty      INT          NOT NULL DEFAULT 0,
    shift_code  VARCHAR(32),
    operator    VARCHAR(64),
    report_time TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    remark      TEXT
);
COMMENT ON TABLE prod_report IS '生产报工记录';

CREATE INDEX IF NOT EXISTS idx_wo_status   ON prod_work_order(status);
CREATE INDEX IF NOT EXISTS idx_wo_line     ON prod_work_order(line_code);
CREATE INDEX IF NOT EXISTS idx_sfc_wo      ON prod_sfc_record(wo_id);
CREATE INDEX IF NOT EXISTS idx_sfc_sn      ON prod_sfc_record(sn);
CREATE INDEX IF NOT EXISTS idx_report_wo   ON prod_report(wo_id);
