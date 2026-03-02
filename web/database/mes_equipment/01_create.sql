-- ============================================================
-- 数据库：mes_equipment（设备管理模块）
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================
SELECT 'CREATE DATABASE mes_equipment' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'mes_equipment')\gexec
\c mes_equipment;

-- 设备档案
CREATE TABLE IF NOT EXISTS eqp_equipment (
    id           BIGSERIAL    PRIMARY KEY,
    eqp_code     VARCHAR(32)  NOT NULL UNIQUE,
    eqp_name     VARCHAR(128) NOT NULL,
    eqp_type     VARCHAR(32),
    model        VARCHAR(64),
    manufacturer VARCHAR(128),
    serial_no    VARCHAR(64),
    location     VARCHAR(64),
    line_code    VARCHAR(32),
    status       VARCHAR(16)  DEFAULT 'idle',    -- running/idle/fault/maintain
    install_date DATE,
    warranty_end DATE,
    is_enabled   BOOLEAN      NOT NULL DEFAULT TRUE,
    description  TEXT,
    created_by   VARCHAR(64),
    created_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted   BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE eqp_equipment IS '设备档案';

-- 设备状态记录
CREATE TABLE IF NOT EXISTS eqp_status_log (
    id          BIGSERIAL    PRIMARY KEY,
    eqp_id      BIGINT       NOT NULL,
    status      VARCHAR(16)  NOT NULL,
    remark      TEXT,
    operator    VARCHAR(64),
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);
COMMENT ON TABLE eqp_status_log IS '设备状态变更记录';

-- 保养计划
CREATE TABLE IF NOT EXISTS eqp_maintenance_plan (
    id           BIGSERIAL    PRIMARY KEY,
    eqp_id       BIGINT       NOT NULL,
    plan_type    VARCHAR(32)  DEFAULT 'routine', -- routine/preventive/repair
    plan_name    VARCHAR(64)  NOT NULL,
    cycle_days   INT          DEFAULT 30,
    last_done    DATE,
    next_plan    DATE,
    status       VARCHAR(16)  DEFAULT 'pending', -- pending/done/overdue
    executor     VARCHAR(64),
    remark       TEXT,
    created_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted   BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE eqp_maintenance_plan IS '设备保养计划';

-- 报修工单
CREATE TABLE IF NOT EXISTS eqp_repair_order (
    id           BIGSERIAL    PRIMARY KEY,
    repair_no    VARCHAR(64)  NOT NULL UNIQUE,
    eqp_id       BIGINT       NOT NULL,
    fault_desc   TEXT         NOT NULL,
    fault_level  VARCHAR(16)  DEFAULT 'normal',  -- minor/normal/critical
    report_by    VARCHAR(64),
    repair_by    VARCHAR(64),
    status       VARCHAR(16)  DEFAULT 'open',    -- open/repairing/done/closed
    start_at     TIMESTAMPTZ,
    end_at       TIMESTAMPTZ,
    remark       TEXT,
    created_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted   BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE eqp_repair_order IS '设备报修工单';

CREATE INDEX IF NOT EXISTS idx_eqp_status  ON eqp_equipment(status);
CREATE INDEX IF NOT EXISTS idx_eqp_line    ON eqp_equipment(line_code);
CREATE INDEX IF NOT EXISTS idx_maint_eqp   ON eqp_maintenance_plan(eqp_id);
CREATE INDEX IF NOT EXISTS idx_repair_eqp  ON eqp_repair_order(eqp_id);
