// data/menu.js
// 完整菜单数据，icon 为 SVG path data，配合 SvgIcon 组件使用

export const MENU_DATA = [
	{
		id: 'quality', name: '质量管理', desc: '检测 · SPC · 不良品',
		color: 'linear-gradient(135deg, #10b981, #059669)', badge: 1,
		icon: '<path d="M9 12l2 2 4-4"/><circle cx="12" cy="12" r="10"/>',
		children: [
			{
				id: 'q-check', name: '质量检测', desc: '在线检测与判定',
				icon: '<path d="M9 12l2 2 4-4"/><circle cx="12" cy="12" r="10"/>',
				color: 'linear-gradient(135deg, #10b981, #059669)',
				children: [
					{ id: 'q-check-online', name: '在线检测', desc: '实时采集检测数据' },
					{ id: 'q-check-manual', name: '人工检测', desc: '手动录入检测结果' },
					{ id: 'q-check-report', name: '检测报告', desc: '生成检测分析报告' },
				]
			},
			{
				id: 'q-spc', name: 'SPC分析', desc: '统计过程控制',
				icon: '<polyline points="22 12 18 12 15 21 9 3 6 12 2 12"/>',
				color: 'linear-gradient(135deg, #10b981, #059669)',
				children: [
					{ id: 'q-spc-xbar', name: 'Xbar-R控制图', desc: '均值极差控制图' },
					{ id: 'q-spc-cpk', name: 'CPK分析', desc: '过程能力指数' },
					{ id: 'q-spc-ppk', name: 'PPK分析', desc: '过程性能指数' },
				]
			},
			{
				id: 'q-bad', name: '不良品管理', desc: '不良品处置与追溯',
				icon: '<circle cx="12" cy="12" r="10"/><line x1="15" y1="9" x2="9" y2="15"/><line x1="9" y1="9" x2="15" y2="15"/>',
				color: 'linear-gradient(135deg, #10b981, #059669)',
			},
			{
				id: 'q-trace', name: '质量追溯', desc: '批次全流程追溯',
				icon: '<path d="M2 12s3-7 10-7 10 7 10 7-3 7-10 7-10-7-10-7z"/><circle cx="12" cy="12" r="3"/>',
				color: 'linear-gradient(135deg, #10b981, #059669)',
			},
		]
	},
	{
		id: 'tool', name: '刀具管理', desc: '上刀 · 下刀 · 换刀 · 寿命',
		color: 'linear-gradient(135deg, #f59e0b, #d97706)', badge: 5,
		icon: '<path d="M14.7 6.3a1 1 0 000 1.4l1.6 1.6a1 1 0 001.4 0l3.77-3.77a6 6 0 01-7.94 7.94l-6.91 6.91a2.12 2.12 0 01-3-3l6.91-6.91a6 6 0 017.94-7.94l-3.76 3.76z"/>',
		children: [
			{ id: 't-mount', name: '上刀', desc: '刀具装刀上机',
				icon: '<path d="M12 5v14"/><path d="M5 12h14"/><circle cx="12" cy="12" r="10"/>',
				color: 'linear-gradient(135deg, #f59e0b, #d97706)',
				route: '/pages/tool/mount' },
			{ id: 't-unmount', name: '下刀', desc: '刀具拆卸下机',
				icon: '<path d="M5 12h14"/><circle cx="12" cy="12" r="10"/>',
				color: 'linear-gradient(135deg, #f59e0b, #d97706)' },
			{ id: 't-change', name: '换刀', desc: '刀具更换操作',
				icon: '<polyline points="17 1 21 5 17 9"/><path d="M3 11V9a4 4 0 014-4h14"/><polyline points="7 23 3 19 7 15"/><path d="M21 13v2a4 4 0 01-4 4H3"/>',
				color: 'linear-gradient(135deg, #f59e0b, #d97706)' },
			{ id: 't-life', name: '寿命监控', desc: '刀具磨损实时追踪',
				icon: '<circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>',
				color: 'linear-gradient(135deg, #f59e0b, #d97706)',
				children: [
					{ id: 't-life-realtime', name: '实时监控', desc: '当前刀具磨损状态' },
					{ id: 't-life-predict', name: '寿命预测', desc: 'AI智能寿命预估' },
					{ id: 't-life-alert', name: '预警设置', desc: '配置预警阈值' },
				]
			},
		]
	},
	{
		id: 'alarm', name: '报警管理', desc: '实时 · 历史 · 统计',
		color: 'linear-gradient(135deg, #ef4444, #dc2626)', badge: 3,
		icon: '<path d="M18 8A6 6 0 006 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 01-3.46 0"/>',
		children: [
			{ id: 'a-realtime', name: '实时报警', desc: '当前设备报警列表',
				icon: '<path d="M18 8A6 6 0 006 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 01-3.46 0"/>',
				color: 'linear-gradient(135deg, #ef4444, #dc2626)' },
			{ id: 'a-history', name: '历史记录', desc: '报警历史查询',
				icon: '<circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>',
				color: 'linear-gradient(135deg, #ef4444, #dc2626)' },
			{ id: 'a-stat', name: '报警统计', desc: '报警趋势与分析',
				icon: '<path d="M18 20V10M12 20V4M6 20v-6"/>',
				color: 'linear-gradient(135deg, #ef4444, #dc2626)' },
		]
	},
	{
		id: 'andon', name: '安灯管理', desc: '呼叫 · 响应 · 看板',
		color: 'linear-gradient(135deg, #8b5cf6, #7c3aed)',
		icon: '<circle cx="12" cy="12" r="3"/><path d="M12 2v2m0 16v2M4.93 4.93l1.41 1.41m11.32 11.32l1.41 1.41M2 12h2m16 0h2M4.93 19.07l1.41-1.41m11.32-11.32l1.41-1.41"/>',
		children: [
			{ id: 'an-call', name: '安灯呼叫', desc: '发起安灯呼叫请求',
				icon: '<circle cx="12" cy="12" r="3"/><path d="M12 2v2m0 16v2M4.93 4.93l1.41 1.41m11.32 11.32l1.41 1.41M2 12h2m16 0h2M4.93 19.07l1.41-1.41m11.32-11.32l1.41-1.41"/>',
				color: 'linear-gradient(135deg, #8b5cf6, #7c3aed)' },
			{ id: 'an-resp', name: '响应记录', desc: '安灯响应处理记录',
				icon: '<polyline points="22 12 18 12 15 21 9 3 6 12 2 12"/>',
				color: 'linear-gradient(135deg, #8b5cf6, #7c3aed)' },
			{ id: 'an-board', name: '安灯看板', desc: '车间安灯状态总览',
				icon: '<rect x="3" y="3" width="7" height="7"/><rect x="14" y="3" width="7" height="7"/><rect x="3" y="14" width="7" height="7"/><rect x="14" y="14" width="7" height="7"/>',
				color: 'linear-gradient(135deg, #8b5cf6, #7c3aed)' },
		]
	},
	{
		id: 'device', name: '设备管理', desc: '台账 · 监控 · 维保 · OEE',
		color: 'linear-gradient(135deg, #06b6d4, #0891b2)',
		icon: '<rect x="2" y="3" width="20" height="14" rx="2"/><path d="M8 21h8m-4-4v4"/>',
		children: [
			{ id: 'd-repair', name: '设备维修', desc: '设备报修与维修管理',
				icon: '<path d="M14.7 6.3a1 1 0 000 1.4l1.6 1.6a1 1 0 001.4 0l3.77-3.77a6 6 0 01-7.94 7.94l-6.91 6.91a2.12 2.12 0 01-3-3l6.91-6.91a6 6 0 017.94-7.94l-3.76 3.76z"/>',
				color: 'linear-gradient(135deg, #06b6d4, #0891b2)',
				route: '/pages/repair/index' },
			{ id: 'd-monitor', name: '运行监控', desc: '设备运行实时数据',
				icon: '<polyline points="22 12 18 12 15 21 9 3 6 12 2 12"/>',
				color: 'linear-gradient(135deg, #06b6d4, #0891b2)',
				children: [
					{ id: 'd-mon-rt', name: '实时数据', desc: '温度 · 转速 · 振动' },
					{ id: 'd-mon-trend', name: '趋势分析', desc: '历史运行数据分析' },
					{ id: 'd-mon-compare', name: '设备对比', desc: '多设备运行对比' },
				]
			},
			{ id: 'd-maint', name: '维保计划', desc: '预防性维护计划',
				icon: '<rect x="3" y="4" width="18" height="18" rx="2"/><line x1="16" y1="2" x2="16" y2="6"/><line x1="8" y1="2" x2="8" y2="6"/><line x1="3" y1="10" x2="21" y2="10"/>',
				color: 'linear-gradient(135deg, #06b6d4, #0891b2)',
				children: [
					{ id: 'd-maint-plan', name: '计划任务', desc: '维保计划执行与管理', route: '/pages/maintenance/task-list' },
					{ id: 'd-maint-work', name: '维修工单', desc: '维修任务下发跟踪' },
					{ id: 'd-maint-spare', name: '配件申请', desc: '维修配件领用申请' },
				]
			},
			{ id: 'd-inspect', name: '点检记录', desc: '设备日常点检',
				icon: '<path d="M9 12l2 2 4-4"/><rect x="3" y="3" width="18" height="18" rx="2"/>',
				color: 'linear-gradient(135deg, #06b6d4, #0891b2)' },
			{ id: 'd-spare', name: '备件管理', desc: '备件库存与采购',
				icon: '<path d="M21 16V8a2 2 0 00-1-1.73l-7-4a2 2 0 00-2 0l-7 4A2 2 0 003 8v8a2 2 0 001 1.73l7 4a2 2 0 002 0l7-4A2 2 0 0021 16z"/>',
				color: 'linear-gradient(135deg, #06b6d4, #0891b2)',
				children: [
					{ id: 'd-spare-in', name: '备件入库', desc: '备件采购入库登记', route: '/pages/spare/inbound' },
					{ id: 'd-spare-req', name: '备件申领', desc: '维修备件领用申请', route: '/pages/spare/requisition' },
				]
			},
			{ id: 'd-oee', name: 'OEE分析', desc: '综合设备效率分析',
				icon: '<path d="M18 20V10M12 20V4M6 20v-6"/>',
				color: 'linear-gradient(135deg, #06b6d4, #0891b2)' },
		]
	}
];
