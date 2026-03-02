<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">
		<!-- 导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="icons.back" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">工单详情</text>
				<view style="width: 72rpx;"></view>
			</view>
		</view>

		<scroll-view scroll-y class="scroll-area" :style="{ height: scrollHeight + 'px' }">
			<view class="content">

				<!-- 状态卡片 -->
				<view class="status-card" :style="{ background: getStatusBg(order.status) }">
					<view class="status-left">
						<view class="status-badge" :style="{ background: getStatusColor(order.status) }">
							<text class="status-badge-text">{{ getStatusLabel(order.status) }}</text>
						</view>
						<text class="status-no">{{ order.id }}</text>
					</view>
					<view class="urgency-tag" :style="{ borderColor: order.urgencyColor + '60', background: order.urgencyColor + '12' }">
						<text class="urgency-tag-text" :style="{ color: order.urgencyColor }">{{ order.urgency }}</text>
					</view>
				</view>

				<!-- 设备信息 -->
				<view class="card">
					<view class="section-header">
						<SvgIcon :path="icons.monitor" :size="32" color="#2b6eff" :strokeWidth="1.8" />
						<text class="section-title">设备信息</text>
					</view>
					<view class="info-grid">
						<view class="info-cell">
							<text class="cell-label">设备名称</text>
							<text class="cell-value">{{ order.equipment }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">设备编号</text>
							<text class="cell-value">{{ order.equipCode }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">所属车间</text>
							<text class="cell-value">{{ order.workshop }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">所属产线</text>
							<text class="cell-value">{{ order.line }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">设备状态</text>
							<view class="shutdown-tag-detail" v-if="order.isShutdown">
								<SvgIcon :path="icons.powerOff" :size="24" color="#e84d4d" :strokeWidth="2" />
								<text class="shutdown-tag-text">已停机</text>
							</view>
							<text class="cell-value" style="color: #10b981;" v-else>运行中</text>
						</view>
					</view>
				</view>

				<!-- 故障信息 -->
				<view class="card">
					<view class="section-header">
						<SvgIcon :path="icons.alertTriangle" :size="32" color="#e6a817" :strokeWidth="1.8" />
						<text class="section-title">故障信息</text>
					</view>
					<view class="info-grid">
						<view class="info-cell">
							<text class="cell-label">故障类型</text>
							<text class="cell-value">{{ order.faultType }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">紧急程度</text>
							<text class="cell-value" :style="{ color: order.urgencyColor }">{{ order.urgency }}</text>
						</view>
					</view>
					<view class="desc-block">
						<text class="cell-label">故障描述</text>
						<text class="desc-text">{{ order.faultDesc }}</text>
					</view>
				</view>

				<!-- 报修信息 -->
				<view class="card">
					<view class="section-header">
						<SvgIcon :path="icons.user" :size="32" color="#8b5cf6" :strokeWidth="1.8" />
						<text class="section-title">报修信息</text>
					</view>
					<view class="info-grid">
						<view class="info-cell">
							<text class="cell-label">报修人</text>
							<text class="cell-value">{{ order.reporter }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">报修部门</text>
							<text class="cell-value">{{ order.reporterDept }}</text>
						</view>
						<view class="info-cell full">
							<text class="cell-label">报修时间</text>
							<text class="cell-value">{{ order.reportTime }}</text>
						</view>
					</view>
				</view>

				<!-- 审核信息 -->
				<view class="card" v-if="order.reviewer">
					<view class="section-header">
						<SvgIcon :path="icons.checkCircle" :size="32" :color="order.status === 'rejected' ? '#e84d4d' : '#10b981'" :strokeWidth="1.8" />
						<text class="section-title">审核信息</text>
					</view>
					<view class="info-grid">
						<view class="info-cell">
							<text class="cell-label">审核人</text>
							<text class="cell-value">{{ order.reviewer }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">审核时间</text>
							<text class="cell-value">{{ order.reviewTime }}</text>
						</view>
					</view>
					<view class="desc-block" v-if="order.reviewNote">
						<text class="cell-label">{{ order.status === 'rejected' ? '驳回原因' : '审核备注' }}</text>
						<text class="desc-text" :style="order.status === 'rejected' ? { color: '#e84d4d' } : {}">{{ order.reviewNote }}</text>
					</view>
				</view>

				<!-- 指派信息 -->
				<view class="card" v-if="order.assignee">
					<view class="section-header">
						<SvgIcon :path="icons.userCheck" :size="32" color="#06b6d4" :strokeWidth="1.8" />
						<text class="section-title">指派信息</text>
					</view>
					<view class="info-grid">
						<view class="info-cell">
							<text class="cell-label">维修人员</text>
							<text class="cell-value">{{ order.assignee }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">指派时间</text>
							<text class="cell-value">{{ order.assignTime }}</text>
						</view>
						<view class="info-cell" v-if="order.requireTime">
							<text class="cell-label">要求完成</text>
							<text class="cell-value">{{ order.requireTime }}</text>
						</view>
					</view>
					<view class="desc-block" v-if="order.assignNote">
						<text class="cell-label">指派备注</text>
						<text class="desc-text">{{ order.assignNote }}</text>
					</view>
				</view>

				<!-- 维修记录（处理中/已完成/已办结） -->
				<view class="card" v-if="showRepairSection">
					<view class="section-header">
						<SvgIcon :path="icons.wrench" :size="32" color="#f59e0b" :strokeWidth="1.8" />
						<text class="section-title">维修记录</text>
					</view>

					<!-- 可编辑模式（处理中） -->
					<template v-if="isEditable">
						<view class="field-row-col">
							<text class="edit-label req">故障原因</text>
							<textarea class="edit-textarea" v-model="repairForm.cause"
								placeholder="请分析故障原因..."
								placeholder-style="color:#b0b8c8" :maxlength="300" />
						</view>
						<view class="field-row-col">
							<text class="edit-label req">维修措施</text>
							<textarea class="edit-textarea" v-model="repairForm.action"
								placeholder="请描述维修措施..."
								placeholder-style="color:#b0b8c8" :maxlength="300" />
						</view>
						<view class="field-row-col">
							<text class="edit-label req">维修结果</text>
							<view class="result-row">
								<view class="result-btn" :class="{ on: repairForm.result === r.name }"
									v-for="r in repairResults" :key="r.id" @tap="repairForm.result = r.name">
									<text class="result-text" :class="{ on: repairForm.result === r.name }">{{ r.name }}</text>
								</view>
							</view>
						</view>
						<!-- 维修照片 -->
						<view class="field-row-col">
							<text class="edit-label">维修照片</text>
							<view class="photo-grid">
								<view class="photo-item" v-for="(p, i) in repairForm.photos" :key="i">
									<image class="photo-img" :src="p" mode="aspectFill" @tap="previewRepairPhoto(i)" />
									<view class="photo-del" @tap.stop="repairForm.photos.splice(i, 1)">
										<text class="photo-del-x">×</text>
									</view>
								</view>
								<view class="photo-add" v-if="repairForm.photos.length < 9" @tap="addRepairPhoto">
									<SvgIcon :path="icons.camera" :size="40" color="#b0b8c8" :strokeWidth="1.6" />
									<text class="photo-add-text">添加</text>
								</view>
							</view>
						</view>
					</template>

					<!-- 只读模式 -->
					<template v-else>
						<view class="info-grid" v-if="order.repairCause">
							<view class="info-cell full" v-if="order.repairCause">
								<text class="cell-label">故障原因</text>
								<text class="cell-value">{{ order.repairCause }}</text>
							</view>
							<view class="info-cell full" v-if="order.repairAction">
								<text class="cell-label">维修措施</text>
								<text class="cell-value">{{ order.repairAction }}</text>
							</view>
							<view class="info-cell" v-if="order.repairResult">
								<text class="cell-label">维修结果</text>
								<text class="cell-value" :style="{ color: order.repairResult === '已修复' ? '#10b981' : '#e6a817' }">{{ order.repairResult }}</text>
							</view>
							<view class="info-cell" v-if="order.repairDuration">
								<text class="cell-label">维修耗时</text>
								<text class="cell-value">{{ order.repairDuration }}</text>
							</view>
						</view>
						<view class="desc-block" v-if="order.repairCause">
							<text class="cell-label">维修时间</text>
							<text class="desc-text">{{ order.repairTime }}</text>
						</view>
					</template>
				</view>

				<!-- 办结信息 -->
				<view class="card" v-if="order.status === 'closed' && order.closeTime">
					<view class="section-header">
						<SvgIcon :path="icons.archive" :size="32" color="#7a8599" :strokeWidth="1.8" />
						<text class="section-title">办结信息</text>
					</view>
					<view class="info-grid">
						<view class="info-cell full">
							<text class="cell-label">办结时间</text>
							<text class="cell-value">{{ order.closeTime }}</text>
						</view>
					</view>
				</view>

				<!-- 流程时间线 -->
				<view class="card">
					<view class="section-header">
						<SvgIcon :path="icons.clock" :size="32" color="#3d4a5c" :strokeWidth="1.8" />
						<text class="section-title">流程记录</text>
					</view>
					<view class="timeline">
						<view class="tl-item" v-for="(step, i) in timeline" :key="i">
							<view class="tl-dot" :style="{ background: step.color }"></view>
							<view class="tl-line" v-if="i < timeline.length - 1"></view>
							<view class="tl-content">
								<text class="tl-title">{{ step.title }}</text>
								<text class="tl-time">{{ step.time }}</text>
								<text class="tl-note" v-if="step.note">{{ step.note }}</text>
							</view>
						</view>
					</view>
				</view>

				<view style="height: 160rpx;"></view>
			</view>
		</scroll-view>

		<!-- 底部操作栏（处理中） -->
		<view class="bottom-bar" v-if="isEditable">
			<view class="submit-btn" @tap="onSubmitRepair">
				<text class="submit-btn-text">提交维修记录</text>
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
import { REPAIR_ORDERS, REPAIR_STATUS, REPAIR_RESULTS } from '@/data/repair.js'
import { requestCameraAndAlbum } from '@/utils/permission.js'
import { themeMixin } from '@/utils/theme.js'

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			scrollHeight: 600,
			orderId: '',
			order: {},
			repairResults: REPAIR_RESULTS,
			repairForm: {
				cause: '',
				action: '',
				result: '',
				photos: [],
			},
			toastText: '',
			toastTimer: null,
			icons: {
				back: '<polyline points="15 18 9 12 15 6"/>',
				monitor: '<rect x="2" y="3" width="20" height="14" rx="2"/><path d="M8 21h8m-4-4v4"/>',
				alertTriangle: '<path d="M10.29 3.86L1.82 18a2 2 0 001.71 3h16.94a2 2 0 001.71-3L13.71 3.86a2 2 0 00-3.42 0z"/><line x1="12" y1="9" x2="12" y2="13"/><line x1="12" y1="17" x2="12.01" y2="17"/>',
				user: '<path d="M20 21v-2a4 4 0 00-4-4H8a4 4 0 00-4 4v2"/><circle cx="12" cy="7" r="4"/>',
				checkCircle: '<path d="M22 11.08V12a10 10 0 11-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/>',
				userCheck: '<path d="M16 21v-2a4 4 0 00-4-4H5a4 4 0 00-4 4v2"/><circle cx="8.5" cy="7" r="4"/><polyline points="17 11 19 13 23 9"/>',
				wrench: '<path d="M14.7 6.3a1 1 0 000 1.4l1.6 1.6a1 1 0 001.4 0l3.77-3.77a6 6 0 01-7.94 7.94l-6.91 6.91a2.12 2.12 0 01-3-3l6.91-6.91a6 6 0 017.94-7.94l-3.76 3.76z"/>',
				archive: '<polyline points="21 8 21 21 3 21 3 8"/><rect x="1" y="3" width="22" height="5"/><line x1="10" y1="12" x2="14" y2="12"/>',
				clock: '<circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>',
				camera: '<path d="M23 19a2 2 0 01-2 2H3a2 2 0 01-2-2V8a2 2 0 012-2h4l2-3h6l2 3h4a2 2 0 012 2z"/><circle cx="12" cy="13" r="4"/>',
				powerOff: '<path d="M18.36 6.64a9 9 0 11-12.73 0"/><line x1="12" y1="2" x2="12" y2="12"/>',
			}
		}
	},
	computed: {
		showRepairSection() {
			return ['accepted', 'completed', 'closed'].includes(this.order.status)
		},
		isEditable() {
			return this.order.status === 'accepted'
		},
		timeline() {
			const steps = []
			const o = this.order
			if (o.reportTime) {
				steps.push({ title: '设备报修', time: o.reportTime, note: o.reporter + ' 提交报修', color: '#2b6eff' })
			}
			if (o.reviewTime) {
				const isReject = o.status === 'rejected'
				steps.push({ title: isReject ? '审核驳回' : '审核通过', time: o.reviewTime, note: o.reviewer + (isReject ? ' 驳回：' + (o.reviewNote || '') : ' 审核通过'), color: isReject ? '#e84d4d' : '#10b981' })
			}
			if (o.assignTime) {
				steps.push({ title: '工单指派', time: o.assignTime, note: '指派给 ' + o.assignee, color: '#8b5cf6' })
			}
			if (o.status === 'accepted' || o.status === 'completed' || o.status === 'closed') {
				steps.push({ title: '开始维修', time: o.repairTime || '-', note: o.assignee + ' 接单处理', color: '#06b6d4' })
			}
			if (o.status === 'completed' || o.status === 'closed') {
				steps.push({ title: '维修完成', time: o.repairTime || '-', note: '维修结果：' + (o.repairResult || '-'), color: '#10b981' })
			}
			if (o.status === 'closed') {
				steps.push({ title: '工单办结', time: o.closeTime || '-', note: '', color: '#7a8599' })
			}
			return steps
		}
	},
	onLoad(opts) {
		this.orderId = opts.id || ''
		this.loadOrder()

		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		const topH = this.statusBarHeight + 44
		const bottomH = this.isEditable ? 120 : 0
		this.scrollHeight = sys.windowHeight - topH - bottomH
	},
	methods: {
		loadOrder() {
			const o = REPAIR_ORDERS.find(x => x.id === this.orderId)
			if (o) {
				this.order = JSON.parse(JSON.stringify(o))
				// 处理中时预填
				if (this.order.status === 'accepted') {
					this.repairForm.cause = this.order.repairCause || ''
					this.repairForm.action = this.order.repairAction || ''
					this.repairForm.result = this.order.repairResult || ''
				}
			}
		},
		getStatusLabel(s) { return REPAIR_STATUS[s] ? REPAIR_STATUS[s].label : s },
		getStatusColor(s) { return REPAIR_STATUS[s] ? REPAIR_STATUS[s].color : '#7a8599' },
		getStatusBg(s) { return REPAIR_STATUS[s] ? REPAIR_STATUS[s].bg : 'rgba(0,0,0,0.04)' },
		// 维修照片
		async addRepairPhoto() {
			const ok = await requestCameraAndAlbum()
			if (!ok) return
			uni.chooseImage({
				count: 9 - this.repairForm.photos.length,
				sourceType: ['album', 'camera'],
				success: (res) => {
					this.repairForm.photos = this.repairForm.photos.concat(res.tempFilePaths)
				}
			})
		},
		previewRepairPhoto(idx) {
			uni.previewImage({ urls: this.repairForm.photos, current: idx })
		},
		// 提交维修
		onSubmitRepair() {
			if (!this.repairForm.cause.trim()) { this.showToast('请填写故障原因'); return }
			if (!this.repairForm.action.trim()) { this.showToast('请填写维修措施'); return }
			if (!this.repairForm.result) { this.showToast('请选择维修结果'); return }

			// 更新源数据（模拟）
			const src = REPAIR_ORDERS.find(x => x.id === this.orderId)
			if (src) {
				src.repairCause = this.repairForm.cause
				src.repairAction = this.repairForm.action
				src.repairResult = this.repairForm.result
				src.status = 'completed'
				const now = this.nowStr()
				src.repairTime = now
				// 粗略计算耗时
				src.repairDuration = '—'
			}

			this.showToast('维修记录已提交')
			setTimeout(() => {
				uni.navigateBack({ delta: 1 })
			}, 1500)
		},
		nowStr() {
			const d = new Date()
			const pad = n => String(n).padStart(2, '0')
			return d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate()) + ' ' + pad(d.getHours()) + ':' + pad(d.getMinutes())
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

/* ===== 内容 ===== */
.scroll-area {
	padding: 0;
}

.content {
	padding: 24rpx 24rpx 0;
}

/* ===== 状态卡 ===== */
.status-card {
	display: flex;
	flex-direction: row;
	align-items: center;
	justify-content: space-between;
	padding: 28rpx 32rpx;
	border-radius: 24rpx;
	margin-bottom: 20rpx;
}

.status-left {
	display: flex;
	flex-direction: row;
	align-items: center;
}

.status-badge {
	padding: 8rpx 24rpx;
	border-radius: 32rpx;
}

.status-badge-text {
	font-size: 26rpx;
	font-weight: 700;
	color: #ffffff;
}

.status-no {
	font-size: 24rpx;
	color: #3d4a5c;
	margin-left: 16rpx;
	font-weight: 500;
}

.urgency-tag {
	padding: 6rpx 20rpx;
	border-radius: 32rpx;
	border: 2rpx solid;
}

.urgency-tag-text {
	font-size: 22rpx;
	font-weight: 600;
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

.section-header {
	display: flex;
	flex-direction: row;
	align-items: center;
	margin-bottom: 24rpx;
}

.section-title {
	font-size: 28rpx;
	font-weight: 700;
	color: #1a2233;
	margin-left: 12rpx;
}

/* ===== 信息网格 ===== */
.info-grid {
	display: flex;
	flex-direction: row;
	flex-wrap: wrap;
}

.info-cell {
	width: 50%;
	margin-bottom: 20rpx;
}

.info-cell.full {
	width: 100%;
}

.cell-label {
	font-size: 22rpx;
	color: #7a8599;
	display: block;
	margin-bottom: 6rpx;
}

.cell-value {
	font-size: 26rpx;
	color: #1a2233;
	font-weight: 500;
	display: block;
}

/* 停机状态标签 */
.shutdown-tag-detail {
	display: flex;
	flex-direction: row;
	align-items: center;
}

.shutdown-tag-text {
	font-size: 26rpx;
	color: #e84d4d;
	font-weight: 600;
	margin-left: 6rpx;
}

.desc-block {
	padding-top: 16rpx;
	border-top: 1rpx solid rgba(0, 0, 0, 0.04);
	margin-top: 4rpx;
}

.desc-text {
	font-size: 26rpx;
	color: #3d4a5c;
	line-height: 1.6;
	margin-top: 8rpx;
	display: block;
}

/* ===== 可编辑维修记录 ===== */
.field-row-col {
	display: flex;
	flex-direction: column;
	margin-bottom: 24rpx;
}

.edit-label {
	font-size: 26rpx;
	color: #3d4a5c;
	font-weight: 600;
	margin-bottom: 12rpx;
}

.edit-label.req::before {
	content: '*';
	color: #e84d4d;
	margin-right: 4rpx;
}

.edit-textarea {
	width: 100%;
	min-height: 140rpx;
	background: #f5f7fa;
	border-radius: 16rpx;
	padding: 20rpx 24rpx;
	font-size: 26rpx;
	color: #1a2233;
}

.result-row {
	display: flex;
	flex-direction: row;
	flex-wrap: wrap;
}

.result-btn {
	padding: 10rpx 28rpx;
	border-radius: 32rpx;
	border: 2rpx solid #e2e6ed;
	margin-right: 16rpx;
	margin-bottom: 12rpx;
}

.result-btn.on {
	background: rgba(43, 110, 255, 0.08);
	border-color: rgba(43, 110, 255, 0.4);
}

.result-text {
	font-size: 24rpx;
	color: #7a8599;
}

.result-text.on {
	color: #2b6eff;
	font-weight: 600;
}

/* ===== 照片 ===== */
.photo-grid {
	display: flex;
	flex-direction: row;
	flex-wrap: wrap;
	margin-top: 8rpx;
}

.photo-item {
	width: 140rpx;
	height: 140rpx;
	border-radius: 14rpx;
	margin: 0 12rpx 12rpx 0;
	position: relative;
	overflow: hidden;
}

.photo-img {
	width: 140rpx;
	height: 140rpx;
}

.photo-del {
	position: absolute;
	top: 0;
	right: 0;
	width: 36rpx;
	height: 36rpx;
	background: rgba(0, 0, 0, 0.5);
	border-radius: 0 10rpx 0 10rpx;
	display: flex;
	align-items: center;
	justify-content: center;
}

.photo-del-x {
	font-size: 24rpx;
	color: #ffffff;
	font-weight: 700;
}

.photo-add {
	width: 140rpx;
	height: 140rpx;
	border-radius: 14rpx;
	border: 2rpx dashed #c8cedb;
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
}

.photo-add-text {
	font-size: 20rpx;
	color: #b0b8c8;
	margin-top: 6rpx;
}

/* ===== 流程时间线 ===== */
.timeline {
	padding-left: 8rpx;
}

.tl-item {
	display: flex;
	flex-direction: row;
	position: relative;
	padding-bottom: 28rpx;
}

.tl-item:last-child {
	padding-bottom: 0;
}

.tl-dot {
	width: 20rpx;
	height: 20rpx;
	border-radius: 10rpx;
	flex-shrink: 0;
	margin-top: 6rpx;
	z-index: 2;
}

.tl-line {
	position: absolute;
	left: 9rpx;
	top: 26rpx;
	bottom: 0;
	width: 2rpx;
	background: #e2e6ed;
	z-index: 1;
}

.tl-content {
	flex: 1;
	margin-left: 20rpx;
}

.tl-title {
	font-size: 26rpx;
	font-weight: 600;
	color: #1a2233;
	display: block;
}

.tl-time {
	font-size: 22rpx;
	color: #7a8599;
	margin-top: 4rpx;
	display: block;
}

.tl-note {
	font-size: 22rpx;
	color: #3d4a5c;
	margin-top: 4rpx;
	display: block;
}

/* ===== 底部操作 ===== */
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
