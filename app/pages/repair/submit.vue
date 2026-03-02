<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">
		<!-- 导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="icons.back" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">设备报修</text>
				<view style="width: 72rpx;"></view>
			</view>
		</view>

		<scroll-view scroll-y class="scroll-area" :style="{ height: scrollHeight + 'px' }">
			<view class="content">

				<!-- 基本信息 -->
				<view class="card">
					<text class="card-title">报修信息</text>

					<!-- 车间选择 -->
					<view class="field-row" @tap="showPicker('workshop')">
						<text class="field-label req">车间</text>
						<text class="field-value" :class="{ placeholder: !form.workshopName }">{{ form.workshopName || '请选择车间' }}</text>
						<text class="field-arrow">›</text>
					</view>

					<!-- 产线选择 -->
					<view class="field-row" @tap="showPicker('line')">
						<text class="field-label req">产线</text>
						<text class="field-value" :class="{ placeholder: !form.lineName }">{{ form.lineName || '请选择产线' }}</text>
						<text class="field-arrow">›</text>
					</view>

					<!-- 设备选择 -->
					<view class="field-row" @tap="showPicker('equipment')">
						<text class="field-label req">报修设备</text>
						<text class="field-value" :class="{ placeholder: !form.equipName }">{{ form.equipName || '请选择设备' }}</text>
						<text class="field-arrow">›</text>
					</view>

					<!-- 设备编号（自动带出） -->
					<view class="field-row" v-if="form.equipCode">
						<text class="field-label">设备编号</text>
						<text class="field-value">{{ form.equipCode }}</text>
					</view>
				</view>

				<!-- 故障信息 -->
				<view class="card">
					<text class="card-title">故障信息</text>

					<!-- 是否停机 -->
					<view class="field-row">
						<text class="field-label req">是否停机</text>
						<view class="shutdown-switch">
							<view class="shutdown-btn" :class="{ on: form.isShutdown, danger: form.isShutdown }" @tap="form.isShutdown = true">
								<text class="shutdown-btn-text" :class="{ on: form.isShutdown, danger: form.isShutdown }">是（已停机）</text>
							</view>
							<view class="shutdown-btn" :class="{ on: !form.isShutdown }" @tap="form.isShutdown = false">
								<text class="shutdown-btn-text" :class="{ on: !form.isShutdown }">否（运行中）</text>
							</view>
						</view>
					</view>

					<!-- 故障类型 -->
					<view class="field-row" @tap="showPicker('faultType')">
						<text class="field-label req">故障类型</text>
						<text class="field-value" :class="{ placeholder: !form.faultTypeName }">{{ form.faultTypeName || '请选择故障类型' }}</text>
						<text class="field-arrow">›</text>
					</view>

					<!-- 紧急程度 -->
					<view class="field-row">
						<text class="field-label req">紧急程度</text>
						<view class="urgency-row">
							<view class="urgency-btn" :class="{ on: form.urgency === u.name }"
								v-for="u in urgencyLevels" :key="u.id" @tap="form.urgency = u.name; form.urgencyColor = u.color"
								:style="form.urgency === u.name ? { background: u.color + '16', borderColor: u.color + '60' } : {}">
								<text class="urgency-text" :style="form.urgency === u.name ? { color: u.color } : {}">{{ u.name }}</text>
							</view>
						</view>
					</view>

					<!-- 故障描述 -->
					<view class="field-row-col">
						<text class="field-label req">故障描述</text>
						<textarea class="textarea-input" v-model="form.faultDesc"
							placeholder="请详细描述故障现象、发生时间、影响情况..."
							placeholder-style="color:#b0b8c8" :maxlength="500" />
						<text class="char-count">{{ form.faultDesc.length }}/500</text>
					</view>
				</view>

				<!-- 现场照片 -->
				<view class="card">
					<text class="card-title">现场照片（可选）</text>
					<view class="photo-grid">
						<view class="photo-item" v-for="(p, i) in form.photos" :key="i" @tap="previewPhoto(i)">
							<image class="photo-img" :src="p" mode="aspectFill" />
							<view class="photo-del" @tap.stop="removePhoto(i)">
								<text class="photo-del-x">×</text>
							</view>
						</view>
						<view class="photo-add" v-if="form.photos.length < 6" @tap="addPhoto">
							<SvgIcon :path="icons.camera" :size="48" color="#b0b8c8" :strokeWidth="1.6" />
							<text class="photo-add-text">拍照/相册</text>
						</view>
					</view>
				</view>

				<!-- 报修人 -->
				<view class="card">
					<text class="card-title">报修人信息</text>
					<view class="field-row">
						<text class="field-label">报修人</text>
						<text class="field-value">{{ form.reporter }}</text>
					</view>
					<view class="field-row">
						<text class="field-label">所属部门</text>
						<text class="field-value">{{ form.reporterDept }}</text>
					</view>
				</view>

				<view style="height: 160rpx;"></view>
			</view>
		</scroll-view>

		<!-- 底部提交 -->
		<view class="bottom-bar">
			<view class="submit-btn" @tap="onSubmit">
				<text class="submit-btn-text">提交报修</text>
			</view>
		</view>

		<!-- Picker 弹窗 -->
		<view class="mask" v-if="pickerVisible" @tap="pickerVisible = false">
			<view class="picker-popup" @tap.stop>
				<view class="picker-header">
					<text class="picker-title">{{ pickerTitle }}</text>
					<view class="picker-close" @tap="pickerVisible = false">
						<text class="picker-close-x">×</text>
					</view>
				</view>
				<scroll-view scroll-y class="picker-list" style="max-height: 600rpx;">
					<view class="picker-item" v-for="item in pickerList" :key="item.id" @tap="onPickerSelect(item)">
						<text class="picker-item-name">{{ item.name }}</text>
						<text class="picker-item-desc" v-if="item.desc">{{ item.desc }}</text>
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
import { FAULT_TYPES, URGENCY_LEVELS, genRepairNo } from '@/data/repair.js'
import { requestCameraAndAlbum } from '@/utils/permission.js'
import { themeMixin } from '@/utils/theme.js'

// 模拟车间、产线、设备数据（复用 spare-parts 里的结构简化版）
const WORKSHOPS = [
	{
		id: 'ws-a', name: 'A车间',
		lines: [
			{ id: 'ln-a1', name: 'A1 产线', equipments: [
				{ id: 'eq-a1-1', name: 'CNC-12 加工中心', code: 'CNC-12' },
				{ id: 'eq-a1-2', name: 'CNC-01 数控车床', code: 'CNC-01' },
				{ id: 'eq-a1-3', name: 'CNC-02 数控车床', code: 'CNC-02' },
			]},
			{ id: 'ln-a2', name: 'A2 产线', equipments: [
				{ id: 'eq-a2-1', name: 'CNC-10 加工中心', code: 'CNC-10' },
			]},
			{ id: 'ln-a3', name: 'A3 产线', equipments: [
				{ id: 'eq-a3-1', name: 'CNC-07 数控车床', code: 'CNC-07' },
				{ id: 'eq-a3-2', name: 'CNC-08 数控车床', code: 'CNC-08' },
			]},
		]
	},
	{
		id: 'ws-b', name: 'B车间',
		lines: [
			{ id: 'ln-b1', name: 'B1 产线', equipments: [
				{ id: 'eq-b1-1', name: 'CNC-03 数控磨床', code: 'CNC-03' },
			]},
			{ id: 'ln-b2', name: 'B2 产线', equipments: [
				{ id: 'eq-b2-1', name: 'INV-B2 变频器', code: 'INV-B2' },
				{ id: 'eq-b2-2', name: 'PLC-B2 控制器', code: 'PLC-B2' },
			]},
		]
	},
	{
		id: 'ws-c', name: 'C车间',
		lines: [
			{ id: 'ln-c1', name: 'C1 产线', equipments: [
				{ id: 'eq-c1-1', name: 'CNC-05 数控铣床', code: 'CNC-05' },
			]},
		]
	},
]

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			scrollHeight: 600,
			form: {
				workshopId: '', workshopName: '',
				lineId: '', lineName: '',
				equipId: '', equipName: '', equipCode: '',
				faultTypeId: '', faultTypeName: '',
				urgency: '一般', urgencyColor: '#e6a817',
				isShutdown: false,
				faultDesc: '',
				photos: [],
				reporter: '当前操作工',
				reporterDept: 'A车间',
			},
			faultTypes: FAULT_TYPES,
			urgencyLevels: URGENCY_LEVELS,
			workshops: WORKSHOPS,
			// Picker
			pickerVisible: false,
			pickerType: '',
			pickerTitle: '',
			pickerList: [],
			// Toast
			toastText: '',
			toastTimer: null,
			// Icons
			icons: {
				back: '<polyline points="15 18 9 12 15 6"/>',
				camera: '<path d="M23 19a2 2 0 01-2 2H3a2 2 0 01-2-2V8a2 2 0 012-2h4l2-3h6l2 3h4a2 2 0 012 2z"/><circle cx="12" cy="13" r="4"/>',
			}
		}
	},
	onLoad() {
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		const topH = this.statusBarHeight + 44
		const bottomH = 120
		this.scrollHeight = sys.windowHeight - topH - bottomH
	},
	methods: {
		// ===== Picker =====
		showPicker(type) {
			this.pickerType = type
			switch (type) {
				case 'workshop':
					this.pickerTitle = '选择车间'
					this.pickerList = this.workshops.map(w => ({ id: w.id, name: w.name }))
					break
				case 'line':
					if (!this.form.workshopId) { this.showToast('请先选择车间'); return }
					this.pickerTitle = '选择产线'
					const ws = this.workshops.find(w => w.id === this.form.workshopId)
					this.pickerList = ws ? ws.lines.map(l => ({ id: l.id, name: l.name })) : []
					break
				case 'equipment':
					if (!this.form.lineId) { this.showToast('请先选择产线'); return }
					this.pickerTitle = '选择设备'
					const ws2 = this.workshops.find(w => w.id === this.form.workshopId)
					const ln = ws2 ? ws2.lines.find(l => l.id === this.form.lineId) : null
					this.pickerList = ln ? ln.equipments.map(e => ({ id: e.id, name: e.name, desc: e.code })) : []
					break
				case 'faultType':
					this.pickerTitle = '选择故障类型'
					this.pickerList = this.faultTypes.map(f => ({ id: f.id, name: f.name }))
					break
			}
			this.pickerVisible = true
		},
		onPickerSelect(item) {
			switch (this.pickerType) {
				case 'workshop':
					this.form.workshopId = item.id
					this.form.workshopName = item.name
					// 清空下级
					this.form.lineId = ''; this.form.lineName = ''
					this.form.equipId = ''; this.form.equipName = ''; this.form.equipCode = ''
					break
				case 'line':
					this.form.lineId = item.id
					this.form.lineName = item.name
					this.form.equipId = ''; this.form.equipName = ''; this.form.equipCode = ''
					break
				case 'equipment':
					this.form.equipId = item.id
					this.form.equipName = item.name
					this.form.equipCode = item.desc || ''
					break
				case 'faultType':
					this.form.faultTypeId = item.id
					this.form.faultTypeName = item.name
					break
			}
			this.pickerVisible = false
		},
		// ===== 照片 =====
		async addPhoto() {
			const ok = await requestCameraAndAlbum()
			if (!ok) return
			uni.chooseImage({
				count: 6 - this.form.photos.length,
				sourceType: ['album', 'camera'],
				success: (res) => {
					this.form.photos = this.form.photos.concat(res.tempFilePaths)
				}
			})
		},
		previewPhoto(idx) {
			uni.previewImage({ urls: this.form.photos, current: idx })
		},
		removePhoto(idx) {
			this.form.photos.splice(idx, 1)
		},
		// ===== 提交 =====
		onSubmit() {
			if (!this.form.workshopId) { this.showToast('请选择车间'); return }
			if (!this.form.lineId) { this.showToast('请选择产线'); return }
			if (!this.form.equipId) { this.showToast('请选择报修设备'); return }
			if (!this.form.faultTypeId) { this.showToast('请选择故障类型'); return }
			if (!this.form.faultDesc.trim()) { this.showToast('请描述故障现象'); return }

			const no = genRepairNo()
			this.showToast('报修提交成功 ' + no)
			setTimeout(() => {
				uni.navigateBack({ delta: 1 })
			}, 1500)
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
.page {
	min-height: 100vh;
	background: #f0f4f8;
}

/* ===== 导航栏 ===== */
.top-bar {
	background: linear-gradient(135deg, #3b7dff 0%, #2b6eff 40%, #5a93ff 100%);
	position: relative;
	z-index: 10;
}

.top-bar-inner {
	height: 88rpx;
	display: flex;
	align-items: center;
	justify-content: space-between;
	padding: 0 24rpx;
}

.back-btn {
	width: 72rpx;
	height: 72rpx;
	display: flex;
	align-items: center;
	justify-content: center;
}

.top-title {
	font-size: 34rpx;
	font-weight: 700;
	color: #ffffff;
}

/* ===== 滚动区域 ===== */
.scroll-area {
	padding: 0;
}

.content {
	padding: 24rpx 24rpx 0;
}

/* ===== 卡片 ===== */
.card {
	background: #ffffff;
	border-radius: 24rpx;
	padding: 28rpx 32rpx;
	margin-bottom: 20rpx;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	box-shadow: 0 4rpx 24rpx rgba(0, 0, 0, 0.04);
}

.card-title {
	font-size: 28rpx;
	font-weight: 700;
	color: #1a2233;
	display: block;
	margin-bottom: 20rpx;
}

/* ===== 字段行 ===== */
.field-row {
	display: flex;
	flex-direction: row;
	align-items: center;
	min-height: 72rpx;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.04);
	padding: 12rpx 0;
}

.field-row:last-child {
	border-bottom: none;
}

.field-label {
	font-size: 26rpx;
	color: #3d4a5c;
	width: 160rpx;
	flex-shrink: 0;
}

.field-label.req::before {
	content: '*';
	color: #e84d4d;
	margin-right: 4rpx;
}

.field-value {
	flex: 1;
	text-align: right;
	font-size: 26rpx;
	color: #1a2233;
}

.field-value.placeholder {
	color: #b0b8c8;
}

.field-arrow {
	font-size: 32rpx;
	color: #b0b8c8;
	margin-left: 8rpx;
}

.field-row-col {
	display: flex;
	flex-direction: column;
	padding: 16rpx 0;
}

/* 停机开关 */
.shutdown-switch {
	flex: 1;
	display: flex;
	flex-direction: row;
	justify-content: flex-end;
}

.shutdown-btn {
	padding: 8rpx 24rpx;
	border-radius: 32rpx;
	border: 2rpx solid #e2e6ed;
	margin-left: 16rpx;
}

.shutdown-btn.on {
	background: rgba(43, 110, 255, 0.08);
	border-color: rgba(43, 110, 255, 0.4);
}

.shutdown-btn.on.danger {
	background: rgba(232, 77, 77, 0.08);
	border-color: rgba(232, 77, 77, 0.4);
}

.shutdown-btn-text {
	font-size: 24rpx;
	color: #7a8599;
	font-weight: 500;
}

.shutdown-btn-text.on {
	color: #2b6eff;
	font-weight: 600;
}

.shutdown-btn-text.on.danger {
	color: #e84d4d;
}

/* 紧急程度 */
.urgency-row {
	flex: 1;
	display: flex;
	flex-direction: row;
	justify-content: flex-end;
}

.urgency-btn {
	padding: 8rpx 24rpx;
	border-radius: 32rpx;
	border: 2rpx solid #e2e6ed;
	margin-left: 16rpx;
}

.urgency-btn.on {
	border-width: 2rpx;
}

.urgency-text {
	font-size: 24rpx;
	color: #7a8599;
	font-weight: 500;
}

/* textarea */
.textarea-input {
	width: 100%;
	min-height: 160rpx;
	background: #f5f7fa;
	border-radius: 16rpx;
	padding: 20rpx 24rpx;
	font-size: 26rpx;
	color: #1a2233;
	margin-top: 12rpx;
}

.char-count {
	font-size: 22rpx;
	color: #b0b8c8;
	text-align: right;
	margin-top: 8rpx;
}

/* ===== 照片 ===== */
.photo-grid {
	display: flex;
	flex-direction: row;
	flex-wrap: wrap;
}

.photo-item {
	width: 160rpx;
	height: 160rpx;
	border-radius: 16rpx;
	margin: 0 16rpx 16rpx 0;
	position: relative;
	overflow: hidden;
}

.photo-img {
	width: 160rpx;
	height: 160rpx;
}

.photo-del {
	position: absolute;
	top: 0;
	right: 0;
	width: 40rpx;
	height: 40rpx;
	background: rgba(0, 0, 0, 0.5);
	border-radius: 0 12rpx 0 12rpx;
	display: flex;
	align-items: center;
	justify-content: center;
}

.photo-del-x {
	font-size: 26rpx;
	color: #ffffff;
	font-weight: 700;
}

.photo-add {
	width: 160rpx;
	height: 160rpx;
	border-radius: 16rpx;
	border: 2rpx dashed #c8cedb;
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
}

.photo-add-text {
	font-size: 20rpx;
	color: #b0b8c8;
	margin-top: 8rpx;
}

/* ===== 底部 ===== */
.bottom-bar {
	position: fixed;
	left: 0;
	right: 0;
	bottom: 0;
	height: 120rpx;
	background: #ffffff;
	padding: 16rpx 32rpx;
	border-top: 1rpx solid rgba(0, 0, 0, 0.06);
	display: flex;
	align-items: center;
	z-index: 100;
}

.submit-btn {
	flex: 1;
	height: 88rpx;
	border-radius: 44rpx;
	background: linear-gradient(135deg, #3b7dff, #2b6eff);
	display: flex;
	align-items: center;
	justify-content: center;
	box-shadow: 0 8rpx 32rpx rgba(43, 110, 255, 0.25);
}

.submit-btn-text {
	font-size: 30rpx;
	font-weight: 700;
	color: #ffffff;
}

/* ===== Picker 弹窗 ===== */
.mask {
	position: fixed;
	top: 0; left: 0; right: 0; bottom: 0;
	background: rgba(0, 0, 0, 0.45);
	display: flex;
	align-items: flex-end;
	z-index: 999;
}

.picker-popup {
	width: 100%;
	background: #ffffff;
	border-radius: 32rpx 32rpx 0 0;
	padding: 0 0 40rpx;
	max-height: 70vh;
}

.picker-header {
	display: flex;
	flex-direction: row;
	align-items: center;
	justify-content: space-between;
	padding: 32rpx 36rpx 20rpx;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.06);
}

.picker-title {
	font-size: 30rpx;
	font-weight: 700;
	color: #1a2233;
}

.picker-close {
	width: 56rpx;
	height: 56rpx;
	display: flex;
	align-items: center;
	justify-content: center;
}

.picker-close-x {
	font-size: 40rpx;
	color: #7a8599;
}

.picker-list {
	padding: 0 16rpx;
}

.picker-item {
	padding: 28rpx 24rpx;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.04);
	display: flex;
	flex-direction: row;
	align-items: center;
	justify-content: space-between;
}

.picker-item-name {
	font-size: 28rpx;
	color: #1a2233;
	font-weight: 500;
}

.picker-item-desc {
	font-size: 24rpx;
	color: #7a8599;
}

.picker-empty {
	padding: 60rpx 0;
	display: flex;
	align-items: center;
	justify-content: center;
}

.picker-empty-text {
	font-size: 26rpx;
	color: #b0b8c8;
}

/* ===== Toast ===== */
.toast {
	position: fixed;
	left: 50%;
	transform: translateX(-50%);
	background: rgba(0, 0, 0, 0.72);
	border-radius: 16rpx;
	padding: 16rpx 40rpx;
	z-index: 9999;
}

.toast-text {
	font-size: 26rpx;
	color: #ffffff;
}
</style>
