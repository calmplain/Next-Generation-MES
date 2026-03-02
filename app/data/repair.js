// data/repair.js — 设备维修模拟数据

// 故障类型
export const FAULT_TYPES = [
	{ id: 'ft-1', name: '机械故障' },
	{ id: 'ft-2', name: '电气故障' },
	{ id: 'ft-3', name: '液压故障' },
	{ id: 'ft-4', name: '气动故障' },
	{ id: 'ft-5', name: '软件故障' },
	{ id: 'ft-6', name: '其他' },
]

// 紧急程度
export const URGENCY_LEVELS = [
	{ id: 'ug-1', name: '紧急', color: '#e84d4d' },
	{ id: 'ug-2', name: '一般', color: '#e6a817' },
	{ id: 'ug-3', name: '低优先', color: '#7a8599' },
]

// 维修工列表
export const WORKERS = [
	{ id: 'wk-01', name: '张工', dept: '设备科', skill: '机械/电气' },
	{ id: 'wk-02', name: '刘工', dept: '设备科', skill: '电气/PLC' },
	{ id: 'wk-03', name: '王工', dept: '设备科', skill: '液压/气动' },
	{ id: 'wk-04', name: '赵工', dept: '工程部', skill: '机械/焊接' },
]

// 维修结果
export const REPAIR_RESULTS = [
	{ id: 'rr-1', name: '已修复' },
	{ id: 'rr-2', name: '需跟进' },
	{ id: 'rr-3', name: '无法修复' },
]

// Tab 配置
export const REPAIR_TABS = [
	{ key: 'report', label: '设备报修' },
	{ key: 'todo', label: '待办报修' },
	{ key: 'task', label: '报修任务' },
	{ key: 'done', label: '已完成' },
	{ key: 'closed', label: '办结报修' },
]

// 状态配置
export const REPAIR_STATUS = {
	pending_review: { label: '待审核', color: '#e6a817', bg: 'rgba(230,168,23,0.08)' },
	rejected:       { label: '已驳回', color: '#e84d4d', bg: 'rgba(232,77,77,0.08)' },
	approved:       { label: '待指派', color: '#8b5cf6', bg: 'rgba(139,92,246,0.08)' },
	assigned:       { label: '已指派', color: '#2b6eff', bg: 'rgba(43,110,255,0.08)' },
	accepted:       { label: '处理中', color: '#06b6d4', bg: 'rgba(6,182,212,0.08)' },
	completed:      { label: '已完成', color: '#10b981', bg: 'rgba(16,185,129,0.08)' },
	closed:         { label: '已办结', color: '#7a8599', bg: 'rgba(122,133,153,0.08)' },
}

// 工单数据
export const REPAIR_ORDERS = [
	// 待审核
	{
		id: 'WX-2026-001',
		status: 'pending_review',
		workshop: 'A车间', line: 'A1 产线', equipment: 'CNC-12 加工中心', equipCode: 'CNC-12',
		faultType: '电气故障', urgency: '紧急', urgencyColor: '#e84d4d',
		isShutdown: true,
		faultDesc: '主轴电机启动后异常抖动，伴有高频噪音，疑似变频器输出不稳定或编码器信号异常。',
		photos: [],
		reporter: '李操作工', reporterDept: 'A车间',
		reportTime: '2026-02-14 09:15',
		assignee: '', assignTime: '', requireTime: '', assignNote: '',
		repairCause: '', repairAction: '', repairResult: '', repairTime: '', repairDuration: '',
		reviewer: '', reviewTime: '', reviewNote: '',
		closeTime: '',
	},
	{
		id: 'WX-2026-002',
		status: 'pending_review',
		workshop: 'B车间', line: 'B2 产线', equipment: 'INV-B2 变频器', equipCode: 'INV-B2',
		faultType: '电气故障', urgency: '一般', urgencyColor: '#e6a817',
		isShutdown: false,
		faultDesc: '变频器运行过程中偶发过载报警E-OL1，频率约每2小时出现一次，手动复位后可恢复。',
		photos: [],
		reporter: '周操作工', reporterDept: 'B车间',
		reportTime: '2026-02-14 10:30',
		assignee: '', assignTime: '', requireTime: '', assignNote: '',
		repairCause: '', repairAction: '', repairResult: '', repairTime: '', repairDuration: '',
		reviewer: '', reviewTime: '', reviewNote: '',
		closeTime: '',
	},
	// 待指派（已审核）
	{
		id: 'WX-2026-003',
		status: 'approved',
		workshop: 'C车间', line: 'C1 产线', equipment: 'CNC-05 数控铣床', equipCode: 'CNC-05',
		faultType: '液压故障', urgency: '一般', urgencyColor: '#e6a817',
		isShutdown: false,
		faultDesc: 'Y轴液压缸回程速度明显变慢，液压油温偏高，疑似密封件老化或液压阀内泄。',
		photos: [],
		reporter: '陈操作工', reporterDept: 'C车间',
		reportTime: '2026-02-13 14:20',
		reviewer: '李主管', reviewTime: '2026-02-13 15:00', reviewNote: '已确认，需尽快安排维修',
		assignee: '', assignTime: '', requireTime: '', assignNote: '',
		repairCause: '', repairAction: '', repairResult: '', repairTime: '', repairDuration: '',
		closeTime: '',
	},
	// 已指派
	{
		id: 'WX-2026-004',
		status: 'assigned',
		workshop: 'A车间', line: 'A3 产线', equipment: 'CNC-07 数控车床', equipCode: 'CNC-07',
		faultType: '机械故障', urgency: '紧急', urgencyColor: '#e84d4d',
		isShutdown: true,
		faultDesc: '主轴在高速运转时出现明显振动，加工表面粗糙度超差。主轴轴承可能需要更换。',
		photos: [],
		reporter: '王操作工', reporterDept: 'A车间',
		reportTime: '2026-02-13 08:45',
		reviewer: '李主管', reviewTime: '2026-02-13 09:10', reviewNote: '',
		assignee: '张工', assignTime: '2026-02-13 09:20', requireTime: '2026-02-14 18:00', assignNote: '优先处理，备件已备好',
		repairCause: '', repairAction: '', repairResult: '', repairTime: '', repairDuration: '',
		closeTime: '',
	},
	// 处理中
	{
		id: 'WX-2026-005',
		status: 'accepted',
		workshop: 'B车间', line: 'B1 产线', equipment: 'CNC-03 数控磨床', equipCode: 'CNC-03',
		faultType: '机械故障', urgency: '一般', urgencyColor: '#e6a817',
		isShutdown: false,
		faultDesc: 'X轴丝杠间隙偏大，定位精度下降至0.02mm以上，影响加工精度。',
		photos: [],
		reporter: '赵操作工', reporterDept: 'B车间',
		reportTime: '2026-02-12 16:00',
		reviewer: '王主管', reviewTime: '2026-02-12 16:30', reviewNote: '',
		assignee: '赵工', assignTime: '2026-02-12 17:00', requireTime: '2026-02-15 18:00', assignNote: '',
		repairCause: '丝杠螺母磨损', repairAction: '正在调整预紧力，必要时更换螺母', repairResult: '', repairTime: '2026-02-14 08:00', repairDuration: '',
		closeTime: '',
	},
	// 已完成
	{
		id: 'WX-2026-006',
		status: 'completed',
		workshop: 'A车间', line: 'A1 产线', equipment: 'CNC-02 数控车床', equipCode: 'CNC-02',
		faultType: '气动故障', urgency: '低优先', urgencyColor: '#7a8599',
		isShutdown: false,
		faultDesc: '尾座气缸夹紧力不足，气管接头处有轻微漏气。',
		photos: [],
		reporter: '李操作工', reporterDept: 'A车间',
		reportTime: '2026-02-11 10:30',
		reviewer: '李主管', reviewTime: '2026-02-11 11:00', reviewNote: '',
		assignee: '王工', assignTime: '2026-02-11 11:15', requireTime: '2026-02-12 18:00', assignNote: '',
		repairCause: '气管快接头密封圈老化', repairAction: '更换快接头密封圈，重新缠绕生料带', repairResult: '已修复', repairTime: '2026-02-11 14:00', repairDuration: '2.5小时',
		closeTime: '',
	},
	// 已驳回
	{
		id: 'WX-2026-007',
		status: 'rejected',
		workshop: 'A车间', line: 'A3 产线', equipment: 'CNC-08 数控车床', equipCode: 'CNC-08',
		faultType: '其他', urgency: '低优先', urgencyColor: '#7a8599',
		isShutdown: false,
		faultDesc: '机床外防护罩刮伤掉漆，不影响使用。',
		photos: [],
		reporter: '钱操作工', reporterDept: 'A车间',
		reportTime: '2026-02-10 15:00',
		reviewer: '李主管', reviewTime: '2026-02-10 15:30', reviewNote: '非设备故障，列入日常维护计划即可，不需走维修工单',
		assignee: '', assignTime: '', requireTime: '', assignNote: '',
		repairCause: '', repairAction: '', repairResult: '', repairTime: '', repairDuration: '',
		closeTime: '',
	},
	// 已办结
	{
		id: 'WX-2026-008',
		status: 'closed',
		workshop: 'B车间', line: 'B2 产线', equipment: 'PLC-B2 控制器', equipCode: 'PLC-B2',
		faultType: '软件故障', urgency: '紧急', urgencyColor: '#e84d4d',
		isShutdown: true,
		faultDesc: 'PLC程序运行异常，IO模块通讯间歇性中断，导致产线停线。',
		photos: [],
		reporter: '孙操作工', reporterDept: 'B车间',
		reportTime: '2026-02-09 07:30',
		reviewer: '王主管', reviewTime: '2026-02-09 07:45', reviewNote: '紧急处理',
		assignee: '刘工', assignTime: '2026-02-09 07:50', requireTime: '2026-02-09 12:00', assignNote: '立即处理',
		repairCause: 'IO模块端子松动导致通讯不稳', repairAction: '重新紧固端子，更新PLC程序校验逻辑', repairResult: '已修复', repairTime: '2026-02-09 10:00', repairDuration: '2小时',
		closeTime: '2026-02-09 14:00',
	},
	{
		id: 'WX-2026-009',
		status: 'closed',
		workshop: 'A车间', line: 'A1 产线', equipment: 'CNC-01 数控车床', equipCode: 'CNC-01',
		faultType: '机械故障', urgency: '一般', urgencyColor: '#e6a817',
		isShutdown: false,
		faultDesc: '冷却液泵流量不足，加工时冷却效果差。',
		photos: [],
		reporter: '李操作工', reporterDept: 'A车间',
		reportTime: '2026-02-08 09:00',
		reviewer: '李主管', reviewTime: '2026-02-08 09:20', reviewNote: '',
		assignee: '张工', assignTime: '2026-02-08 09:30', requireTime: '2026-02-09 18:00', assignNote: '',
		repairCause: '冷却液泵叶轮磨损', repairAction: '更换泵叶轮，清洗滤网', repairResult: '已修复', repairTime: '2026-02-08 14:30', repairDuration: '4小时',
		closeTime: '2026-02-08 16:00',
	},
]

// 单号生成
let repairSeq = 10
export function genRepairNo() {
	const d = new Date()
	const ds = '' + d.getFullYear() + String(d.getMonth() + 1).padStart(2, '0') + String(d.getDate()).padStart(2, '0')
	return 'WX-' + ds + '-' + String(++repairSeq).padStart(3, '0')
}
