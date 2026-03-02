// data/tool.js — 刀具管理模拟数据

// 车间 → 产线 → 设备
export const TOOL_WORKSHOPS = [
	{
		id: 'ws-a', name: 'A车间',
		lines: [
			{ id: 'ln-a1', name: 'A1 产线', equipments: [
				{ id: 'eq-a1-1', name: 'CNC-12 加工中心', code: 'CNC-12', channels: 2, positions: 24 },
				{ id: 'eq-a1-2', name: 'CNC-01 数控车床', code: 'CNC-01', channels: 1, positions: 12 },
			]},
			{ id: 'ln-a3', name: 'A3 产线', equipments: [
				{ id: 'eq-a3-1', name: 'CNC-07 数控车床', code: 'CNC-07', channels: 1, positions: 12 },
			]},
		]
	},
	{
		id: 'ws-b', name: 'B车间',
		lines: [
			{ id: 'ln-b1', name: 'B1 产线', equipments: [
				{ id: 'eq-b1-1', name: 'CNC-03 数控磨床', code: 'CNC-03', channels: 1, positions: 8 },
			]},
		]
	},
]

// 产品
export const PRODUCTS = [
	{ id: 'pd-1', name: '曲轴 QZ-200', code: 'QZ-200' },
	{ id: 'pd-2', name: '凸轮轴 TLZ-100', code: 'TLZ-100' },
	{ id: 'pd-3', name: '齿轮箱壳体 CLX-50', code: 'CLX-50' },
	{ id: 'pd-4', name: '连杆 LG-300', code: 'LG-300' },
]

// 工序
export const PROCESSES = [
	{ id: 'ps-1', name: '粗车外圆', code: 'OP10' },
	{ id: 'ps-2', name: '精车外圆', code: 'OP20' },
	{ id: 'ps-3', name: '铣削平面', code: 'OP30' },
	{ id: 'ps-4', name: '钻孔攻丝', code: 'OP40' },
	{ id: 'ps-5', name: '磨削精加工', code: 'OP50' },
]

// 计划
export const PLANS = [
	{ id: 'pl-1', name: '生产计划 PL-2026-001', code: 'PL-2026-001', product: '曲轴 QZ-200', qty: 500 },
	{ id: 'pl-2', name: '生产计划 PL-2026-002', code: 'PL-2026-002', product: '凸轮轴 TLZ-100', qty: 300 },
	{ id: 'pl-3', name: '生产计划 PL-2026-003', code: 'PL-2026-003', product: '齿轮箱壳体 CLX-50', qty: 200 },
]

// 对刀仪列表
export const TOOL_SETTERS = [
	{ id: 'ts-1', name: 'Zoller Venturion 600', type: '接触式', precision: '±0.002mm' },
	{ id: 'ts-2', name: 'Renishaw TS27R', type: '激光式', precision: '±0.001mm' },
	{ id: 'ts-3', name: 'Blum LC50', type: '激光式', precision: '±0.001mm' },
]

// 刀具类型
export const TOOL_TYPES = [
	{ id: 'tt-1', name: '外圆车刀' },
	{ id: 'tt-2', name: '内孔车刀' },
	{ id: 'tt-3', name: '端面铣刀' },
	{ id: 'tt-4', name: '球头铣刀' },
	{ id: 'tt-5', name: '钻头' },
	{ id: 'tt-6', name: '丝锥' },
	{ id: 'tt-7', name: '镗刀' },
	{ id: 'tt-8', name: '切槽刀' },
]

// 模拟：设备当前刀位上的刀具数据（旧数据，用于对比）
export const EQUIP_TOOLS = {
	'eq-a1-1': [
		{ pos: 'T01', progNo: 'P0101', name: '端面铣刀 D63', code: 'DJ-MX-001', type: '端面铣刀', life: 1200, lifeUsed: 800, radius: 31.502, channel: 1, settingTime: '2026-02-10 08:30' },
		{ pos: 'T02', progNo: 'P0102', name: '外圆车刀 CNMG120408', code: 'DJ-WY-003', type: '外圆车刀', life: 800, lifeUsed: 350, radius: 0.803, channel: 1, settingTime: '2026-02-10 08:35' },
		{ pos: 'T03', progNo: 'P0201', name: '钻头 D10', code: 'DJ-ZT-005', type: '钻头', life: 600, lifeUsed: 420, radius: 5.001, channel: 1, settingTime: '2026-02-10 08:40' },
		{ pos: 'T04', progNo: 'P0202', name: '球头铣刀 R5', code: 'DJ-QT-002', type: '球头铣刀', life: 500, lifeUsed: 280, radius: 5.003, channel: 2, settingTime: '2026-02-10 08:45' },
		{ pos: 'T05', progNo: 'P0301', name: '丝锥 M8', code: 'DJ-SK-001', type: '丝锥', life: 400, lifeUsed: 150, radius: 3.500, channel: 2, settingTime: '2026-02-10 08:50' },
	],
	'eq-a1-2': [
		{ pos: 'T01', progNo: 'P0101', name: '外圆车刀 WNMG080408', code: 'DJ-WY-010', type: '外圆车刀', life: 800, lifeUsed: 600, radius: 0.802, channel: 1, settingTime: '2026-02-11 09:00' },
		{ pos: 'T02', progNo: 'P0102', name: '内孔车刀 CCMT060204', code: 'DJ-NK-002', type: '内孔车刀', life: 600, lifeUsed: 200, radius: 0.401, channel: 1, settingTime: '2026-02-11 09:05' },
		{ pos: 'T03', progNo: 'P0201', name: '切槽刀 3mm', code: 'DJ-QC-001', type: '切槽刀', life: 400, lifeUsed: 380, radius: 1.501, channel: 1, settingTime: '2026-02-11 09:10' },
	],
	'eq-a3-1': [
		{ pos: 'T01', progNo: 'P0101', name: '外圆车刀 DNMG150608', code: 'DJ-WY-015', type: '外圆车刀', life: 1000, lifeUsed: 500, radius: 0.804, channel: 1, settingTime: '2026-02-12 10:00' },
	],
	'eq-b1-1': [
		{ pos: 'T01', progNo: 'P0101', name: '砂轮 CBN-200', code: 'DJ-SW-001', type: '端面铣刀', life: 2000, lifeUsed: 1200, radius: 100.005, channel: 1, settingTime: '2026-02-13 07:30' },
	],
}

// 模拟扫码获取的新刀具信息
export const SCANNED_TOOLS = {
	'DJ-MX-050': { code: 'DJ-MX-050', name: '端面铣刀 D63 (新)', type: '端面铣刀', life: 1500, lifeUsed: 0, spec: 'D63 / APKT1604', supplier: '山特维克' },
	'DJ-WY-060': { code: 'DJ-WY-060', name: '外圆车刀 CNMG120408 (新)', type: '外圆车刀', life: 1000, lifeUsed: 0, spec: 'CNMG120408-PM / 4325', supplier: '山特维克' },
	'DJ-ZT-070': { code: 'DJ-ZT-070', name: '钻头 D10.2 (新)', type: '钻头', life: 800, lifeUsed: 0, spec: 'D10.2 / CoroDrill 860', supplier: '山特维克' },
	'DJ-QT-080': { code: 'DJ-QT-080', name: '球头铣刀 R6 (新)', type: '球头铣刀', life: 600, lifeUsed: 0, spec: 'R6 / CoroMill 216', supplier: '山特维克' },
}

// 模拟扫码 — 随机返回一把新刀
export function simulateScan() {
	const keys = Object.keys(SCANNED_TOOLS)
	const key = keys[Math.floor(Math.random() * keys.length)]
	return JSON.parse(JSON.stringify(SCANNED_TOOLS[key]))
}

// 模拟对刀结果
export function simulateToolSetting(tool) {
	// 随机生成半径偏差
	const baseRadius = parseFloat((Math.random() * 30 + 0.5).toFixed(3))
	const d = new Date()
	const pad = n => String(n).padStart(2, '0')
	const time = d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate()) + ' ' + pad(d.getHours()) + ':' + pad(d.getMinutes()) + ':' + pad(d.getSeconds())
	return {
		radius: baseRadius,
		settingTime: time,
		success: true,
	}
}
