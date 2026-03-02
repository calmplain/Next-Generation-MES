<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">
		<!-- 导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="icons.back" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">上刀</text>
				<view style="width: 72rpx;"></view>
			</view>
		</view>

		<!-- 步骤条 -->
		<view class="step-bar">
			<view class="step-item" v-for="(s, i) in steps" :key="i" :class="{ active: step >= i, done: step > i }">
				<view class="step-dot" :class="{ active: step >= i, done: step > i }">
					<text class="step-num" v-if="step <= i">{{ i + 1 }}</text>
					<SvgIcon v-else :path="icons.check" :size="20" color="#ffffff" :strokeWidth="3" />
				</view>
				<text class="step-label" :class="{ active: step >= i }">{{ s }}</text>
				<view class="step-line" v-if="i < steps.length - 1" :class="{ done: step > i }"></view>
			</view>
		</view>

		<scroll-view scroll-y class="scroll-area" :style="{ height: scrollHeight + 'px' }">

			<!-- ===== Step 0: 选择设备与计划 ===== -->
			<view class="content" v-if="step === 0">
				<view class="card">
					<text class="card-title">设备信息</text>
					<view class="field-row" @tap="showPicker('workshop')">
						<text class="field-label req">车间</text>
						<text class="field-value" :class="{ ph: !form.workshopName }">{{ form.workshopName || '请选择' }}</text>
						<text class="arr">›</text>
					</view>
					<view class="field-row" @tap="showPicker('line')">
						<text class="field-label req">产线</text>
						<text class="field-value" :class="{ ph: !form.lineName }">{{ form.lineName || '请选择' }}</text>
						<text class="arr">›</text>
					</view>
					<view class="field-row" @tap="showPicker('equipment')">
						<text class="field-label req">设备</text>
						<text class="field-value" :class="{ ph: !form.equipName }">{{ form.equipName || '请选择' }}</text>
						<text class="arr">›</text>
					</view>
				</view>
				<view class="card">
					<text class="card-title">生产信息</text>
					<view class="field-row" @tap="showPicker('product')">
						<text class="field-label req">产品</text>
						<text class="field-value" :class="{ ph: !form.productName }">{{ form.productName || '请选择' }}</text>
						<text class="arr">›</text>
					</view>
					<view class="field-row" @tap="showPicker('process')">
						<text class="field-label req">工序</text>
						<text class="field-value" :class="{ ph: !form.processName }">{{ form.processName || '请选择' }}</text>
						<text class="arr">›</text>
					</view>
					<view class="field-row" @tap="showPicker('plan')">
						<text class="field-label req">计划</text>
						<text class="field-value" :class="{ ph: !form.planName }">{{ form.planName || '请选择' }}</text>
						<text class="arr">›</text>
					</view>
				</view>
				<view class="card">
					<text class="card-title">对刀仪</text>
					<view class="field-row" @tap="showPicker('setter')">
						<text class="field-label req">选择对刀仪</text>
						<text class="field-value" :class="{ ph: !form.setterName }">{{ form.setterName || '请选择' }}</text>
						<text class="arr">›</text>
					</view>
					<view class="setter-info" v-if="form.setterId">
						<text class="setter-meta">{{ form.setterType }} · 精度 {{ form.setterPrecision }}</text>
					</view>
				</view>
				<view class="action-area">
					<view class="primary-btn" @tap="goStep1">
						<text class="primary-btn-text">下一步：扫码刀具</text>
					</view>
				</view>
			</view>

			<!-- ===== Step 1: 扫码刀具 & 显示设备刀位 ===== -->
			<view class="content" v-if="step === 1">
				<!-- 扫码区 -->
				<view class="card">
					<text class="card-title">扫描刀具唯一码</text>
					<view class="scan-row">
						<input class="scan-input" v-model="scanCode" placeholder="输入或扫描刀具码" placeholder-style="color:#b0b8c8" />
						<view class="scan-btn" @tap="onScan">
							<SvgIcon :path="icons.scan" :size="36" color="#ffffff" :strokeWidth="2" />
						</view>
					</view>
				</view>

				<!-- 扫码结果 -->
				<view class="card" v-if="scannedTool">
					<text class="card-title">新刀具信息</text>
					<view class="info-grid">
						<view class="info-cell">
							<text class="cell-label">刀具编号</text>
							<text class="cell-val blue">{{ scannedTool.code }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">刀具名称</text>
							<text class="cell-val">{{ scannedTool.name }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">刀具类型</text>
							<text class="cell-val">{{ scannedTool.type }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">刀具寿命</text>
							<text class="cell-val">{{ scannedTool.life }}次</text>
						</view>
						<view class="info-cell full">
							<text class="cell-label">规格型号</text>
							<text class="cell-val">{{ scannedTool.spec }}</text>
						</view>
					</view>
				</view>

				<!-- 设备当前刀位列表 -->
				<view class="card" v-if="scannedTool">
					<text class="card-title">当前设备刀位（{{ form.equipName }}）</text>
					<scroll-view scroll-x class="tool-table-scroll">
						<view class="tool-table-inner">
							<view class="tool-table-head">
								<text class="th" style="width: 80rpx;">刀位</text>
								<text class="th" style="width: 110rpx;">程序号</text>
								<text class="th" style="width: 240rpx;">刀具名称</text>
								<text class="th" style="width: 160rpx;">刀具编号</text>
								<text class="th" style="width: 130rpx;">类型</text>
								<text class="th" style="width: 130rpx;">寿命</text>
								<text class="th" style="width: 70rpx;">通道</text>
							</view>
							<view class="tool-table-row" v-for="t in equipTools" :key="t.pos">
								<text class="td" style="width: 80rpx; font-weight: 600;">{{ t.pos }}</text>
								<text class="td" style="width: 110rpx; color: #2b6eff;">{{ t.progNo }}</text>
								<text class="td" style="width: 240rpx;">{{ t.name }}</text>
								<text class="td td-sub-inline" style="width: 160rpx;">{{ t.code }}</text>
								<text class="td" style="width: 130rpx;">{{ t.type }}</text>
								<view style="width: 130rpx;">
									<text class="td">{{ t.lifeUsed }}/{{ t.life }}</text>
									<view class="life-bar">
										<view class="life-fill" :style="{ width: (t.lifeUsed / t.life * 100) + '%' }" :class="{ warn: t.lifeUsed / t.life > 0.8 }"></view>
									</view>
								</view>
								<text class="td" style="width: 70rpx;">CH{{ t.channel }}</text>
							</view>
						</view>
					</scroll-view>
					<view class="scroll-hint">
						<SvgIcon :path="icons.arrowLeftRight" :size="24" color="#b0b8c8" :strokeWidth="1.6" />
						<text class="scroll-hint-text">左右滑动查看更多</text>
					</view>
				</view>

				<view class="action-area" v-if="scannedTool">
					<view class="secondary-btn" @tap="step = 0">
						<text class="secondary-btn-text">上一步</text>
					</view>
					<view class="primary-btn" @tap="goStep2">
						<text class="primary-btn-text">开始对刀</text>
					</view>
				</view>
			</view>

			<!-- ===== Step 2: 对刀过程 & 结果 ===== -->
			<view class="content" v-if="step === 2">
				<view class="card">
					<text class="card-title">对刀仪：{{ form.setterName }}</text>

					<!-- 对刀进度 -->
					<view class="progress-area" v-if="settingStatus !== 'done'">
						<view class="progress-ring">
							<view class="ring-inner">
								<text class="ring-percent">{{ settingProgress }}%</text>
							</view>
						</view>
						<text class="progress-label">{{ settingStatusText }}</text>
						<view class="progress-bar-wrap">
							<view class="progress-bar-fill" :style="{ width: settingProgress + '%' }"></view>
						</view>
					</view>

					<!-- 对刀成功 -->
					<view class="success-area" v-if="settingStatus === 'done'">
						<view class="success-icon-wrap">
							<SvgIcon :path="icons.checkCircle" :size="80" color="#10b981" :strokeWidth="1.8" />
						</view>
						<text class="success-title">对刀成功</text>
						<view class="setting-result">
							<view class="result-item">
								<text class="result-label">对刀时间</text>
								<text class="result-val">{{ settingResult.settingTime }}</text>
							</view>
							<view class="result-item">
								<text class="result-label">测量半径</text>
								<text class="result-val blue">{{ settingResult.radius }} mm</text>
							</view>
							<view class="result-item">
								<text class="result-label">刀具编号</text>
								<text class="result-val">{{ scannedTool.code }}</text>
							</view>
							<view class="result-item">
								<text class="result-label">刀具名称</text>
								<text class="result-val">{{ scannedTool.name }}</text>
							</view>
						</view>
					</view>
				</view>

				<view class="action-area" v-if="settingStatus === 'done'">
					<view class="secondary-btn" @tap="step = 1">
						<text class="secondary-btn-text">重新对刀</text>
					</view>
					<view class="primary-btn" @tap="goStep3">
						<text class="primary-btn-text">选择刀位上刀</text>
					</view>
				</view>
			</view>

			<!-- ===== Step 3: 上刀写入 & 数据对比 ===== -->
			<view class="content" v-if="step === 3">
				<!-- 选择刀位 -->
				<view class="card" v-if="writeStatus === 'idle'">
					<text class="card-title">选择刀位</text>
					<view class="equip-tag">
						<SvgIcon :path="icons.monitor" :size="28" color="#f59e0b" :strokeWidth="1.8" />
						<text class="equip-tag-name">{{ form.equipName }}</text>
						<text class="equip-tag-code">{{ form.equipCode }} · {{ form.equipPositions }}刀位</text>
					</view>
					<view class="pos-grid">
						<view class="pos-item" :class="{ selected: selectedPos === p, occupied: isPosOccupied(p) }"
							v-for="p in positionList" :key="p" @tap="selectPos(p)">
							<text class="pos-text" :class="{ selected: selectedPos === p }">{{ p }}</text>
							<text class="pos-occ" v-if="isPosOccupied(p)">已占</text>
						</view>
					</view>
					<view class="field-row" v-if="selectedPos">
						<text class="field-label">选中刀位</text>
						<text class="field-value blue">{{ selectedPos }}</text>
					</view>
					<view class="field-row" v-if="selectedPos && getOldTool(selectedPos)">
						<text class="field-label">原刀具</text>
						<text class="field-value warn">{{ getOldTool(selectedPos).name }}</text>
					</view>
				</view>

				<!-- 写入进度 -->
				<view class="card" v-if="writeStatus === 'writing'">
					<text class="card-title">下发写入中</text>
					<view class="progress-area">
						<view class="progress-ring">
							<view class="ring-inner">
								<text class="ring-percent">{{ writeProgress }}%</text>
							</view>
						</view>
						<text class="progress-label">{{ writeStatusText }}</text>
						<view class="progress-bar-wrap">
							<view class="progress-bar-fill writing" :style="{ width: writeProgress + '%' }"></view>
						</view>
					</view>
				</view>

				<!-- 写入成功 & 数据对比 -->
				<view class="card" v-if="writeStatus === 'done'">
					<view class="success-area" style="margin-bottom: 32rpx;">
						<view class="success-icon-wrap">
							<SvgIcon :path="icons.checkCircle" :size="72" color="#10b981" :strokeWidth="1.8" />
						</view>
						<text class="success-title">上刀写入成功</text>
						<text class="success-sub">刀位 {{ selectedPos }} 数据已下发至 {{ form.equipName }}</text>
					</view>
				</view>

				<!-- 数据对比：卡片式 -->
				<view class="card" v-if="writeStatus === 'done'">
					<text class="card-title">数据对比</text>
					<view class="compare-cards">
						<!-- 原刀具 -->
						<view class="cmp-card old">
							<view class="cmp-card-head old">
								<text class="cmp-head-text">原刀具</text>
							</view>
							<view class="cmp-field" v-for="c in compareData" :key="'old-'+c.label">
								<text class="cmp-label">{{ c.label }}</text>
								<text class="cmp-val old">{{ c.oldVal || '—' }}</text>
							</view>
						</view>
						<!-- 新刀具 -->
						<view class="cmp-card new">
							<view class="cmp-card-head new">
								<text class="cmp-head-text new">新刀具</text>
							</view>
							<view class="cmp-field" v-for="c in compareData" :key="'new-'+c.label">
								<text class="cmp-label">{{ c.label }}</text>
								<text class="cmp-val new" :class="{ changed: c.changed }">{{ c.newVal }}</text>
							</view>
						</view>
					</view>
				</view>

				<!-- 操作按钮 -->
				<view class="action-area" v-if="writeStatus === 'idle' && selectedPos">
					<view class="secondary-btn" @tap="step = 2">
						<text class="secondary-btn-text">上一步</text>
					</view>
					<view class="primary-btn" @tap="startWrite">
						<text class="primary-btn-text">确认上刀</text>
					</view>
				</view>
				<view class="action-area" v-if="writeStatus === 'done'">
					<view class="secondary-btn" @tap="resetAll">
						<text class="secondary-btn-text">继续上刀</text>
					</view>
					<view class="primary-btn" @tap="goBack">
						<text class="primary-btn-text">完成返回</text>
					</view>
				</view>
			</view>

			<view style="height: 40rpx;"></view>
		</scroll-view>

		<!-- Picker 弹窗 -->
		<view class="mask" v-if="pickerVisible" @tap="pickerVisible = false">
			<view class="picker-popup" @tap.stop>
				<view class="picker-header">
					<text class="picker-title">{{ pickerTitle }}</text>
					<view class="picker-close" @tap="pickerVisible = false">
						<text class="picker-close-x">×</text>
					</view>
				</view>
				<scroll-view scroll-y style="max-height: 600rpx;">
					<view class="picker-item" v-for="item in pickerList" :key="item.id" @tap="onPickerSelect(item)">
						<view style="flex:1;">
							<text class="picker-name">{{ item.name }}</text>
							<text class="picker-desc" v-if="item.desc">{{ item.desc }}</text>
						</view>
						<text class="picker-check" v-if="item.id === pickerSelectedId">✓</text>
					</view>
					<view class="picker-empty" v-if="pickerList.length === 0">
						<text class="picker-empty-text">暂无选项</text>
					</view>
				</scroll-view>
			</view>
		</view>

		<!-- Toast -->
		<view class="toast" v-if="toastText" :style="{ top: (statusBarHeight + 100) + 'px' }">
			<text class="toast-text">{{ toastText }}</text>
		</view>
	</view>
</template>

<script>
import SvgIcon from '@/components/SvgIcon.vue'
import { TOOL_WORKSHOPS, PRODUCTS, PROCESSES, PLANS, TOOL_SETTERS, EQUIP_TOOLS, simulateScan, simulateToolSetting } from '@/data/tool.js'
import { requestCamera } from '@/utils/permission.js'
import { themeMixin } from '@/utils/theme.js'

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			scrollHeight: 600,
			steps: ['选择设备', '扫码刀具', '对刀', '上刀'],
			step: 0,
			// Step 0 表单
			form: {
				workshopId: '', workshopName: '',
				lineId: '', lineName: '',
				equipId: '', equipName: '', equipCode: '', equipPositions: 24,
				productId: '', productName: '',
				processId: '', processName: '',
				planId: '', planName: '',
				setterId: '', setterName: '', setterType: '', setterPrecision: '',
			},
			// Step 1 扫码
			scanCode: '',
			scannedTool: null,
			equipTools: [],
			// Step 2 对刀
			settingStatus: 'idle', // idle | running | done
			settingProgress: 0,
			settingResult: {},
			settingTimer: null,
			// Step 3 上刀
			selectedPos: '',
			writeStatus: 'idle', // idle | writing | done
			writeProgress: 0,
			writeTimer: null,
			// Picker
			pickerVisible: false,
			pickerTitle: '',
			pickerList: [],
			pickerType: '',
			pickerSelectedId: '',
			// Toast
			toastText: '',
			toastTimer: null,
			// Icons
			icons: {
				back: '<polyline points="15 18 9 12 15 6"/>',
				check: '<polyline points="20 6 9 17 4 12"/>',
				checkCircle: '<path d="M22 11.08V12a10 10 0 11-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/>',
				scan: '<path d="M3 7V5a2 2 0 012-2h2"/><path d="M17 3h2a2 2 0 012 2v2"/><path d="M21 17v2a2 2 0 01-2 2h-2"/><path d="M7 21H5a2 2 0 01-2-2v-2"/><line x1="7" y1="12" x2="17" y2="12"/>',
				arrowLeftRight: '<polyline points="17 11 21 7 17 3"/><line x1="21" y1="7" x2="9" y2="7"/><polyline points="7 21 3 17 7 13"/><line x1="3" y1="17" x2="15" y2="17"/>',
				monitor: '<rect x="2" y="3" width="20" height="14" rx="2"/><path d="M8 21h8m-4-4v4"/>',
			},
		}
	},
	computed: {
		settingStatusText() {
			if (this.settingProgress < 30) return '连接对刀仪...'
			if (this.settingProgress < 60) return '测量中...'
			if (this.settingProgress < 90) return '数据校验...'
			return '即将完成...'
		},
		writeStatusText() {
			if (this.writeProgress < 25) return '下发指令...'
			if (this.writeProgress < 50) return '写入刀位数据...'
			if (this.writeProgress < 75) return '校验写入...'
			return '同步完成...'
		},
		positionList() {
			const count = this.form.equipPositions || 12
			const list = []
			for (let i = 1; i <= count; i++) {
				list.push('T' + String(i).padStart(2, '0'))
			}
			return list
		},
		compareData() {
			if (!this.scannedTool || !this.selectedPos) return []
			const old = this.getOldTool(this.selectedPos)
			const nw = this.scannedTool
			const sr = this.settingResult
			return [
				{ label: '对刀时间', oldVal: old ? old.settingTime : '', newVal: sr.settingTime, changed: true },
				{ label: '刀位号', oldVal: this.selectedPos, newVal: this.selectedPos, changed: false },
				{ label: '程序号', oldVal: old ? old.progNo : '', newVal: old ? old.progNo : 'P0101', changed: false },
				{ label: '刀具名称', oldVal: old ? old.name : '', newVal: nw.name, changed: !old || old.name !== nw.name },
				{ label: '刀具编号', oldVal: old ? old.code : '', newVal: nw.code, changed: true },
				{ label: '刀具类型', oldVal: old ? old.type : '', newVal: nw.type, changed: !old || old.type !== nw.type },
				{ label: '半径(mm)', oldVal: old ? old.radius : '', newVal: sr.radius, changed: true },
			]
		},
	},
	onLoad() {
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		const topH = this.statusBarHeight + 44
		const stepH = 80
		this.scrollHeight = sys.windowHeight - topH - stepH
	},
	onUnload() {
		clearInterval(this.settingTimer)
		clearInterval(this.writeTimer)
	},
	methods: {
		// ===== 步骤控制 =====
		goStep1() {
			if (!this.form.workshopId) { this.showToast('请选择车间'); return }
			if (!this.form.lineId) { this.showToast('请选择产线'); return }
			if (!this.form.equipId) { this.showToast('请选择设备'); return }
			if (!this.form.productId) { this.showToast('请选择产品'); return }
			if (!this.form.processId) { this.showToast('请选择工序'); return }
			if (!this.form.planId) { this.showToast('请选择计划'); return }
			if (!this.form.setterId) { this.showToast('请选择对刀仪'); return }
			// 加载设备刀位
			this.equipTools = EQUIP_TOOLS[this.form.equipId] ? JSON.parse(JSON.stringify(EQUIP_TOOLS[this.form.equipId])) : []
			this.step = 1
		},
		goStep2() {
			if (!this.scannedTool) { this.showToast('请先扫码获取刀具信息'); return }
			this.step = 2
			this.settingStatus = 'idle'
			this.settingProgress = 0
			// 自动开始对刀
			this.startSetting()
		},
		goStep3() {
			this.step = 3
			this.writeStatus = 'idle'
			this.writeProgress = 0
			this.selectedPos = ''
		},
		// ===== 扫码 =====
		async onScan() {
			// 请求相机权限后扫码
			const ok = await requestCamera()
			if (!ok) return
			uni.scanCode({
				success: (res) => {
					this.scanCode = res.result || ''
					this.handleScanResult()
				},
				fail: () => {
					// 模拟扫码
					this.scannedTool = simulateScan()
					this.scanCode = this.scannedTool.code
					this.showToast('已模拟扫码：' + this.scannedTool.code)
				}
			})
		},
		handleScanResult() {
			// 模拟解析扫码结果
			this.scannedTool = simulateScan()
			this.scannedTool.code = this.scanCode || this.scannedTool.code
		},
		// ===== 对刀 =====
		startSetting() {
			this.settingStatus = 'running'
			this.settingProgress = 0
			clearInterval(this.settingTimer)
			this.settingTimer = setInterval(() => {
				this.settingProgress += Math.floor(Math.random() * 8) + 3
				if (this.settingProgress >= 100) {
					this.settingProgress = 100
					clearInterval(this.settingTimer)
					// 生成对刀结果
					this.settingResult = simulateToolSetting(this.scannedTool)
					this.settingStatus = 'done'
				}
			}, 300)
		},
		// ===== 上刀 =====
		isPosOccupied(pos) {
			return this.equipTools.some(t => t.pos === pos)
		},
		getOldTool(pos) {
			return this.equipTools.find(t => t.pos === pos) || null
		},
		selectPos(pos) {
			this.selectedPos = pos
		},
		startWrite() {
			if (!this.selectedPos) { this.showToast('请选择刀位'); return }
			this.writeStatus = 'writing'
			this.writeProgress = 0
			clearInterval(this.writeTimer)
			this.writeTimer = setInterval(() => {
				this.writeProgress += Math.floor(Math.random() * 10) + 5
				if (this.writeProgress >= 100) {
					this.writeProgress = 100
					clearInterval(this.writeTimer)
					this.writeStatus = 'done'
				}
			}, 250)
		},
		resetAll() {
			this.step = 1
			this.scannedTool = null
			this.scanCode = ''
			this.settingStatus = 'idle'
			this.settingProgress = 0
			this.settingResult = {}
			this.selectedPos = ''
			this.writeStatus = 'idle'
			this.writeProgress = 0
		},
		// ===== Picker =====
		showPicker(type) {
			this.pickerType = type
			switch (type) {
				case 'workshop':
					this.pickerTitle = '选择车间'
					this.pickerList = TOOL_WORKSHOPS.map(w => ({ id: w.id, name: w.name }))
					this.pickerSelectedId = this.form.workshopId
					break
				case 'line':
					if (!this.form.workshopId) { this.showToast('请先选择车间'); return }
					this.pickerTitle = '选择产线'
					const ws = TOOL_WORKSHOPS.find(w => w.id === this.form.workshopId)
					this.pickerList = ws ? ws.lines.map(l => ({ id: l.id, name: l.name })) : []
					this.pickerSelectedId = this.form.lineId
					break
				case 'equipment':
					if (!this.form.lineId) { this.showToast('请先选择产线'); return }
					this.pickerTitle = '选择设备'
					const ws2 = TOOL_WORKSHOPS.find(w => w.id === this.form.workshopId)
					const ln = ws2 ? ws2.lines.find(l => l.id === this.form.lineId) : null
					this.pickerList = ln ? ln.equipments.map(e => ({ id: e.id, name: e.name, desc: e.code + ' · ' + e.positions + '刀位 · ' + e.channels + '通道' })) : []
					this.pickerSelectedId = this.form.equipId
					break
				case 'product':
					this.pickerTitle = '选择产品'
					this.pickerList = PRODUCTS.map(p => ({ id: p.id, name: p.name, desc: p.code }))
					this.pickerSelectedId = this.form.productId
					break
				case 'process':
					this.pickerTitle = '选择工序'
					this.pickerList = PROCESSES.map(p => ({ id: p.id, name: p.name, desc: p.code }))
					this.pickerSelectedId = this.form.processId
					break
				case 'plan':
					this.pickerTitle = '选择生产计划'
					this.pickerList = PLANS.map(p => ({ id: p.id, name: p.name, desc: p.product + ' · ' + p.qty + '件' }))
					this.pickerSelectedId = this.form.planId
					break
				case 'setter':
					this.pickerTitle = '选择对刀仪'
					this.pickerList = TOOL_SETTERS.map(s => ({ id: s.id, name: s.name, desc: s.type + ' · ' + s.precision }))
					this.pickerSelectedId = this.form.setterId
					break
			}
			this.pickerVisible = true
		},
		onPickerSelect(item) {
			const t = this.pickerType
			switch (t) {
				case 'workshop':
					this.form.workshopId = item.id; this.form.workshopName = item.name
					this.form.lineId = ''; this.form.lineName = ''
					this.form.equipId = ''; this.form.equipName = ''; this.form.equipCode = ''
					break
				case 'line':
					this.form.lineId = item.id; this.form.lineName = item.name
					this.form.equipId = ''; this.form.equipName = ''; this.form.equipCode = ''
					break
				case 'equipment':
					this.form.equipId = item.id; this.form.equipName = item.name
					// 找到设备信息
					const ws = TOOL_WORKSHOPS.find(w => w.id === this.form.workshopId)
					const ln = ws ? ws.lines.find(l => l.id === this.form.lineId) : null
					const eq = ln ? ln.equipments.find(e => e.id === item.id) : null
					if (eq) {
						this.form.equipCode = eq.code
						this.form.equipPositions = eq.positions
					}
					break
				case 'product':
					this.form.productId = item.id; this.form.productName = item.name; break
				case 'process':
					this.form.processId = item.id; this.form.processName = item.name; break
				case 'plan':
					this.form.planId = item.id; this.form.planName = item.name; break
				case 'setter':
					this.form.setterId = item.id; this.form.setterName = item.name
					const setter = TOOL_SETTERS.find(s => s.id === item.id)
					if (setter) { this.form.setterType = setter.type; this.form.setterPrecision = setter.precision }
					break
			}
			this.pickerVisible = false
		},
		goBack() {
			uni.navigateBack({ delta: 1, fail: () => { uni.redirectTo({ url: '/pages/home/home' }) } })
		},
		showToast(msg) {
			this.toastText = msg
			clearTimeout(this.toastTimer)
			this.toastTimer = setTimeout(() => { this.toastText = '' }, 2000)
		}
	}
}
</script>

<style scoped>
.page { min-height: 100vh; background: #f0f4f8; }

/* 导航栏 */
.top-bar { background: linear-gradient(135deg, #f59e0b 0%, #d97706 100%); z-index: 10; }
.top-bar-inner { height: 88rpx; display: flex; align-items: center; justify-content: space-between; padding: 0 24rpx; }
.back-btn { width: 72rpx; height: 72rpx; display: flex; align-items: center; justify-content: center; }
.top-title { font-size: 34rpx; font-weight: 700; color: #ffffff; }

/* 步骤条 */
.step-bar {
	display: flex; flex-direction: row; align-items: flex-start; justify-content: center;
	background: #ffffff; padding: 24rpx 20rpx 20rpx; border-bottom: 1rpx solid rgba(0,0,0,0.06);
}
.step-item { display: flex; flex-direction: column; align-items: center; position: relative; flex: 1; }
.step-dot {
	width: 44rpx; height: 44rpx; border-radius: 22rpx; background: #e2e6ed;
	display: flex; align-items: center; justify-content: center; z-index: 2;
}
.step-dot.active { background: #f59e0b; }
.step-dot.done { background: #10b981; }
.step-num { font-size: 22rpx; color: #ffffff; font-weight: 700; }
.step-label { font-size: 20rpx; color: #b0b8c8; margin-top: 8rpx; }
.step-label.active { color: #1a2233; font-weight: 600; }
.step-line {
	position: absolute; top: 22rpx; left: 50%; width: 100%; height: 4rpx; background: #e2e6ed; z-index: 1;
}
.step-line.done { background: #10b981; }

/* 内容 */
.scroll-area { position: relative; }
.content { padding: 24rpx 24rpx 0; }

/* 卡片 */
.card {
	background: #ffffff; border-radius: 24rpx; padding: 28rpx 32rpx; margin-bottom: 20rpx;
	border: 1rpx solid rgba(0,0,0,0.06); box-shadow: 0 4rpx 24rpx rgba(0,0,0,0.04);
}
.card-title { font-size: 28rpx; font-weight: 700; color: #1a2233; display: block; margin-bottom: 20rpx; }

/* 字段行 */
.field-row {
	display: flex; flex-direction: row; align-items: center; min-height: 72rpx;
	border-bottom: 1rpx solid rgba(0,0,0,0.04); padding: 12rpx 0;
}
.field-row:last-child { border-bottom: none; }
.field-label { font-size: 26rpx; color: #3d4a5c; width: 160rpx; flex-shrink: 0; }
.field-label.req::before { content: '*'; color: #e84d4d; margin-right: 4rpx; }
.field-value { flex: 1; text-align: right; font-size: 26rpx; color: #1a2233; font-weight: 500; }
.field-value.ph { color: #b0b8c8; font-weight: 400; }
.field-value.blue { color: #2b6eff; }
.field-value.warn { color: #e6a817; }
.arr { font-size: 32rpx; color: #b0b8c8; margin-left: 8rpx; }

.setter-info { padding: 12rpx 0 0; }
.setter-meta { font-size: 22rpx; color: #7a8599; }

/* 操作按钮 */
.action-area { display: flex; flex-direction: row; padding: 16rpx 0 24rpx; }
.primary-btn {
	flex: 1; height: 88rpx; border-radius: 44rpx;
	background: linear-gradient(135deg, #f59e0b, #d97706);
	display: flex; align-items: center; justify-content: center;
	box-shadow: 0 8rpx 32rpx rgba(245,158,11,0.25); margin-left: 16rpx;
}
.primary-btn-text { font-size: 28rpx; font-weight: 700; color: #ffffff; }
.secondary-btn {
	height: 88rpx; border-radius: 44rpx; background: #f5f7fa; border: 1rpx solid rgba(0,0,0,0.08);
	display: flex; align-items: center; justify-content: center; padding: 0 40rpx;
}
.secondary-btn-text { font-size: 28rpx; font-weight: 600; color: #7a8599; }

/* ===== Step 1 扫码 ===== */
.scan-row { display: flex; flex-direction: row; align-items: center; }
.scan-input {
	flex: 1; height: 80rpx; background: #f5f7fa; border-radius: 16rpx; padding: 0 24rpx;
	font-size: 26rpx; color: #1a2233; border: 2rpx solid rgba(0,0,0,0.06);
}
.scan-btn {
	width: 80rpx; height: 80rpx; border-radius: 16rpx; background: linear-gradient(135deg, #f59e0b, #d97706);
	display: flex; align-items: center; justify-content: center; margin-left: 16rpx;
}

/* 信息网格 */
.info-grid { display: flex; flex-direction: row; flex-wrap: wrap; }
.info-cell { width: 50%; margin-bottom: 16rpx; }
.info-cell.full { width: 100%; }
.cell-label { font-size: 22rpx; color: #7a8599; display: block; margin-bottom: 4rpx; }
.cell-val { font-size: 26rpx; color: #1a2233; font-weight: 500; display: block; }
.cell-val.blue { color: #2b6eff; }

/* 刀位表格（横向滚动） */
.tool-table-scroll { white-space: nowrap; }
.tool-table-inner { min-width: 920rpx; }
.tool-table-head {
	display: flex; flex-direction: row; align-items: center;
	background: #f5f7fa; padding: 14rpx 16rpx; border-radius: 12rpx; margin-bottom: 8rpx;
}
.th { font-size: 20rpx; color: #7a8599; font-weight: 600; flex-shrink: 0; }
.tool-table-row {
	display: flex; flex-direction: row; align-items: center;
	padding: 16rpx 16rpx; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.td { font-size: 22rpx; color: #1a2233; display: block; flex-shrink: 0; overflow: hidden; text-overflow: ellipsis; }
.td-sub-inline { color: #7a8599; font-size: 20rpx; }
.scroll-hint {
	display: flex; flex-direction: row; align-items: center; justify-content: center;
	padding: 12rpx 0 0; opacity: 0.6;
}
.scroll-hint-text { font-size: 20rpx; color: #b0b8c8; margin-left: 6rpx; }

/* 寿命条 */
.life-bar { height: 6rpx; background: #e2e6ed; border-radius: 3rpx; margin-top: 6rpx; }
.life-fill { height: 6rpx; background: #10b981; border-radius: 3rpx; }
.life-fill.warn { background: #e84d4d; }

/* ===== Step 2 对刀 ===== */
.progress-area { display: flex; flex-direction: column; align-items: center; padding: 32rpx 0; }
.progress-ring {
	width: 160rpx; height: 160rpx; border-radius: 80rpx;
	border: 8rpx solid rgba(245,158,11,0.15);
	display: flex; align-items: center; justify-content: center; margin-bottom: 20rpx;
}
.ring-inner {
	width: 130rpx; height: 130rpx; border-radius: 65rpx; background: rgba(245,158,11,0.06);
	display: flex; align-items: center; justify-content: center;
}
.ring-percent { font-size: 36rpx; font-weight: 700; color: #f59e0b; }
.progress-label { font-size: 26rpx; color: #3d4a5c; font-weight: 500; margin-bottom: 20rpx; }
.progress-bar-wrap {
	width: 100%; height: 12rpx; background: #e2e6ed; border-radius: 6rpx; overflow: hidden;
}
.progress-bar-fill {
	height: 12rpx; background: linear-gradient(90deg, #f59e0b, #d97706); border-radius: 6rpx;
	transition: width 0.3s ease;
}
.progress-bar-fill.writing {
	background: linear-gradient(90deg, #2b6eff, #3b7dff);
}

/* 对刀成功 */
.success-area { display: flex; flex-direction: column; align-items: center; padding: 24rpx 0; }
.success-icon-wrap { margin-bottom: 16rpx; }
.success-title { font-size: 32rpx; font-weight: 700; color: #10b981; margin-bottom: 8rpx; }
.success-sub { font-size: 24rpx; color: #7a8599; }
.setting-result { width: 100%; margin-top: 28rpx; }
.result-item {
	display: flex; flex-direction: row; justify-content: space-between; align-items: center;
	padding: 16rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.result-item:last-child { border-bottom: none; }
.result-label { font-size: 24rpx; color: #7a8599; }
.result-val { font-size: 26rpx; color: #1a2233; font-weight: 600; }
.result-val.blue { color: #2b6eff; }

/* ===== Step 3 刀位选择 ===== */
.pos-grid {
	display: flex; flex-direction: row; flex-wrap: wrap; margin-bottom: 16rpx;
}
.pos-item {
	width: 100rpx; height: 80rpx; border-radius: 14rpx; border: 2rpx solid #e2e6ed;
	display: flex; flex-direction: column; align-items: center; justify-content: center;
	margin: 0 12rpx 12rpx 0; background: #f8fafc;
}
.pos-item.occupied { border-color: rgba(230,168,23,0.4); background: rgba(230,168,23,0.06); }
.pos-item.selected { border-color: #f59e0b; background: rgba(245,158,11,0.1); }
.pos-text { font-size: 24rpx; color: #1a2233; font-weight: 600; }
.pos-text.selected { color: #d97706; }
.pos-occ { font-size: 16rpx; color: #e6a817; margin-top: 2rpx; }

/* 设备标签 */
.equip-tag {
	display: flex; flex-direction: row; align-items: center;
	background: rgba(245,158,11,0.06); border: 1rpx solid rgba(245,158,11,0.2);
	border-radius: 14rpx; padding: 14rpx 20rpx; margin-bottom: 20rpx;
}
.equip-tag-name { font-size: 26rpx; font-weight: 600; color: #1a2233; margin-left: 10rpx; }
.equip-tag-code { font-size: 22rpx; color: #7a8599; margin-left: 12rpx; }

/* 数据对比卡片 */
.compare-cards { display: flex; flex-direction: row; }
.cmp-card {
	flex: 1; border-radius: 16rpx; overflow: hidden; border: 1rpx solid rgba(0,0,0,0.06);
}
.cmp-card.old { margin-right: 12rpx; }
.cmp-card.new { margin-left: 0; }
.cmp-card-head {
	padding: 14rpx 16rpx; display: flex; align-items: center; justify-content: center;
}
.cmp-card-head.old { background: #f5f7fa; }
.cmp-card-head.new { background: rgba(43,110,255,0.08); }
.cmp-head-text { font-size: 24rpx; font-weight: 700; color: #7a8599; }
.cmp-head-text.new { color: #2b6eff; }
.cmp-field {
	padding: 14rpx 16rpx; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.cmp-field:last-child { border-bottom: none; }
.cmp-label { font-size: 20rpx; color: #7a8599; display: block; margin-bottom: 4rpx; }
.cmp-val { font-size: 24rpx; color: #1a2233; font-weight: 500; display: block; }
.cmp-val.old { color: #7a8599; }
.cmp-val.new { color: #1a2233; }
.cmp-val.changed { color: #2b6eff; font-weight: 600; }

/* ===== Picker ===== */
.mask {
	position: fixed; top: 0; left: 0; right: 0; bottom: 0;
	background: rgba(0,0,0,0.45); display: flex; align-items: flex-end; z-index: 999;
}
.picker-popup {
	width: 100%; background: #ffffff; border-radius: 32rpx 32rpx 0 0;
	padding: 0 36rpx 40rpx; max-height: 70vh;
}
.picker-header {
	display: flex; flex-direction: row; align-items: center; justify-content: space-between;
	padding: 32rpx 0 20rpx; border-bottom: 1rpx solid rgba(0,0,0,0.06);
}
.picker-title { font-size: 30rpx; font-weight: 700; color: #1a2233; }
.picker-close { width: 56rpx; height: 56rpx; display: flex; align-items: center; justify-content: center; }
.picker-close-x { font-size: 40rpx; color: #7a8599; }
.picker-item {
	display: flex; flex-direction: row; align-items: center; justify-content: space-between;
	padding: 28rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.picker-name { font-size: 28rpx; color: #1a2233; font-weight: 500; display: block; }
.picker-desc { font-size: 22rpx; color: #7a8599; display: block; margin-top: 4rpx; }
.picker-check { font-size: 28rpx; color: #f59e0b; font-weight: 700; }
.picker-empty { padding: 60rpx 0; display: flex; align-items: center; justify-content: center; }
.picker-empty-text { font-size: 26rpx; color: #b0b8c8; }

/* Toast */
.toast {
	position: fixed; left: 50%; transform: translateX(-50%);
	background: rgba(0,0,0,0.72); border-radius: 16rpx; padding: 16rpx 40rpx; z-index: 9999;
}
.toast-text { font-size: 26rpx; color: #ffffff; }
</style>
