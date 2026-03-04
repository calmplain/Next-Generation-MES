-- ============================================================
-- 迁移脚本：sys_shift 扩展班次字段
-- 版权：江川智联科技股份有限公司 MES系统 © 2025
-- ============================================================
\c mes_system;

-- 休息时长（分钟）
ALTER TABLE sys_shift ADD COLUMN IF NOT EXISTS rest_minutes  INT NOT NULL DEFAULT 0;
-- 工作时长（分钟）
ALTER TABLE sys_shift ADD COLUMN IF NOT EXISTS work_minutes  INT NOT NULL DEFAULT 0;
-- 备注
ALTER TABLE sys_shift ADD COLUMN IF NOT EXISTS remark        TEXT;

COMMENT ON COLUMN sys_shift.rest_minutes IS '休息时长（分钟）';
COMMENT ON COLUMN sys_shift.work_minutes IS '工作时长（分钟）';
COMMENT ON COLUMN sys_shift.remark       IS '备注';
