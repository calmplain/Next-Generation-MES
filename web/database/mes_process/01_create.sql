-- ============================================================
-- 数据库：mes_process（工艺管理模块）
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================
SELECT 'CREATE DATABASE mes_process' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'mes_process')\gexec
\c mes_process;

-- 工艺路线
CREATE TABLE IF NOT EXISTS proc_route (
    id           BIGSERIAL    PRIMARY KEY,
    route_code   VARCHAR(32)  NOT NULL UNIQUE,
    route_name   VARCHAR(128) NOT NULL,
    product_code VARCHAR(64),
    version      VARCHAR(16)  DEFAULT '1.0',
    status       VARCHAR(16)  DEFAULT 'draft',  -- draft/active/obsolete
    description  TEXT,
    created_by   VARCHAR(64),
    created_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted   BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE proc_route IS '工艺路线表';

-- 工序
CREATE TABLE IF NOT EXISTS proc_operation (
    id             BIGSERIAL    PRIMARY KEY,
    route_id       BIGINT       NOT NULL,
    op_code        VARCHAR(32)  NOT NULL,
    op_name        VARCHAR(64)  NOT NULL,
    seq_no         INT          NOT NULL DEFAULT 1,
    station_type   VARCHAR(32),                  -- 工站类型
    std_time       NUMERIC(10,2),                -- 标准工时（分钟）
    is_key_op      BOOLEAN      NOT NULL DEFAULT FALSE,
    description    TEXT,
    created_at     TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at     TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted     BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE proc_operation IS '工序表';

-- 工艺参数
CREATE TABLE IF NOT EXISTS proc_parameter (
    id           BIGSERIAL    PRIMARY KEY,
    op_id        BIGINT       NOT NULL,
    param_code   VARCHAR(32)  NOT NULL,
    param_name   VARCHAR(64)  NOT NULL,
    param_type   VARCHAR(16)  DEFAULT 'number', -- number/text/bool
    unit         VARCHAR(16),
    std_value    VARCHAR(128),
    upper_limit  NUMERIC(18,4),
    lower_limit  NUMERIC(18,4),
    created_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted   BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE proc_parameter IS '工艺参数表';

CREATE INDEX IF NOT EXISTS idx_proc_op_route ON proc_operation(route_id);
CREATE INDEX IF NOT EXISTS idx_proc_param_op ON proc_parameter(op_id);
