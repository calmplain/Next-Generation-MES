-- ============================================================
-- 迁移脚本：sys_role 扩展角色字段
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================
\c mes_system;

-- 角色类型：system=系统角色 / business=业务角色 / custom=自定义
ALTER TABLE sys_role ADD COLUMN IF NOT EXISTS role_type   VARCHAR(32) DEFAULT 'business';
-- 权限列表（JSON 数组字符串，如 ["sys:user:view","sys:org:edit"]）
ALTER TABLE sys_role ADD COLUMN IF NOT EXISTS permissions TEXT;
-- 备注
ALTER TABLE sys_role ADD COLUMN IF NOT EXISTS remark      TEXT;

COMMENT ON COLUMN sys_role.role_type   IS '角色类型 system/business/custom';
COMMENT ON COLUMN sys_role.permissions IS '权限列表（JSON字符串）';
COMMENT ON COLUMN sys_role.remark      IS '备注';

-- 索引
CREATE INDEX IF NOT EXISTS idx_role_type ON sys_role(role_type);
