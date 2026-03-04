-- ============================================================
-- 迁移脚本：sys_dept 扩展部门岗位字段
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================
\c mes_system;

-- 所属组织名称（冗余，快速显示）
ALTER TABLE sys_dept ADD COLUMN IF NOT EXISTS org_name  VARCHAR(128);
-- 岗位名称（当 dept_type='post' 时使用）
ALTER TABLE sys_dept ADD COLUMN IF NOT EXISTS post_name VARCHAR(64);
-- 备注
ALTER TABLE sys_dept ADD COLUMN IF NOT EXISTS remark    TEXT;

-- 扩展 dept_type 说明：dept=部门 / section=科室 / post=岗位
COMMENT ON COLUMN sys_dept.dept_type  IS '部门类型 dept=部门/section=科室/post=岗位';
COMMENT ON COLUMN sys_dept.org_name   IS '所属组织名称（冗余）';
COMMENT ON COLUMN sys_dept.post_name  IS '岗位名称（dept_type=post时使用）';
COMMENT ON COLUMN sys_dept.remark     IS '备注';

-- 索引
CREATE INDEX IF NOT EXISTS idx_dept_org    ON sys_dept(org_id);
CREATE INDEX IF NOT EXISTS idx_dept_type   ON sys_dept(dept_type);
