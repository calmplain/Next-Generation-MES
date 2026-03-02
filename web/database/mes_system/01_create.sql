-- ============================================================
-- 数据库：mes_system（系统管理模块）
-- 包含：组织管理、用户管理、角色管理、部门岗位、班次信息
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================

-- 创建数据库（首次执行，已存在则忽略）
SELECT 'CREATE DATABASE mes_system'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'mes_system')\gexec

\c mes_system;

-- ──────────────────────────────────────
-- 1. 组织管理表
-- ──────────────────────────────────────
CREATE TABLE IF NOT EXISTS sys_organization (
    id             BIGSERIAL    PRIMARY KEY,
    org_id         VARCHAR(32)  NOT NULL UNIQUE,           -- 组织编码，如 ORG-001
    org_full_name  VARCHAR(128) NOT NULL,                  -- 组织全称
    org_short_name VARCHAR(64),                            -- 组织简称
    org_type       VARCHAR(32)  NOT NULL DEFAULT 'company',-- group/company/factory/workshop/line
    parent_id      BIGINT,                                 -- 上级组织ID
    parent_name    VARCHAR(128),                           -- 上级组织名称（冗余）
    contact_person VARCHAR(64),                            -- 联系人
    phone          VARCHAR(20),                            -- 手机号
    email          VARCHAR(128),                           -- 邮箱
    tags           VARCHAR(256),                           -- 标签（逗号分隔）
    description    TEXT,                                   -- 描述
    is_enabled     BOOLEAN      NOT NULL DEFAULT TRUE,
    sort_order     INT          NOT NULL DEFAULT 0,
    created_by     VARCHAR(64),
    created_at     TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at     TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted     BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE sys_organization IS '组织管理表';

-- ──────────────────────────────────────
-- 2. 角色表
-- ──────────────────────────────────────
CREATE TABLE IF NOT EXISTS sys_role (
    id          BIGSERIAL    PRIMARY KEY,
    role_code   VARCHAR(32)  NOT NULL UNIQUE,   -- 角色代码，如 admin
    role_name   VARCHAR(64)  NOT NULL,           -- 角色名称
    description TEXT,
    is_enabled  BOOLEAN      NOT NULL DEFAULT TRUE,
    sort_order  INT          NOT NULL DEFAULT 0,
    created_by  VARCHAR(64),
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted  BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE sys_role IS '角色表';

-- ──────────────────────────────────────
-- 3. 用户表
-- ──────────────────────────────────────
CREATE TABLE IF NOT EXISTS sys_user (
    id             BIGSERIAL    PRIMARY KEY,
    user_name      VARCHAR(64)  NOT NULL UNIQUE,
    password_hash  VARCHAR(256) NOT NULL,
    real_name      VARCHAR(64),
    phone          VARCHAR(20),
    email          VARCHAR(128),
    avatar         VARCHAR(512),
    role           VARCHAR(32)  NOT NULL DEFAULT 'operator',
    org_id         BIGINT,                       -- 所属组织ID
    client_type    VARCHAR(16)  DEFAULT 'web',   -- web/pda/pad
    is_enabled     BOOLEAN      NOT NULL DEFAULT TRUE,
    last_login_at  TIMESTAMPTZ,
    created_by     VARCHAR(64),
    created_at     TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at     TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted     BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE sys_user IS '系统用户表';

-- ──────────────────────────────────────
-- 4. 部门岗位表
-- ──────────────────────────────────────
CREATE TABLE IF NOT EXISTS sys_dept (
    id          BIGSERIAL    PRIMARY KEY,
    dept_code   VARCHAR(32)  NOT NULL UNIQUE,
    dept_name   VARCHAR(64)  NOT NULL,
    parent_id   BIGINT,
    dept_type   VARCHAR(32)  DEFAULT 'dept',    -- dept/post
    org_id      BIGINT,
    manager     VARCHAR(64),
    sort_order  INT          NOT NULL DEFAULT 0,
    is_enabled  BOOLEAN      NOT NULL DEFAULT TRUE,
    description TEXT,
    created_by  VARCHAR(64),
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted  BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE sys_dept IS '部门岗位表';

-- ──────────────────────────────────────
-- 5. 班次信息表
-- ──────────────────────────────────────
CREATE TABLE IF NOT EXISTS sys_shift (
    id           BIGSERIAL    PRIMARY KEY,
    shift_code   VARCHAR(32)  NOT NULL UNIQUE,
    shift_name   VARCHAR(64)  NOT NULL,
    start_time   TIME         NOT NULL,          -- 班次开始时间
    end_time     TIME         NOT NULL,          -- 班次结束时间
    cross_day    BOOLEAN      NOT NULL DEFAULT FALSE, -- 是否跨天
    color        VARCHAR(16)  DEFAULT '#3B5BFC', -- 显示颜色
    is_enabled   BOOLEAN      NOT NULL DEFAULT TRUE,
    description  TEXT,
    created_by   VARCHAR(64),
    created_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    is_deleted   BOOLEAN      NOT NULL DEFAULT FALSE
);
COMMENT ON TABLE sys_shift IS '班次信息表';

-- ──────────────────────────────────────
-- 6. 操作日志表
-- ──────────────────────────────────────
CREATE TABLE IF NOT EXISTS sys_operation_log (
    id          BIGSERIAL    PRIMARY KEY,
    user_name   VARCHAR(64),
    action      VARCHAR(128) NOT NULL,
    module      VARCHAR(64),
    target_id   BIGINT,
    ip_address  VARCHAR(64),
    detail      TEXT,
    result      VARCHAR(16)  DEFAULT 'success',
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);
COMMENT ON TABLE sys_operation_log IS '系统操作日志表';

-- ──────────────────────────────────────
-- 索引
-- ──────────────────────────────────────
CREATE INDEX IF NOT EXISTS idx_org_type     ON sys_organization(org_type);
CREATE INDEX IF NOT EXISTS idx_org_parent   ON sys_organization(parent_id);
CREATE INDEX IF NOT EXISTS idx_user_role    ON sys_user(role);
CREATE INDEX IF NOT EXISTS idx_user_org     ON sys_user(org_id);
CREATE INDEX IF NOT EXISTS idx_dept_parent  ON sys_dept(parent_id);
CREATE INDEX IF NOT EXISTS idx_log_user     ON sys_operation_log(user_name);
CREATE INDEX IF NOT EXISTS idx_log_created  ON sys_operation_log(created_at);
