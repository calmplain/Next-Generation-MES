-- ============================================================
-- 初始数据：mes_system
-- ============================================================
\c mes_system;

-- 初始角色
INSERT INTO sys_role (role_code, role_name, description, sort_order) VALUES
  ('admin',    '系统管理员', '拥有所有权限',   1),
  ('manager',  '生产主管',   '管理生产相关模块', 2),
  ('operator', '操作员',     '执行生产操作',   3),
  ('viewer',   '只读用户',   '仅查看数据',     4)
ON CONFLICT (role_code) DO NOTHING;

-- 初始组织
INSERT INTO sys_organization (org_id, org_full_name, org_short_name, org_type, sort_order) VALUES
  ('ORG-001', '江川智联科技股份有限公司', '江川智联', 'group',   1),
  ('ORG-002', '华南制造事业部',           '华南事业部', 'company', 2),
  ('ORG-003', '深圳智能工厂',             '深圳工厂',  'factory', 3),
  ('ORG-004', 'SMT 车间',                 'SMT车间',   'workshop',4),
  ('ORG-005', 'A 产线',                   'A产线',     'line',    5)
ON CONFLICT (org_id) DO NOTHING;

-- 初始班次
INSERT INTO sys_shift (shift_code, shift_name, start_time, end_time, color) VALUES
  ('SHIFT-A', '早班', '08:00', '16:00', '#3B5BFC'),
  ('SHIFT-B', '中班', '16:00', '00:00', '#F59E0B'),
  ('SHIFT-C', '晚班', '00:00', '08:00', '#8B5CF6')
ON CONFLICT (shift_code) DO NOTHING;

-- 初始管理员用户（密码: Admin@2025，BCrypt hash 仅供参考，实际由后端生成）
INSERT INTO sys_user (user_name, password_hash, real_name, role, client_type) VALUES
  ('admin', '$2a$11$placeholder_hash_admin', '系统管理员', 'admin', 'web')
ON CONFLICT (user_name) DO NOTHING;
