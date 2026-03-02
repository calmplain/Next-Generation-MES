// data/message.js — 消息中心模拟数据

// 消息分类
export const MSG_CATEGORIES = [
	{ key: 'all',       label: '全部',   icon: '<rect x="3" y="3" width="7" height="7"/><rect x="14" y="3" width="7" height="7"/><rect x="3" y="14" width="7" height="7"/><rect x="14" y="14" width="7" height="7"/>', color: '#2b6eff' },
	{ key: 'alarm',     label: '报警',   icon: '<path d="M18 8A6 6 0 006 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 01-3.46 0"/>', color: '#ef4444' },
	{ key: 'produce',   label: '生产',   icon: '<path d="M2 20h20"/><path d="M5 20V8l7-5 7 5v12"/><path d="M9 20v-6h6v6"/>', color: '#10b981' },
	{ key: 'device',    label: '设备',   icon: '<rect x="2" y="3" width="20" height="14" rx="2"/><path d="M8 21h8m-4-4v4"/>', color: '#06b6d4' },
	{ key: 'quality',   label: '质量',   icon: '<path d="M9 12l2 2 4-4"/><circle cx="12" cy="12" r="10"/>', color: '#8b5cf6' },
	{ key: 'andon',     label: '安灯',   icon: '<circle cx="12" cy="12" r="3"/><path d="M12 2v2m0 16v2M4.93 4.93l1.41 1.41m11.32 11.32l1.41 1.41M2 12h2m16 0h2M4.93 19.07l1.41-1.41m11.32-11.32l1.41-1.41"/>', color: '#f59e0b' },
	{ key: 'tool',      label: '刀具',   icon: '<path d="M14.7 6.3a1 1 0 000 1.4l1.6 1.6a1 1 0 001.4 0l3.77-3.77a6 6 0 01-7.94 7.94l-6.91 6.91a2.12 2.12 0 01-3-3l6.91-6.91a6 6 0 017.94-7.94l-3.76 3.76z"/>', color: '#d97706' },
]

// 消息级别
export const MSG_LEVELS = {
	critical: { label: '紧急', color: '#ef4444', bg: 'rgba(239,68,68,0.08)' },
	warning:  { label: '警告', color: '#f59e0b', bg: 'rgba(245,158,11,0.08)' },
	info:     { label: '提示', color: '#2b6eff', bg: 'rgba(43,110,255,0.08)' },
	success:  { label: '完成', color: '#10b981', bg: 'rgba(16,185,129,0.08)' },
}

// 模拟消息列表
export const MESSAGES = [
	// ===== 报警 =====
	{
		id: 'msg-001', category: 'alarm', level: 'critical', read: false,
		title: '主轴过热报警',
		summary: 'CNC-001数控车床主轴温度达到87°C，超过安全阈值80°C，请立即处理',
		device: 'CNC-001 数控车床', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 09:15:30',
		detail: {
			alarmCode: 'ALM-T-001',
			alarmType: '温度报警',
			currentVal: '87°C',
			threshold: '80°C',
			duration: '持续 5 分钟',
			suggestion: '1. 立即降低进给速度或暂停加工\n2. 检查冷却系统运行状态\n3. 确认润滑油是否充足\n4. 联系设备科安排检修',
		}
	},
	{
		id: 'msg-002', category: 'alarm', level: 'critical', read: false,
		title: '液压系统压力异常',
		summary: '注塑机 INJ-003 液压压力降至 12MPa，低于最低阈值 15MPa',
		device: 'INJ-003 注塑机', workshop: 'B车间', line: '3号产线',
		time: '2026-02-14 09:02:10',
		detail: {
			alarmCode: 'ALM-P-003',
			alarmType: '压力报警',
			currentVal: '12 MPa',
			threshold: '≥15 MPa',
			duration: '持续 12 分钟',
			suggestion: '1. 检查液压油位\n2. 检查液压管路是否有泄漏\n3. 确认液压泵运行状态\n4. 通知维修人员到场',
		}
	},
	{
		id: 'msg-003', category: 'alarm', level: 'warning', read: true,
		title: '振动值偏高预警',
		summary: 'GRD-002 磨床主轴振动值达到 4.2mm/s，接近预警阈值 5.0mm/s',
		device: 'GRD-002 磨床', workshop: 'A车间', line: '2号产线',
		time: '2026-02-14 08:45:00',
		detail: {
			alarmCode: 'ALM-V-002',
			alarmType: '振动预警',
			currentVal: '4.2 mm/s',
			threshold: '5.0 mm/s',
			duration: '持续 8 分钟',
			suggestion: '1. 关注振动趋势变化\n2. 下次停机时检查轴承状态\n3. 确认工件是否夹持平稳',
		}
	},

	// ===== 生产 =====
	{
		id: 'msg-010', category: 'produce', level: 'info', read: false,
		title: '生产计划已下发',
		summary: '2026-02-14 第二批次生产计划已下发至A车间1号产线，目标产量 500 件',
		device: '', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 08:00:00',
		detail: {
			planNo: 'PP-2026-0214-02',
			product: '精密齿轮 GR-2205',
			targetQty: '500 件',
			startTime: '2026-02-14 09:00',
			endTime: '2026-02-14 17:00',
			suggestion: '请按时安排投料和人员到位，确保开工前设备点检完成',
		}
	},
	{
		id: 'msg-011', category: 'produce', level: 'success', read: false,
		title: '订单完工通知',
		summary: '订单 SO-2026-0089 已完成全部 1200 件加工，合格率 99.2%',
		device: '', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 07:30:00',
		detail: {
			orderNo: 'SO-2026-0089',
			product: '连接法兰 FL-3301',
			completedQty: '1200 件',
			passRate: '99.2%',
			defectQty: '10 件',
			suggestion: '产品已入成品库，请安排质检出库流程',
		}
	},
	{
		id: 'msg-012', category: 'produce', level: 'warning', read: true,
		title: '产量进度滞后',
		summary: 'B车间2号产线当前产量 180 件，落后计划进度 15%，预计延误 1.5 小时',
		device: '', workshop: 'B车间', line: '2号产线',
		time: '2026-02-14 11:00:00',
		detail: {
			planNo: 'PP-2026-0214-05',
			product: '轴承座 BS-1102',
			targetQty: '400 件',
			currentQty: '180 件',
			progress: '45%（计划60%）',
			suggestion: '1. 排查产线停滞原因\n2. 评估是否需要加班补产\n3. 通知计划部门更新交期',
		}
	},
	{
		id: 'msg-013', category: 'produce', level: 'info', read: true,
		title: '换型准备通知',
		summary: 'A车间2号产线14:00将进行产品换型，请提前准备工装夹具',
		device: '', workshop: 'A车间', line: '2号产线',
		time: '2026-02-14 10:30:00',
		detail: {
			planNo: 'PP-2026-0214-07',
			fromProduct: '齿轮轴 GS-1108',
			toProduct: '传动轴 TS-2209',
			switchTime: '2026-02-14 14:00',
			estimatedDuration: '约 45 分钟',
			suggestion: '1. 准备新产品工装夹具\n2. 确认新产品程序已上传\n3. 准备首件检验量具',
		}
	},

	// ===== 设备 =====
	{
		id: 'msg-020', category: 'device', level: 'info', read: false,
		title: '设备保养提醒',
		summary: 'CNC-003 数控铣床已运行 4800 小时，即将到达 5000 小时的保养周期',
		device: 'CNC-003 数控铣床', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 08:30:00',
		detail: {
			maintType: '二级保养',
			currentHours: '4800 小时',
			maintCycle: '5000 小时',
			remainHours: '约 200 小时（预计3天后）',
			items: '液压系统、冷却系统、传动部件、电气系统',
			suggestion: '请提前协调停机时间，安排维保人员和备件',
		}
	},
	{
		id: 'msg-021', category: 'device', level: 'success', read: false,
		title: '维修工单已完成',
		summary: '工单 WX-2026-008 已完成维修，CNC-002 主轴电机更换完毕，试运行正常',
		device: 'CNC-002 数控车床', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 07:50:00',
		detail: {
			orderNo: 'WX-2026-008',
			repairContent: '主轴电机更换',
			repairer: '张工',
			repairDuration: '3.5 小时',
			testResult: '试运行正常，振动/温度/精度均达标',
			suggestion: '设备可恢复正常生产，建议前两小时低速运行观察',
		}
	},
	{
		id: 'msg-022', category: 'device', level: 'warning', read: true,
		title: '设备OEE偏低',
		summary: 'B车间3号产线本周OEE仅为 62.5%，低于目标值 85%',
		device: '', workshop: 'B车间', line: '3号产线',
		time: '2026-02-13 18:00:00',
		detail: {
			availability: '78%',
			performance: '85%',
			quality: '94.2%',
			oee: '62.5%',
			target: '85%',
			suggestion: '1. 分析停机原因，减少非计划停机\n2. 优化换型流程，缩短换型时间\n3. 排查速度损失原因',
		}
	},

	// ===== 质量 =====
	{
		id: 'msg-030', category: 'quality', level: 'critical', read: false,
		title: 'SPC控制图越界报警',
		summary: '精密齿轮外径尺寸连续3点超出UCL上控制限，Cpk降至0.89',
		device: 'CNC-001 数控车床', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 10:20:00',
		detail: {
			parameter: '外径尺寸 Φ45±0.02',
			controlChart: 'Xbar-R 控制图',
			abnormality: '连续3点超出UCL（判异规则1）',
			cpk: '0.89（目标≥1.33）',
			affectedBatch: 'LOT-20260214-003',
			suggestion: '1. 立即停机排查\n2. 检查刀具磨损状态\n3. 隔离可疑批次并全检\n4. 调查工艺参数偏移原因',
		}
	},
	{
		id: 'msg-031', category: 'quality', level: 'warning', read: false,
		title: '来料检验不合格',
		summary: '供应商 SP-036 的钢材批次 SM-20260213 硬度检测不合格，退货处理',
		device: '', workshop: '', line: '',
		time: '2026-02-14 09:50:00',
		detail: {
			supplier: 'SP-036 恒信钢材',
			material: '45#钢 圆棒 Φ60',
			batchNo: 'SM-20260213',
			checkItem: '硬度 HRC',
			standard: '28-32 HRC',
			actual: '35.5 HRC（超标）',
			suggestion: '1. 已做退货处理\n2. 通知采购联系供应商\n3. 评估是否影响生产计划',
		}
	},
	{
		id: 'msg-032', category: 'quality', level: 'success', read: true,
		title: '首件检验合格',
		summary: '传动轴 TS-2209 首件检验全部合格，产线可正式开工',
		device: 'CNC-005 数控车床', workshop: 'A车间', line: '2号产线',
		time: '2026-02-14 09:15:00',
		detail: {
			product: '传动轴 TS-2209',
			checkItems: '12 项（全部合格）',
			inspector: '李检验员',
			result: '合格，允许批量生产',
			suggestion: '已标记首件合格，产线可正式启动批量加工',
		}
	},

	// ===== 安灯 =====
	{
		id: 'msg-040', category: 'andon', level: 'critical', read: false,
		title: '安灯呼叫：缺料停线',
		summary: 'A车间1号产线工位A03发起红灯呼叫，原因：物料短缺导致停线',
		device: '', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 10:05:00',
		detail: {
			andonNo: 'AD-2026-0128',
			station: 'A03工位',
			andonType: '红灯（停线）',
			reason: '物料短缺 — 齿轮毛坯 GR-B-2205 库存为零',
			caller: '操作工 陈师傅',
			responseTime: '等待响应中...',
			suggestion: '1. 物料员立即确认库存\n2. 协调仓库紧急配送\n3. 评估是否有替代方案',
		}
	},
	{
		id: 'msg-041', category: 'andon', level: 'warning', read: false,
		title: '安灯呼叫：质量异常',
		summary: 'B车间2号产线工位B05发起黄灯呼叫，连续出现尺寸偏差',
		device: '', workshop: 'B车间', line: '2号产线',
		time: '2026-02-14 09:40:00',
		detail: {
			andonNo: 'AD-2026-0127',
			station: 'B05工位',
			andonType: '黄灯（质量异常）',
			reason: '连续3件产品外径偏大 0.03mm',
			caller: '操作工 周师傅',
			responseTime: '已响应（质检员 赵工 10:02 到达）',
			suggestion: '1. 暂停该工位生产\n2. 质检人员现场确认\n3. 排查加工参数',
		}
	},
	{
		id: 'msg-042', category: 'andon', level: 'success', read: true,
		title: '安灯已关闭：设备修复',
		summary: 'A车间2号产线工位A08安灯已关闭，设备故障已修复，产线恢复生产',
		device: '', workshop: 'A车间', line: '2号产线',
		time: '2026-02-14 08:20:00',
		detail: {
			andonNo: 'AD-2026-0125',
			station: 'A08工位',
			andonType: '红灯（设备故障）',
			reason: '气动夹具松开异常',
			resolution: '维修工更换电磁阀，已恢复正常',
			totalDowntime: '35 分钟',
			suggestion: '设备已恢复，产线正常运行',
		}
	},

	// ===== 刀具 =====
	{
		id: 'msg-050', category: 'tool', level: 'critical', read: false,
		title: '刀具寿命即将到期',
		summary: 'CNC-001 T03刀位 精车刀 寿命已用 95%（950/1000次），请及时更换',
		device: 'CNC-001 数控车床', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 10:30:00',
		detail: {
			toolPos: 'T03',
			toolName: '精车刀 CNMG120408',
			toolCode: 'TL-20260115-008',
			lifeTotal: '1000 次',
			lifeUsed: '950 次（95%）',
			estimatedRemain: '约 50 件（预计 1.5 小时后到期）',
			suggestion: '1. 准备替换刀具\n2. 安排合适时机换刀\n3. 确认替换刀具已完成对刀',
		}
	},
	{
		id: 'msg-051', category: 'tool', level: 'warning', read: false,
		title: '刀具磨损偏大',
		summary: 'CNC-003 T05刀位 端面铣刀 磨损补偿值已达 0.15mm，接近极限',
		device: 'CNC-003 数控铣床', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 09:55:00',
		detail: {
			toolPos: 'T05',
			toolName: '端面铣刀 BAP400R',
			toolCode: 'TL-20260201-012',
			wearValue: '0.15 mm',
			wearLimit: '0.20 mm',
			suggestion: '1. 密切关注加工质量\n2. 增加巡检频次\n3. 准备下一把刀具',
		}
	},
	{
		id: 'msg-052', category: 'tool', level: 'success', read: false,
		title: '上刀写入成功',
		summary: 'CNC-001 T08刀位已成功写入新刀具 精镗刀 CCMT09T304，对刀数据已同步',
		device: 'CNC-001 数控车床', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 09:20:00',
		detail: {
			toolPos: 'T08',
			toolName: '精镗刀 CCMT09T304',
			toolCode: 'TL-20260214-001',
			setter: 'ZPS-01 ZOLLER对刀仪',
			radius: '6.003 mm',
			settingTime: '2026-02-14 09:18:00',
			suggestion: '首件加工后请确认尺寸精度',
		}
	},
	{
		id: 'msg-053', category: 'tool', level: 'info', read: true,
		title: '换刀记录通知',
		summary: 'CNC-002 T12刀位完成换刀：旧刀 外圆粗车刀(TL-0105) → 新刀(TL-0214)',
		device: 'CNC-002 数控车床', workshop: 'A车间', line: '1号产线',
		time: '2026-02-14 08:10:00',
		detail: {
			toolPos: 'T12',
			oldTool: '外圆粗车刀 WNMG080408 (TL-20260105-003)',
			newTool: '外圆粗车刀 WNMG080408 (TL-20260214-002)',
			reason: '寿命到期（已用 1000/1000次）',
			operator: '张工',
			suggestion: '旧刀已回收入刀具库，新刀首件已确认合格',
		}
	},
]

// 获取未读消息数
export function getUnreadCount(category) {
	if (category === 'all') return MESSAGES.filter(m => !m.read).length
	return MESSAGES.filter(m => m.category === category && !m.read).length
}

// 获取分类消息
export function getMessagesByCategory(category) {
	if (category === 'all') return [...MESSAGES].sort((a, b) => b.time.localeCompare(a.time))
	return MESSAGES.filter(m => m.category === category).sort((a, b) => b.time.localeCompare(a.time))
}
