// data/maintenance.js
// 维保计划任务模拟数据

export const TASK_LIST = [
	// ===== 待处理 =====
	{
		id: 'MT-2026-001',
		planName: '设备A月度保养',
		planNo: 'MP-2024-001',
		equipment: 'CNC-07 数控车床',
		equipmentNo: 'CNC-07',
		line: 'A3 产线',
		maintType: '预防性维护',
		period: '每月',
		status: 'pending',
		deadline: '2026-02-15 18:00',
		assignee: '张工',
		creator: '李四',
		desc: '对CNC-07数控车床进行月度预防性维护保养，包括机械部件检查、润滑系统检查、电气系统测试等。要求严格按照维保标准逐项执行，确保设备运行精度和安全性。',
		documents: [
			{ name: 'CNC-07维保标准作业指导书.pdf', size: '2.4 MB' },
			{ name: '数控车床月度保养检查表.xlsx', size: '156 KB' },
		],
		videos: [
			{ name: '主轴润滑操作规范', duration: '03:25' },
			{ name: '安全防护装置检查流程', duration: '02:10' },
		],
		spareParts: [
			{ name: '主轴润滑油 46#', spec: 'L-HM46', quantity: 2, unit: 'L' },
			{ name: '空气滤芯', spec: 'AF-2010', quantity: 1, unit: '个' },
			{ name: '密封O型圈', spec: 'φ25×3.5', quantity: 3, unit: '个' },
		],
		items: [
			{ id: 'c1', name: '外观是否完好', type: 'confirm', value: null, remark: '' },
			{ id: 'c2', name: '润滑油液位正常', type: 'confirm', value: null, remark: '' },
			{ id: 'c3', name: '安全防护装置完好', type: 'confirm', value: null, remark: '' },
			{ id: 'c4', name: '急停按钮功能正常', type: 'confirm', value: null, remark: '' },
			{ id: 'n1', name: '主轴温度(°C)', type: 'numeric', value: null, unit: '°C', lower: 30, standard: 55, upper: 75, remark: '' },
			{ id: 'n2', name: '主轴振动值(mm/s)', type: 'numeric', value: null, unit: 'mm/s', lower: 0, standard: 2.5, upper: 4.5, remark: '' },
			{ id: 'n3', name: '润滑油压力(MPa)', type: 'numeric', value: null, unit: 'MPa', lower: 0.3, standard: 0.5, upper: 0.8, remark: '' },
		]
	},
	{
		id: 'MT-2026-002',
		planName: 'B2产线变频器检查',
		planNo: 'MP-2024-005',
		equipment: 'INV-B2 变频器',
		equipmentNo: 'INV-B2',
		line: 'B2 产线',
		maintType: '预防性维护',
		period: '每周',
		status: 'pending',
		deadline: '2026-02-16 12:00',
		assignee: '张工',
		creator: '赵六',
		desc: '对B2产线变频器进行每周运行参数检查，包含散热系统、线缆连接、输出参数等关键指标的检测，确保变频器运行在正常参数范围内。',
		documents: [
			{ name: '变频器周检操作手册.pdf', size: '1.8 MB' },
		],
		videos: [
			{ name: '变频器参数读取方法', duration: '01:55' },
		],
		spareParts: [
			{ name: '散热风扇', spec: '120mm 24V', quantity: 1, unit: '个' },
		],
		items: [
			{ id: 'c1', name: '散热风扇运转正常', type: 'confirm', value: null, remark: '' },
			{ id: 'c2', name: '线缆连接无松动', type: 'confirm', value: null, remark: '' },
			{ id: 'c3', name: '指示灯显示正常', type: 'confirm', value: null, remark: '' },
			{ id: 'n1', name: '输出频率(Hz)', type: 'numeric', value: null, unit: 'Hz', lower: 48, standard: 50, upper: 52, remark: '' },
			{ id: 'n2', name: '输出电压(V)', type: 'numeric', value: null, unit: 'V', lower: 370, standard: 380, upper: 400, remark: '' },
			{ id: 'n3', name: '运行温度(°C)', type: 'numeric', value: null, unit: '°C', lower: 20, standard: 45, upper: 65, remark: '' },
		]
	},

	// ===== 处理中 =====
	{
		id: 'MT-2026-003',
		planName: 'CNC-12 日常点检',
		planNo: 'MP-2024-003',
		equipment: 'CNC-12 加工中心',
		equipmentNo: 'CNC-12',
		line: 'A1 产线',
		maintType: '日常维护',
		period: '每日',
		status: 'processing',
		deadline: '2026-02-14 17:00',
		assignee: '张工',
		creator: '王五',
		startTime: '2026-02-14 08:30',
		desc: '对CNC-12加工中心进行每日开机前点检，检查工作台面清洁度、冷却液液位、刀库及气压系统，确保设备可以正常开机使用。',
		documents: [
			{ name: 'CNC-12日常点检规范.pdf', size: '980 KB' },
		],
		videos: [],
		spareParts: [
			{ name: '冷却液', spec: 'SC-200', quantity: 5, unit: 'L' },
		],
		items: [
			{ id: 'c1', name: '工作台面清洁', type: 'confirm', value: true, remark: '' },
			{ id: 'c2', name: '冷却液液位充足', type: 'confirm', value: true, remark: '' },
			{ id: 'c3', name: '刀库运转正常', type: 'confirm', value: null, remark: '' },
			{ id: 'c4', name: '气压表读数正常', type: 'confirm', value: null, remark: '' },
			{ id: 'n1', name: '主轴温度(°C)', type: 'numeric', value: 52, unit: '°C', lower: 30, standard: 55, upper: 75, remark: '' },
			{ id: 'n2', name: '气压值(MPa)', type: 'numeric', value: null, unit: 'MPa', lower: 0.4, standard: 0.6, upper: 0.8, remark: '' },
		]
	},

	// ===== 已完成 =====
	{
		id: 'MT-2026-004',
		planName: '设备C日常巡检',
		planNo: 'MP-2024-003',
		equipment: 'CNC-05 数控铣床',
		equipmentNo: 'CNC-05',
		line: 'C1 产线',
		maintType: '日常维护',
		period: '每日',
		status: 'completed',
		deadline: '2026-02-13 17:00',
		assignee: '张工',
		creator: '周八',
		startTime: '2026-02-13 08:15',
		endTime: '2026-02-13 09:40',
		desc: '对CNC-05数控铣床进行每日巡检，重点检查外观、防护罩、操作面板等，已全部完成。',
		documents: [{ name: '铣床日常巡检标准.pdf', size: '720 KB' }],
		videos: [],
		spareParts: [],
		items: [
			{ id: 'c1', name: '外观完好无损', type: 'confirm', value: true, remark: '' },
			{ id: 'c2', name: '防护罩固定良好', type: 'confirm', value: true, remark: '' },
			{ id: 'c3', name: '操作面板按键灵敏', type: 'confirm', value: true, remark: '' },
			{ id: 'n1', name: '主轴温度(°C)', type: 'numeric', value: 48, unit: '°C', lower: 30, standard: 55, upper: 75, remark: '' },
			{ id: 'n2', name: '润滑油压(MPa)', type: 'numeric', value: 0.55, unit: 'MPa', lower: 0.3, standard: 0.5, upper: 0.8, remark: '' },
		]
	},

	// ===== 完工审核 =====
	{
		id: 'MT-2026-005',
		planName: '设备B季度检修',
		planNo: 'MP-2024-002',
		equipment: 'CNC-03 数控磨床',
		equipmentNo: 'CNC-03',
		line: 'B1 产线',
		maintType: '预防性维护',
		period: '每季度',
		status: 'reviewing',
		deadline: '2026-02-12 18:00',
		assignee: '张工',
		creator: '赵六',
		startTime: '2026-02-12 09:00',
		endTime: '2026-02-12 14:30',
		reviewer: '李主管',
		desc: '对CNC-03数控磨床进行季度全面检修，包括各轴精度测量、冷却系统检测、电气接线检查等。',
		documents: [
			{ name: '磨床季度检修标准.pdf', size: '3.1 MB' },
			{ name: '精度检测方法说明.pdf', size: '1.5 MB' },
		],
		videos: [
			{ name: '轴精度测量操作演示', duration: '05:30' },
		],
		spareParts: [
			{ name: 'X轴电缆', spec: 'TRVV-4×1.5', quantity: 1, unit: '根' },
			{ name: '冷却液过滤网', spec: '200目', quantity: 2, unit: '片' },
		],
		items: [
			{ id: 'c1', name: '各轴运动平稳', type: 'confirm', value: true, remark: '' },
			{ id: 'c2', name: '冷却系统正常', type: 'confirm', value: true, remark: '' },
			{ id: 'c3', name: '电气接线牢固', type: 'confirm', value: false, remark: 'X轴电缆有轻微磨损' },
			{ id: 'n1', name: 'X轴定位精度(mm)', type: 'numeric', value: 0.012, unit: 'mm', lower: 0, standard: 0.01, upper: 0.02, remark: '' },
			{ id: 'n2', name: 'Y轴定位精度(mm)', type: 'numeric', value: 0.008, unit: 'mm', lower: 0, standard: 0.01, upper: 0.02, remark: '' },
			{ id: 'n3', name: '主轴跳动(mm)', type: 'numeric', value: 0.003, unit: 'mm', lower: 0, standard: 0.005, upper: 0.01, remark: '' },
		]
	},

	// ===== 执行记录（已归档） =====
	{
		id: 'MT-2026-006',
		planName: '设备A月度保养',
		planNo: 'MP-2024-001',
		equipment: 'CNC-07 数控车床',
		equipmentNo: 'CNC-07',
		line: 'A3 产线',
		maintType: '预防性维护',
		period: '每月',
		status: 'archived',
		deadline: '2026-01-15 18:00',
		assignee: '张工',
		creator: '李四',
		startTime: '2026-01-15 09:00',
		endTime: '2026-01-15 11:20',
		reviewer: '李主管',
		reviewTime: '2026-01-15 14:00',
		reviewResult: 'pass',
		desc: '1月份CNC-07数控车床月度保养已全部完成，各项指标正常。',
		documents: [{ name: 'CNC-07维保标准作业指导书.pdf', size: '2.4 MB' }],
		videos: [],
		spareParts: [],
		items: [
			{ id: 'c1', name: '外观是否完好', type: 'confirm', value: true, remark: '' },
			{ id: 'c2', name: '润滑油液位正常', type: 'confirm', value: true, remark: '' },
			{ id: 'n1', name: '主轴温度(°C)', type: 'numeric', value: 53, unit: '°C', lower: 30, standard: 55, upper: 75, remark: '' },
		]
	},
	{
		id: 'MT-2026-007',
		planName: 'B2变频器周检',
		planNo: 'MP-2024-005',
		equipment: 'INV-B2 变频器',
		equipmentNo: 'INV-B2',
		line: 'B2 产线',
		maintType: '预防性维护',
		period: '每周',
		status: 'archived',
		deadline: '2026-02-07 12:00',
		assignee: '张工',
		creator: '赵六',
		startTime: '2026-02-07 08:00',
		endTime: '2026-02-07 09:15',
		reviewer: '王主管',
		reviewTime: '2026-02-07 10:30',
		reviewResult: 'pass',
		desc: '上周B2产线变频器周检，输出参数正常。',
		documents: [{ name: '变频器周检操作手册.pdf', size: '1.8 MB' }],
		videos: [],
		spareParts: [],
		items: [
			{ id: 'c1', name: '散热风扇运转正常', type: 'confirm', value: true, remark: '' },
			{ id: 'n1', name: '输出频率(Hz)', type: 'numeric', value: 50.1, unit: 'Hz', lower: 48, standard: 50, upper: 52, remark: '' },
		]
	},
]

// 状态配置
export const STATUS_MAP = {
	pending:    { label: '待处理', color: '#e6a817', bg: 'rgba(230,168,23,0.08)' },
	processing: { label: '处理中', color: '#2b6eff', bg: 'rgba(43,110,255,0.08)' },
	completed:  { label: '已完成', color: '#10b981', bg: 'rgba(16,185,129,0.08)' },
	reviewing:  { label: '完工审核', color: '#7c5ce0', bg: 'rgba(124,92,224,0.08)' },
	archived:   { label: '已归档', color: '#7a8599', bg: 'rgba(122,133,153,0.08)' },
}

// Tab 配置
export const TABS = [
	{ key: 'pending', label: '待处理' },
	{ key: 'processing', label: '处理中' },
	{ key: 'completed', label: '已完成' },
	{ key: 'reviewing', label: '完工审核' },
	{ key: 'archived', label: '执行记录' },
]
