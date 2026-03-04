-- ============================================================
-- 迁移脚本：sys_user 扩展员工字段
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================
\c mes_system;

-- 工号（员工编号，唯一）
ALTER TABLE sys_user ADD COLUMN IF NOT EXISTS job_number       VARCHAR(32);
-- 性别：male / female
ALTER TABLE sys_user ADD COLUMN IF NOT EXISTS gender           VARCHAR(8)   DEFAULT 'male';
-- 部门名称（冗余字段，快速展示）
ALTER TABLE sys_user ADD COLUMN IF NOT EXISTS dept_name        VARCHAR(64);
-- 所属产线
ALTER TABLE sys_user ADD COLUMN IF NOT EXISTS production_line  VARCHAR(64);
-- 紧急联系人
ALTER TABLE sys_user ADD COLUMN IF NOT EXISTS emergency_contact VARCHAR(64);
-- 岗位认证状态：none / pending / certified / expired
ALTER TABLE sys_user ADD COLUMN IF NOT EXISTS cert_status      VARCHAR(16)  DEFAULT 'none';
-- 入职日期
ALTER TABLE sys_user ADD COLUMN IF NOT EXISTS hire_date        DATE;
-- 排班类型：day_shift / night_shift / rotation / flexible
ALTER TABLE sys_user ADD COLUMN IF NOT EXISTS schedule_type    VARCHAR(32);
-- 备注
ALTER TABLE sys_user ADD COLUMN IF NOT EXISTS remark           TEXT;

-- 工号唯一索引（非空且未删除时唯一）
CREATE UNIQUE INDEX IF NOT EXISTS idx_user_job_number
    ON sys_user(job_number)
    WHERE job_number IS NOT NULL AND is_deleted = FALSE;

COMMENT ON COLUMN sys_user.job_number        IS '工号';
COMMENT ON COLUMN sys_user.gender            IS '性别 male/female';
COMMENT ON COLUMN sys_user.dept_name         IS '部门名称';
COMMENT ON COLUMN sys_user.production_line   IS '所属产线';
COMMENT ON COLUMN sys_user.emergency_contact IS '紧急联系人';
COMMENT ON COLUMN sys_user.cert_status       IS '岗位认证状态 none/pending/certified/expired';
COMMENT ON COLUMN sys_user.hire_date         IS '入职日期';
COMMENT ON COLUMN sys_user.schedule_type     IS '排班类型';
COMMENT ON COLUMN sys_user.remark            IS '备注';
