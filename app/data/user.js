// data/user.js — 用户个人中心模拟数据

// 当前登录用户信息
export const USER_INFO = {
	id: 'U-10086',
	empNo: 'EMP-20230315',
	name: '张工',
	avatar: '',   // 空则使用默认头像
	role: '设备维修工程师',
	dept: '设备科',
	workshop: 'A车间',
	phone: '138****6789',
	email: 'zhang@mes-factory.com',
	entryDate: '2023-03-15',
	skills: ['机械维修', '电气调试', 'PLC编程', '液压系统'],
	certifications: ['电工高级证', '设备维修工技师'],
}

// 工作统计摘要
export const WORK_STATS = {
	thisMonth: {
		workDays: 18,
		reportCount: 42,
		taskCompleted: 38,
		avgScore: 4.7,
	},
	total: {
		workDays: 680,
		reportCount: 1520,
		taskCompleted: 1480,
		avgScore: 4.6,
	}
}

// 报工记录
export const WORK_REPORTS = [
	{
		id: 'WR-20260214-001',
		date: '2026-02-14',
		shift: '白班',
		type: '设备维修',
		content: 'CNC-001 主轴过热排查与维修',
		device: 'CNC-001 数控车床',
		duration: '3.5 小时',
		status: 'approved',
		score: 5,
	},
	{
		id: 'WR-20260214-002',
		date: '2026-02-14',
		shift: '白班',
		type: '日常保养',
		content: 'CNC-003 二级保养（冷却系统/液压系统）',
		device: 'CNC-003 数控铣床',
		duration: '2.0 小时',
		status: 'approved',
		score: 5,
	},
	{
		id: 'WR-20260213-001',
		date: '2026-02-13',
		shift: '白班',
		type: '故障维修',
		content: 'INJ-003 液压泵更换及调试',
		device: 'INJ-003 注塑机',
		duration: '4.0 小时',
		status: 'approved',
		score: 4,
	},
	{
		id: 'WR-20260213-002',
		date: '2026-02-13',
		shift: '白班',
		type: '设备点检',
		content: 'A车间1号产线全设备巡检',
		device: '产线全设备',
		duration: '1.5 小时',
		status: 'approved',
		score: 5,
	},
	{
		id: 'WR-20260212-001',
		date: '2026-02-12',
		shift: '白班',
		type: '技术支持',
		content: '协助调试 GRD-002 磨床加工精度',
		device: 'GRD-002 磨床',
		duration: '2.5 小时',
		status: 'pending',
		score: 0,
	},
	{
		id: 'WR-20260211-001',
		date: '2026-02-11',
		shift: '夜班',
		type: '紧急维修',
		content: 'CNC-002 主轴电机烧毁紧急更换',
		device: 'CNC-002 数控车床',
		duration: '5.0 小时',
		status: 'approved',
		score: 5,
	},
	{
		id: 'WR-20260210-001',
		date: '2026-02-10',
		shift: '白班',
		type: '换刀作业',
		content: 'CNC-001 T03/T08/T12 刀位更换',
		device: 'CNC-001 数控车床',
		duration: '1.0 小时',
		status: 'approved',
		score: 4,
	},
]

// 报工状态
export const REPORT_STATUS = {
	pending:  { label: '待审核', color: '#e6a817', bg: 'rgba(230,168,23,0.08)' },
	approved: { label: '已通过', color: '#10b981', bg: 'rgba(16,185,129,0.08)' },
	rejected: { label: '已驳回', color: '#e84d4d', bg: 'rgba(232,77,77,0.08)' },
}

// 我的待办
export const MY_TODOS = [
	{
		id: 'TD-001', title: 'CNC-001 主轴过热报警处理',
		module: '设备管理', type: '报警处理', priority: 'urgent',
		time: '2026-02-14 09:15', deadline: '2026-02-14 12:00',
		status: 'pending', route: '/pages/repair/index',
	},
	{
		id: 'TD-002', title: 'A3产线安灯呼叫 - 物料短缺',
		module: '安灯管理', type: '安灯响应', priority: 'high',
		time: '2026-02-14 09:45', deadline: '2026-02-14 11:00',
		status: 'doing', route: '',
	},
	{
		id: 'TD-003', title: 'CNC-003 二级保养执行',
		module: '维保计划', type: '保养任务', priority: 'normal',
		time: '2026-02-14 08:00', deadline: '2026-02-14 17:00',
		status: 'pending', route: '/pages/maintenance/task-list',
	},
	{
		id: 'TD-004', title: 'T-102 铣刀寿命到期更换',
		module: '刀具管理', type: '换刀任务', priority: 'high',
		time: '2026-02-14 07:30', deadline: '2026-02-14 10:00',
		status: 'doing', route: '/pages/tool/mount',
	},
	{
		id: 'TD-005', title: '工单 WX-2026-010 维修审核',
		module: '设备维修', type: '审核任务', priority: 'normal',
		time: '2026-02-13 18:00', deadline: '2026-02-14 12:00',
		status: 'pending', route: '/pages/repair/index',
	},
	{
		id: 'TD-006', title: '备件申领单 LY-0214-003 审批',
		module: '备件管理', type: '审批任务', priority: 'normal',
		time: '2026-02-14 08:30', deadline: '2026-02-14 16:00',
		status: 'pending', route: '/pages/spare/requisition',
	},
	{
		id: 'TD-007', title: '批次 #20260213 SPC异常复查',
		module: '质量管理', type: '质量处理', priority: 'high',
		time: '2026-02-13 16:00', deadline: '2026-02-14 09:00',
		status: 'overdue', route: '',
	},
	{
		id: 'TD-008', title: 'GRD-002 磨床日常点检',
		module: '设备管理', type: '点检任务', priority: 'low',
		time: '2026-02-14 06:00', deadline: '2026-02-14 18:00',
		status: 'done', route: '',
	},
]

// 待办优先级
export const TODO_PRIORITY = {
	urgent: { label: '紧急', color: '#ef4444', bg: 'rgba(239,68,68,0.08)' },
	high:   { label: '较高', color: '#f59e0b', bg: 'rgba(245,158,11,0.08)' },
	normal: { label: '一般', color: '#2b6eff', bg: 'rgba(43,110,255,0.08)' },
	low:    { label: '较低', color: '#7a8599', bg: 'rgba(122,133,153,0.08)' },
}

// 待办状态
export const TODO_STATUS = {
	pending:  { label: '待处理', color: '#e6a817', bg: 'rgba(230,168,23,0.08)' },
	doing:    { label: '处理中', color: '#2b6eff', bg: 'rgba(43,110,255,0.08)' },
	overdue:  { label: '已超期', color: '#ef4444', bg: 'rgba(239,68,68,0.08)' },
	done:     { label: '已完成', color: '#10b981', bg: 'rgba(16,185,129,0.08)' },
}

// 评分记录（月度）
export const SCORE_RECORDS = [
	{ month: '2026-02', score: 4.7, rank: 2, total: 28, label: '优秀' },
	{ month: '2026-01', score: 4.5, rank: 5, total: 28, label: '优秀' },
	{ month: '2025-12', score: 4.8, rank: 1, total: 28, label: '卓越' },
	{ month: '2025-11', score: 4.3, rank: 8, total: 28, label: '良好' },
	{ month: '2025-10', score: 4.6, rank: 3, total: 28, label: '优秀' },
	{ month: '2025-09', score: 4.4, rank: 6, total: 28, label: '优秀' },
]

// 评分等级
export const SCORE_LEVELS = {
	'卓越': { color: '#f59e0b', bg: 'rgba(245,158,11,0.1)' },
	'优秀': { color: '#2b6eff', bg: 'rgba(43,110,255,0.1)' },
	'良好': { color: '#10b981', bg: 'rgba(16,185,129,0.1)' },
	'合格': { color: '#7a8599', bg: 'rgba(122,133,153,0.1)' },
	'待改进': { color: '#e84d4d', bg: 'rgba(232,77,77,0.1)' },
}
