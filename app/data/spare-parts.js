// data/spare-parts.js
// 备件管理模拟数据

// ===== 备件分类 =====
export const CATEGORIES = [
	{ id: 'cat-01', name: '轴承类' },
	{ id: 'cat-02', name: '密封件' },
	{ id: 'cat-03', name: '电气元件' },
	{ id: 'cat-04', name: '液压元件' },
	{ id: 'cat-05', name: '传动件' },
	{ id: 'cat-06', name: '刀具配件' },
	{ id: 'cat-07', name: '润滑油品' },
	{ id: 'cat-08', name: '滤芯滤网' },
	{ id: 'cat-09', name: '传感器' },
	{ id: 'cat-10', name: '电缆线缆' },
]

// ===== 供应商 =====
export const SUPPLIERS = [
	{ id: 'sup-01', name: '上海精密轴承有限公司', short: '精密轴承' },
	{ id: 'sup-02', name: '深圳华联电气科技有限公司', short: '华联电气' },
	{ id: 'sup-03', name: '苏州中盛液压有限公司', short: '中盛液压' },
	{ id: 'sup-04', name: '无锡恒达传动有限公司', short: '恒达传动' },
	{ id: 'sup-05', name: '广州信达工业耗材有限公司', short: '信达工业' },
]

// ===== 车间 → 产线 → 设备 =====
export const WORKSHOPS = [
	{
		id: 'ws-01', name: 'A车间',
		lines: [
			{
				id: 'line-a1', name: 'A1 产线',
				equipments: [
					{ id: 'eq-a1-01', name: 'CNC-01 数控车床', code: 'CNC-01' },
					{ id: 'eq-a1-02', name: 'CNC-02 数控车床', code: 'CNC-02' },
					{ id: 'eq-a1-03', name: 'CNC-12 加工中心', code: 'CNC-12' },
				]
			},
			{
				id: 'line-a3', name: 'A3 产线',
				equipments: [
					{ id: 'eq-a3-01', name: 'CNC-07 数控车床', code: 'CNC-07' },
					{ id: 'eq-a3-02', name: 'CNC-08 数控车床', code: 'CNC-08' },
				]
			},
		]
	},
	{
		id: 'ws-02', name: 'B车间',
		lines: [
			{
				id: 'line-b1', name: 'B1 产线',
				equipments: [
					{ id: 'eq-b1-01', name: 'CNC-03 数控磨床', code: 'CNC-03' },
					{ id: 'eq-b1-02', name: 'CNC-04 数控磨床', code: 'CNC-04' },
				]
			},
			{
				id: 'line-b2', name: 'B2 产线',
				equipments: [
					{ id: 'eq-b2-01', name: 'INV-B2 变频器', code: 'INV-B2' },
					{ id: 'eq-b2-02', name: 'PLC-B2 控制器', code: 'PLC-B2' },
				]
			},
		]
	},
	{
		id: 'ws-03', name: 'C车间',
		lines: [
			{
				id: 'line-c1', name: 'C1 产线',
				equipments: [
					{ id: 'eq-c1-01', name: 'CNC-05 数控铣床', code: 'CNC-05' },
					{ id: 'eq-c1-02', name: 'CNC-06 数控铣床', code: 'CNC-06' },
				]
			},
		]
	},
]

// ===== 备件库存 =====
export const SPARE_PARTS = [
	{ id: 'sp-001', code: 'BJ-AX-001', name: '深沟球轴承 6205', catId: 'cat-01', spec: '25×52×15mm', unit: '个', stock: 24, location: 'A-01-03', supplierId: 'sup-01', price: 35.00 },
	{ id: 'sp-002', code: 'BJ-AX-002', name: '角接触球轴承 7206', catId: 'cat-01', spec: '30×62×16mm', unit: '个', stock: 12, location: 'A-01-05', supplierId: 'sup-01', price: 68.00 },
	{ id: 'sp-003', code: 'BJ-AX-003', name: '圆锥滚子轴承 30207', catId: 'cat-01', spec: '35×72×18.5mm', unit: '个', stock: 8, location: 'A-01-07', supplierId: 'sup-01', price: 45.00 },
	{ id: 'sp-004', code: 'BJ-MF-001', name: 'O型密封圈 φ25×3.5', catId: 'cat-02', spec: 'NBR φ25×3.5', unit: '个', stock: 150, location: 'A-02-01', supplierId: 'sup-05', price: 1.50 },
	{ id: 'sp-005', code: 'BJ-MF-002', name: '骨架油封 TC 30×50×10', catId: 'cat-02', spec: 'TC 30×50×10', unit: '个', stock: 45, location: 'A-02-03', supplierId: 'sup-05', price: 8.00 },
	{ id: 'sp-006', code: 'BJ-DQ-001', name: '交流接触器 CJX2-1810', catId: 'cat-03', spec: 'AC220V 18A', unit: '个', stock: 6, location: 'B-01-01', supplierId: 'sup-02', price: 42.00 },
	{ id: 'sp-007', code: 'BJ-DQ-002', name: '热继电器 JR28-25', catId: 'cat-03', spec: '12-18A', unit: '个', stock: 10, location: 'B-01-03', supplierId: 'sup-02', price: 28.00 },
	{ id: 'sp-008', code: 'BJ-DQ-003', name: '断路器 DZ47-63 C32', catId: 'cat-03', spec: '3P 32A', unit: '个', stock: 15, location: 'B-01-05', supplierId: 'sup-02', price: 22.00 },
	{ id: 'sp-009', code: 'BJ-YY-001', name: '液压油缸密封包', catId: 'cat-04', spec: 'φ63/φ35', unit: '套', stock: 5, location: 'B-02-01', supplierId: 'sup-03', price: 120.00 },
	{ id: 'sp-010', code: 'BJ-YY-002', name: '液压电磁换向阀', catId: 'cat-04', spec: '4WE6D-60/SG24', unit: '个', stock: 3, location: 'B-02-03', supplierId: 'sup-03', price: 380.00 },
	{ id: 'sp-011', code: 'BJ-CD-001', name: '同步带 HTD 5M-450', catId: 'cat-05', spec: '5M-450-15', unit: '根', stock: 20, location: 'C-01-01', supplierId: 'sup-04', price: 25.00 },
	{ id: 'sp-012', code: 'BJ-CD-002', name: '联轴器 L090', catId: 'cat-05', spec: 'φ14-φ19', unit: '个', stock: 8, location: 'C-01-03', supplierId: 'sup-04', price: 55.00 },
	{ id: 'sp-013', code: 'BJ-RH-001', name: '主轴润滑油 46#', catId: 'cat-07', spec: 'L-HM46 18L', unit: '桶', stock: 4, location: 'D-01-01', supplierId: 'sup-05', price: 280.00 },
	{ id: 'sp-014', code: 'BJ-LX-001', name: '空气滤芯 AF-2010', catId: 'cat-08', spec: 'AF-2010', unit: '个', stock: 30, location: 'D-02-01', supplierId: 'sup-05', price: 18.00 },
	{ id: 'sp-015', code: 'BJ-CG-001', name: '温度传感器 PT100', catId: 'cat-09', spec: 'PT100 Ω/0°C', unit: '个', stock: 10, location: 'B-03-01', supplierId: 'sup-02', price: 65.00 },
	{ id: 'sp-016', code: 'BJ-DL-001', name: '伺服电缆 TRVV 4×1.5', catId: 'cat-10', spec: '4×1.5mm² /m', unit: '米', stock: 200, location: 'C-02-01', supplierId: 'sup-02', price: 12.00 },
]

// ===== 审核人列表 =====
export const APPROVERS = [
	{ id: 'apr-01', name: '李主管', dept: '设备科' },
	{ id: 'apr-02', name: '王主管', dept: '设备科' },
	{ id: 'apr-03', name: '赵经理', dept: '生产部' },
	{ id: 'apr-04', name: '陈工程师', dept: '工程部' },
]

// ===== 已使用的库存编号集合（模拟唯一性校验） =====
export const USED_STOCK_CODES = new Set(SPARE_PARTS.map(p => p.code))

// ===== 入库记录 =====
export const INBOUND_RECORDS = [
	{ id: 'IN-2026-001', batchNo: 'BAT-20260210-01', spareId: 'sp-001', code: 'BJ-AX-001', name: '深沟球轴承 6205', supplierId: 'sup-01', supplierName: '上海精密轴承有限公司', qty: 50, location: 'A-01-03', time: '2026-02-10 09:30', operator: '张工' },
	{ id: 'IN-2026-002', batchNo: 'BAT-20260212-01', spareId: 'sp-006', code: 'BJ-DQ-001', name: '交流接触器 CJX2-1810', supplierId: 'sup-02', supplierName: '深圳华联电气科技有限公司', qty: 10, location: 'B-01-01', time: '2026-02-12 14:20', operator: '张工' },
]

// ===== 领用记录 =====
export const REQUISITION_RECORDS = [
	{ id: 'LY-2026-001', type: '维修', spareId: 'sp-006', code: 'BJ-DQ-001', name: '交流接触器 CJX2-1810', qty: 2, equipment: 'CNC-12 加工中心', isReplace: true, status: 'approved', approvers: ['李主管'], time: '2026-02-13 10:00', applicant: '张工' },
]

// ===== 生成单号 =====
let reqSeq = 2
let inSeq = 3
export function genReqNo() {
	const d = new Date()
	const ds = '' + d.getFullYear() + String(d.getMonth() + 1).padStart(2, '0') + String(d.getDate()).padStart(2, '0')
	return 'LY-' + ds + '-' + String(++reqSeq).padStart(3, '0')
}
export function genInNo() {
	const d = new Date()
	const ds = '' + d.getFullYear() + String(d.getMonth() + 1).padStart(2, '0') + String(d.getDate()).padStart(2, '0')
	return 'IN-' + ds + '-' + String(++inSeq).padStart(3, '0')
}
