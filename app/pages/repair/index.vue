<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">
		<!-- 导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="icons.back" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">{{ manageMode ? '工单管理' : '设备维修' }}</text>
				<!-- 右上角：工单管理入口 / 返回 -->
				<view class="top-right-btn" @tap="toggleManage">
					<SvgIcon :path="manageMode ? icons.close : icons.clipboard" :size="28" color="#ffffff" :strokeWidth="2" />
					<text class="top-right-text">{{ manageMode ? '返回' : '管理' }}</text>
				</view>
			</view>
		</view>

		<!-- Tab 栏（非管理模式） -->
		<view class="tab-bar" v-if="!manageMode">
			<scroll-view scroll-x class="tab-scroll">
				<view class="tab-inner">
					<view class="tab-item" :class="{ active: activeTab === tab.key }"
						v-for="tab in tabs" :key="tab.key" @tap="switchTab(tab.key)">
						<text class="tab-text" :class="{ active: activeTab === tab.key }">{{ tab.label }}</text>
						<view class="tab-badge" v-if="getCount(tab.key) > 0">
							<text class="tab-badge-num">{{ getCount(tab.key) }}</text>
						</view>
					</view>
				</view>
			</scroll-view>
		</view>

		<!-- 工单管理子Tab栏 -->
		<view class="tab-bar" v-if="manageMode">
			<scroll-view scroll-x class="tab-scroll">
				<view class="tab-inner">
					<view class="tab-item" :class="{ active: manageSubTab === mt.key }"
						v-for="mt in manageTabs" :key="mt.key" @tap="manageSubTab = mt.key">
						<text class="tab-text" :class="{ active: manageSubTab === mt.key }">{{ mt.label }}</text>
						<view class="tab-badge" v-if="getManageCount(mt.key) > 0">
							<text class="tab-badge-num">{{ getManageCount(mt.key) }}</text>
						</view>
					</view>
				</view>
			</scroll-view>
		</view>

		<!-- 列表区域 -->
		<scroll-view scroll-y class="list-area" :style="{ height: listHeight + 'px' }">
			<!-- 空状态 -->
			<view class="empty" v-if="displayOrders.length === 0">
				<SvgIcon :path="icons.inbox" :size="96" color="#c8cedb" :strokeWidth="1.2" />
				<text class="empty-text">暂无{{ manageMode ? '相关' : currentTabLabel }}记录</text>
			</view>

			<!-- 工单卡片 -->
			<view class="order-card" v-for="order in displayOrders" :key="order.id" @tap="openDetail(order)">
				<!-- 卡片头：设备 + 状态 -->
				<view class="card-top">
					<view class="card-equip">
						<text class="equip-name">{{ order.equipment }}</text>
						<text class="equip-line">{{ order.workshop }} · {{ order.line }}</text>
					</view>
					<view class="card-status" :style="{ background: getStatusBg(order.status), color: getStatusColor(order.status) }">
						<text class="status-text" :style="{ color: getStatusColor(order.status) }">{{ getStatusLabel(order.status) }}</text>
					</view>
				</view>

				<!-- 故障描述 -->
				<text class="card-desc">{{ order.faultDesc }}</text>

				<!-- 停机标识 -->
				<view class="shutdown-tag" v-if="order.isShutdown">
					<SvgIcon :path="icons.powerOff" :size="24" color="#e84d4d" :strokeWidth="2" />
					<text class="shutdown-text">设备已停机</text>
				</view>

				<!-- 信息行 -->
				<view class="card-info-row">
					<view class="card-info">
						<text class="info-label">故障类型</text>
						<text class="info-value">{{ order.faultType }}</text>
					</view>
					<view class="card-info">
						<text class="info-label">紧急程度</text>
						<text class="info-value" :style="{ color: order.urgencyColor }">{{ order.urgency }}</text>
					</view>
					<view class="card-info">
						<text class="info-label">{{ getAssignLabel(order) }}</text>
						<text class="info-value">{{ getAssignValue(order) }}</text>
					</view>
				</view>

				<!-- 底部：时间 + 单号 -->
				<view class="card-bottom">
					<text class="card-time">{{ getTimeDisplay(order) }}</text>
					<text class="card-id">{{ order.id }}</text>
				</view>

				<!-- 驳回原因 -->
				<view class="card-reject" v-if="order.status === 'rejected' && order.reviewNote">
					<SvgIcon :path="icons.alertCircle" :size="28" color="#e84d4d" :strokeWidth="2" />
					<text class="reject-text">{{ order.reviewNote }}</text>
				</view>

				<!-- 操作按钮 -->
				<view class="card-actions" v-if="showActions(order)">
					<!-- 工单管理：待审核 -->
					<template v-if="manageMode && order.status === 'pending_review'">
						<view class="act-btn reject" @tap.stop="rejectOrder(order)">
							<text class="act-btn-text reject">驳回</text>
						</view>
						<view class="act-btn approve" @tap.stop="approveOrder(order)">
							<text class="act-btn-text approve">审核通过</text>
						</view>
					</template>
					<!-- 工单管理：待指派 -->
					<template v-if="manageMode && order.status === 'approved'">
						<view class="act-btn assign" @tap.stop="openAssign(order)">
							<SvgIcon :path="icons.userPlus" :size="28" color="#ffffff" :strokeWidth="2" />
							<text class="act-btn-text assign">指派</text>
						</view>
					</template>
					<!-- 工单管理：已完成→确认办结 -->
					<template v-if="manageMode && order.status === 'completed'">
						<view class="act-btn close" @tap.stop="closeOrder(order)">
							<text class="act-btn-text close">确认办结</text>
						</view>
					</template>
					<!-- 待办报修：接单 -->
					<template v-if="!manageMode && activeTab === 'todo' && order.status === 'assigned'">
						<view class="act-btn accept" @tap.stop="acceptOrder(order)">
							<text class="act-btn-text accept">接单处理</text>
						</view>
					</template>
					<!-- 报修任务：去执行 -->
					<template v-if="!manageMode && activeTab === 'task' && order.status === 'accepted'">
						<view class="act-btn execute" @tap.stop="openDetail(order)">
							<text class="act-btn-text execute">执行维修</text>
						</view>
					</template>
				</view>
			</view>

			<view style="height: 120rpx;"></view>
		</scroll-view>

		<!-- 报修按钮（设备报修 Tab） -->
		<view class="fab" v-if="!manageMode && activeTab === 'report'" @tap="goSubmit">
			<SvgIcon :path="icons.plus" :size="44" color="#ffffff" :strokeWidth="2.5" />
		</view>

		<!-- 指派弹窗（多选） -->
		<view class="mask" v-if="assignVisible" @tap="assignVisible = false">
			<view class="assign-popup" @tap.stop>
				<text class="popup-title">指派维修工（可多选）</text>
				<view class="worker-list">
					<view class="worker-item" :class="{ selected: assignWorkerIds.includes(w.id) }"
						v-for="w in workers" :key="w.id" @tap="toggleWorker(w.id)">
						<view class="worker-info">
							<text class="worker-name">{{ w.name }}</text>
							<text class="worker-skill">{{ w.dept }} · {{ w.skill }}</text>
						</view>
						<view class="check-box" :class="{ on: assignWorkerIds.includes(w.id) }">
							<SvgIcon v-if="assignWorkerIds.includes(w.id)" :path="icons.check" :size="24" color="#ffffff" :strokeWidth="3" />
						</view>
					</view>
				</view>
				<!-- 已选标签 -->
				<view class="selected-tags" v-if="assignWorkerIds.length > 0">
					<view class="sel-tag" v-for="wid in assignWorkerIds" :key="wid">
						<text class="sel-tag-text">{{ getWorkerName(wid) }}</text>
						<text class="sel-tag-x" @tap="toggleWorker(wid)">×</text>
					</view>
				</view>
				<view class="field-row-col" style="margin-top: 16rpx;">
					<text class="popup-sub">要求完成时间</text>
					<input class="popup-input" v-model="assignRequireTime" placeholder="如 2026-02-15 18:00" placeholder-style="color:#b0b8c8" />
				</view>
				<view class="field-row-col" style="margin-top: 16rpx;">
					<text class="popup-sub">指派备注</text>
					<textarea class="popup-textarea" v-model="assignNote" placeholder="可选，填写维修注意事项" placeholder-style="color:#b0b8c8" :maxlength="200" />
				</view>
				<view class="popup-btns">
					<view class="popup-btn cancel" @tap="assignVisible = false">
						<text class="popup-btn-text cancel">取消</text>
					</view>
					<view class="popup-btn confirm" @tap="confirmAssign">
						<text class="popup-btn-text confirm">确认指派</text>
					</view>
				</view>
			</view>
		</view>

		<!-- 驳回弹窗 -->
		<view class="mask" v-if="rejectVisible" @tap="rejectVisible = false">
			<view class="assign-popup" @tap.stop>
				<text class="popup-title">驳回原因</text>
				<textarea class="popup-textarea big" v-model="rejectNote" placeholder="请填写驳回原因" placeholder-style="color:#b0b8c8" :maxlength="200" />
				<view class="popup-btns">
					<view class="popup-btn cancel" @tap="rejectVisible = false">
						<text class="popup-btn-text cancel">取消</text>
					</view>
					<view class="popup-btn confirm reject" @tap="confirmReject">
						<text class="popup-btn-text confirm">确认驳回</text>
					</view>
				</view>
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
import { REPAIR_ORDERS, REPAIR_STATUS, REPAIR_TABS, WORKERS } from '@/data/repair.js'
import { themeMixin } from '@/utils/theme.js'

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			listHeight: 600,
			activeTab: 'report',
			manageMode: false,
			manageSubTab: 'pending_review', // 工单管理子Tab
			manageTabs: [
				{ key: 'pending_review', label: '待审核' },
				{ key: 'approved', label: '待指派' },
				{ key: 'in_progress', label: '处理中' },
				{ key: 'completed', label: '待办结' },
			],
			orders: JSON.parse(JSON.stringify(REPAIR_ORDERS)),
			tabs: REPAIR_TABS,
			workers: WORKERS,
			// 指派弹窗（多选）
			assignVisible: false,
			assignOrderId: '',
			assignWorkerIds: [],
			assignRequireTime: '',
			assignNote: '',
			// 驳回弹窗
			rejectVisible: false,
			rejectOrderId: '',
			rejectNote: '',
			// Toast
			toastText: '',
			toastTimer: null,
			// Icons
			icons: {
				back: '<polyline points="15 18 9 12 15 6"/>',
				plus: '<line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/>',
				inbox: '<polyline points="22 12 16 12 14 15 10 15 8 12 2 12"/><path d="M5.45 5.11L2 12v6a2 2 0 002 2h16a2 2 0 002-2v-6l-3.45-6.89A2 2 0 0016.76 4H7.24a2 2 0 00-1.79 1.11z"/>',
				alertCircle: '<circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/>',
				userPlus: '<path d="M16 21v-2a4 4 0 00-4-4H5a4 4 0 00-4 4v2"/><circle cx="8.5" cy="7" r="4"/><line x1="20" y1="8" x2="20" y2="14"/><line x1="23" y1="11" x2="17" y2="11"/>',
				clipboard: '<path d="M16 4h2a2 2 0 012 2v14a2 2 0 01-2 2H6a2 2 0 01-2-2V6a2 2 0 012-2h2"/><rect x="8" y="2" width="8" height="4" rx="1"/>',
				close: '<line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/>',
				check: '<polyline points="20 6 9 17 4 12"/>',
				powerOff: '<path d="M18.36 6.64a9 9 0 11-12.73 0"/><line x1="12" y1="2" x2="12" y2="12"/>',
			}
		}
	},
	computed: {
		displayOrders() {
			if (this.manageMode) {
				return this.manageFilteredOrders
			}
			return this.filteredOrders
		},
		filteredOrders() {
			const tab = this.activeTab
			return this.orders.filter(o => {
				switch (tab) {
					case 'report':
						return ['pending_review', 'rejected', 'approved', 'assigned', 'accepted', 'completed'].includes(o.status)
					case 'todo':
						return o.status === 'assigned' && o.assignee
					case 'task':
						return o.status === 'accepted'
					case 'done':
						return o.status === 'completed'
					case 'closed':
						return o.status === 'closed'
				}
				return false
			}).sort(this.sortOrders)
		},
		manageFilteredOrders() {
			const sub = this.manageSubTab
			return this.orders.filter(o => {
				switch (sub) {
					case 'pending_review': return o.status === 'pending_review'
					case 'approved': return o.status === 'approved'
					case 'in_progress': return ['assigned', 'accepted'].includes(o.status)
					case 'completed': return o.status === 'completed'
				}
				return false
			}).sort(this.sortOrders)
		},
		currentTabLabel() {
			const t = this.tabs.find(t => t.key === this.activeTab)
			return t ? t.label : ''
		}
	},
	onLoad() {
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		const topH = this.statusBarHeight + 44
		const tabH = 44
		this.listHeight = sys.windowHeight - topH - tabH
	},
	methods: {
		sortOrders(a, b) {
			const urgencyOrder = { '紧急': 0, '一般': 1, '低优先': 2 }
			const ua = urgencyOrder[a.urgency] || 1
			const ub = urgencyOrder[b.urgency] || 1
			if (ua !== ub) return ua - ub
			return b.reportTime > a.reportTime ? 1 : -1
		},
		switchTab(key) {
			this.activeTab = key
		},
		toggleManage() {
			this.manageMode = !this.manageMode
			if (this.manageMode) {
				this.manageSubTab = 'pending_review'
			}
		},
		getCount(key) {
			return this.orders.filter(o => {
				switch (key) {
					case 'report': return ['pending_review', 'rejected', 'approved', 'assigned', 'accepted', 'completed'].includes(o.status)
					case 'todo': return o.status === 'assigned' && o.assignee
					case 'task': return o.status === 'accepted'
					case 'done': return o.status === 'completed'
					case 'closed': return o.status === 'closed'
				}
				return false
			}).length
		},
		getManageCount(key) {
			return this.orders.filter(o => {
				switch (key) {
					case 'pending_review': return o.status === 'pending_review'
					case 'approved': return o.status === 'approved'
					case 'in_progress': return ['assigned', 'accepted'].includes(o.status)
					case 'completed': return o.status === 'completed'
				}
				return false
			}).length
		},
		getStatusLabel(s) { return REPAIR_STATUS[s] ? REPAIR_STATUS[s].label : s },
		getStatusColor(s) { return REPAIR_STATUS[s] ? REPAIR_STATUS[s].color : '#7a8599' },
		getStatusBg(s) { return REPAIR_STATUS[s] ? REPAIR_STATUS[s].bg : 'rgba(0,0,0,0.04)' },
		getAssignLabel(order) {
			if (['accepted', 'completed', 'closed'].includes(order.status) && order.assignee) return '维修工'
			if (order.status === 'assigned' && order.assignee) return '指派给'
			return '报修人'
		},
		getAssignValue(order) {
			if (['accepted', 'completed', 'closed'].includes(order.status) && order.assignee) return order.assignee
			if (order.status === 'assigned' && order.assignee) return order.assignee
			return order.reporter
		},
		getTimeDisplay(order) {
			if (order.status === 'closed' && order.closeTime) return '办结：' + order.closeTime
			if (order.status === 'completed' && order.repairTime) return '完成：' + order.repairTime
			if (order.status === 'accepted' && order.repairTime) return '开始：' + order.repairTime
			if (order.status === 'assigned' && order.assignTime) return '指派：' + order.assignTime
			return '报修：' + order.reportTime
		},
		showActions(order) {
			if (this.manageMode) {
				return ['pending_review', 'approved', 'completed'].includes(order.status)
			}
			if (this.activeTab === 'todo') return order.status === 'assigned'
			if (this.activeTab === 'task') return order.status === 'accepted'
			return false
		},
		// ===== 工单管理操作 =====
		approveOrder(order) {
			order.status = 'approved'
			order.reviewer = '当前管理员'
			order.reviewTime = this.nowStr()
			this.showToast('审核通过，等待指派')
		},
		openAssign(order) {
			this.assignOrderId = order.id
			this.assignWorkerIds = []
			this.assignRequireTime = ''
			this.assignNote = ''
			this.assignVisible = true
		},
		toggleWorker(wid) {
			const idx = this.assignWorkerIds.indexOf(wid)
			if (idx >= 0) {
				this.assignWorkerIds.splice(idx, 1)
			} else {
				this.assignWorkerIds.push(wid)
			}
		},
		getWorkerName(wid) {
			const w = this.workers.find(x => x.id === wid)
			return w ? w.name : ''
		},
		confirmAssign() {
			if (this.assignWorkerIds.length === 0) { this.showToast('请至少选择一名维修工'); return }
			const order = this.orders.find(o => o.id === this.assignOrderId)
			if (!order) return
			const names = this.assignWorkerIds.map(id => this.getWorkerName(id)).join('、')
			order.status = 'assigned'
			order.assignee = names
			order.assignTime = this.nowStr()
			order.requireTime = this.assignRequireTime
			order.assignNote = this.assignNote
			this.assignVisible = false
			this.showToast('已指派给 ' + names)
		},
		acceptOrder(order) {
			order.status = 'accepted'
			order.repairTime = this.nowStr()
			this.showToast('已接单，开始维修')
		},
		closeOrder(order) {
			order.status = 'closed'
			order.closeTime = this.nowStr()
			this.showToast('已确认办结')
		},
		rejectOrder(order) {
			this.rejectOrderId = order.id
			this.rejectNote = ''
			this.rejectVisible = true
		},
		confirmReject() {
			if (!this.rejectNote.trim()) { this.showToast('请填写驳回原因'); return }
			const order = this.orders.find(o => o.id === this.rejectOrderId)
			if (!order) return
			order.status = 'rejected'
			order.reviewer = '当前管理员'
			order.reviewTime = this.nowStr()
			order.reviewNote = this.rejectNote
			this.rejectVisible = false
			this.showToast('已驳回')
		},
		openDetail(order) {
			uni.navigateTo({
				url: '/pages/repair/detail?id=' + order.id,
				fail: () => { this.showToast('页面跳转失败') }
			})
		},
		goSubmit() {
			uni.navigateTo({
				url: '/pages/repair/submit',
				fail: () => { this.showToast('页面跳转失败') }
			})
		},
		goBack() {
			if (this.manageMode) {
				this.manageMode = false
				return
			}
			uni.navigateBack({ delta: 1, fail: () => { uni.redirectTo({ url: '/pages/home/home' }) } })
		},
		nowStr() {
			const d = new Date()
			const pad = n => String(n).padStart(2, '0')
			return d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate()) + ' ' + pad(d.getHours()) + ':' + pad(d.getMinutes())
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

.top-right-btn {
	display: flex;
	flex-direction: row;
	align-items: center;
	padding: 8rpx 16rpx;
}

.top-right-text {
	font-size: 24rpx;
	color: #ffffff;
	margin-left: 6rpx;
	font-weight: 500;
}

/* ===== Tab 栏 ===== */
.tab-bar {
	background: #ffffff;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.06);
}

.tab-scroll {
	white-space: nowrap;
}

.tab-inner {
	display: flex;
	flex-direction: row;
	padding: 0 8rpx;
}

.tab-item {
	display: flex;
	flex-direction: row;
	align-items: center;
	padding: 24rpx 20rpx;
	position: relative;
	flex-shrink: 0;
}

.tab-item.active::after {
	content: '';
	position: absolute;
	bottom: 0;
	left: 20rpx;
	right: 20rpx;
	height: 6rpx;
	border-radius: 6rpx;
	background: #2b6eff;
}

.tab-text {
	font-size: 26rpx;
	color: #7a8599;
	font-weight: 500;
}

.tab-text.active {
	color: #2b6eff;
	font-weight: 700;
}

.tab-badge {
	min-width: 32rpx;
	height: 32rpx;
	border-radius: 16rpx;
	background: #e84d4d;
	display: flex;
	align-items: center;
	justify-content: center;
	padding: 0 8rpx;
	margin-left: 6rpx;
}

.tab-badge-num {
	font-size: 20rpx;
	color: #ffffff;
	font-weight: 700;
}

/* ===== 列表 ===== */
.list-area {
	padding: 24rpx 24rpx 0;
}

/* ===== 空状态 ===== */
.empty {
	display: flex;
	flex-direction: column;
	align-items: center;
	padding: 120rpx 0;
}

.empty-text {
	font-size: 28rpx;
	color: #7a8599;
	margin-top: 24rpx;
}

/* ===== 工单卡片 ===== */
.order-card {
	background: #ffffff;
	border-radius: 24rpx;
	padding: 28rpx 32rpx;
	margin-bottom: 20rpx;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	box-shadow: 0 4rpx 24rpx rgba(0, 0, 0, 0.04);
}

.card-top {
	display: flex;
	flex-direction: row;
	justify-content: space-between;
	align-items: flex-start;
	margin-bottom: 12rpx;
}

.equip-name {
	font-size: 30rpx;
	font-weight: 700;
	color: #1a2233;
	display: block;
}

.equip-line {
	font-size: 22rpx;
	color: #7a8599;
	margin-top: 4rpx;
	display: block;
}

.card-status {
	padding: 6rpx 20rpx;
	border-radius: 40rpx;
	flex-shrink: 0;
}

.status-text {
	font-size: 22rpx;
	font-weight: 600;
}

.card-desc {
	font-size: 26rpx;
	color: #3d4a5c;
	line-height: 1.5;
	margin-bottom: 12rpx;
	display: -webkit-box;
	-webkit-line-clamp: 2;
	-webkit-box-orient: vertical;
	overflow: hidden;
}

/* 停机标识 */
.shutdown-tag {
	display: flex;
	flex-direction: row;
	align-items: center;
	padding: 8rpx 16rpx;
	background: rgba(232, 77, 77, 0.06);
	border-radius: 8rpx;
	margin-bottom: 12rpx;
	align-self: flex-start;
}

.shutdown-text {
	font-size: 22rpx;
	color: #e84d4d;
	font-weight: 600;
	margin-left: 6rpx;
}

.card-info-row {
	display: flex;
	flex-direction: row;
	margin-bottom: 16rpx;
}

.card-info {
	flex: 1;
}

.info-label {
	font-size: 20rpx;
	color: #7a8599;
	display: block;
	margin-bottom: 4rpx;
}

.info-value {
	font-size: 24rpx;
	color: #1a2233;
	font-weight: 500;
	display: block;
}

.card-bottom {
	display: flex;
	flex-direction: row;
	justify-content: space-between;
	align-items: center;
	padding-top: 16rpx;
	border-top: 1rpx solid rgba(0, 0, 0, 0.04);
}

.card-time {
	font-size: 22rpx;
	color: #7a8599;
}

.card-id {
	font-size: 20rpx;
	color: #b0b8c8;
}

/* 驳回原因 */
.card-reject {
	display: flex;
	flex-direction: row;
	align-items: flex-start;
	padding: 16rpx 20rpx;
	margin-top: 16rpx;
	background: rgba(232, 77, 77, 0.06);
	border-radius: 12rpx;
}

.reject-text {
	font-size: 24rpx;
	color: #e84d4d;
	flex: 1;
	margin-left: 12rpx;
	line-height: 1.5;
}

/* 操作按钮 */
.card-actions {
	display: flex;
	flex-direction: row;
	justify-content: flex-end;
	margin-top: 20rpx;
	padding-top: 20rpx;
	border-top: 1rpx solid rgba(0, 0, 0, 0.04);
}

.act-btn {
	display: flex;
	flex-direction: row;
	align-items: center;
	justify-content: center;
	padding: 12rpx 32rpx;
	border-radius: 40rpx;
	margin-left: 16rpx;
}

.act-btn.approve { background: #10b981; }
.act-btn.reject { background: rgba(232, 77, 77, 0.08); border: 1rpx solid rgba(232, 77, 77, 0.3); }
.act-btn.assign { background: #2b6eff; }
.act-btn.accept { background: #06b6d4; }
.act-btn.execute { background: linear-gradient(135deg, #3b7dff, #2b6eff); }
.act-btn.close { background: #10b981; }

.act-btn-text {
	font-size: 24rpx;
	font-weight: 600;
}

.act-btn-text.approve { color: #ffffff; }
.act-btn-text.reject { color: #e84d4d; }
.act-btn-text.assign { color: #ffffff; margin-left: 8rpx; }
.act-btn-text.accept { color: #ffffff; }
.act-btn-text.execute { color: #ffffff; }
.act-btn-text.close { color: #ffffff; }

/* ===== FAB 报修按钮 ===== */
.fab {
	position: fixed;
	right: 40rpx;
	bottom: 60rpx;
	width: 104rpx;
	height: 104rpx;
	border-radius: 52rpx;
	background: linear-gradient(135deg, #3b7dff, #2b6eff);
	display: flex;
	align-items: center;
	justify-content: center;
	box-shadow: 0 8rpx 32rpx rgba(43, 110, 255, 0.35);
	z-index: 100;
}

/* ===== 弹窗 ===== */
.mask {
	position: fixed;
	top: 0; left: 0; right: 0; bottom: 0;
	background: rgba(0, 0, 0, 0.45);
	display: flex;
	align-items: center;
	justify-content: center;
	z-index: 999;
}

.assign-popup {
	width: 640rpx;
	background: #ffffff;
	border-radius: 28rpx;
	padding: 40rpx 36rpx 32rpx;
	max-height: 80vh;
	overflow-y: auto;
}

.popup-title {
	font-size: 32rpx;
	font-weight: 700;
	color: #1a2233;
	display: block;
	margin-bottom: 28rpx;
}

.popup-sub {
	font-size: 26rpx;
	color: #3d4a5c;
	font-weight: 600;
	display: block;
	margin-bottom: 12rpx;
}

.popup-input {
	height: 72rpx;
	background: #f5f7fa;
	border-radius: 16rpx;
	padding: 0 24rpx;
	font-size: 26rpx;
	color: #1a2233;
}

.popup-textarea {
	width: 100%;
	min-height: 120rpx;
	background: #f5f7fa;
	border-radius: 16rpx;
	padding: 20rpx 24rpx;
	font-size: 26rpx;
	color: #1a2233;
}

.popup-textarea.big {
	min-height: 180rpx;
}

/* 维修工列表（多选） */
.worker-list {
	margin-bottom: 8rpx;
}

.worker-item {
	display: flex;
	flex-direction: row;
	align-items: center;
	justify-content: space-between;
	padding: 20rpx 16rpx;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.04);
}

.worker-item.selected {
	background: rgba(43, 110, 255, 0.04);
	border-radius: 12rpx;
}

.worker-name {
	font-size: 28rpx;
	font-weight: 600;
	color: #1a2233;
	display: block;
}

.worker-skill {
	font-size: 22rpx;
	color: #7a8599;
	margin-top: 4rpx;
	display: block;
}

.check-box {
	width: 36rpx;
	height: 36rpx;
	border-radius: 8rpx;
	border: 3rpx solid #c8cedb;
	display: flex;
	align-items: center;
	justify-content: center;
}

.check-box.on {
	border-color: #2b6eff;
	background: #2b6eff;
}

/* 已选标签 */
.selected-tags {
	display: flex;
	flex-direction: row;
	flex-wrap: wrap;
	margin-top: 12rpx;
}

.sel-tag {
	display: flex;
	flex-direction: row;
	align-items: center;
	background: rgba(43, 110, 255, 0.08);
	border-radius: 24rpx;
	padding: 6rpx 16rpx;
	margin: 0 12rpx 8rpx 0;
}

.sel-tag-text {
	font-size: 24rpx;
	color: #2b6eff;
	font-weight: 500;
}

.sel-tag-x {
	font-size: 28rpx;
	color: #2b6eff;
	margin-left: 8rpx;
}

.popup-btns {
	display: flex;
	flex-direction: row;
	margin-top: 32rpx;
}

.popup-btn {
	flex: 1;
	height: 80rpx;
	border-radius: 40rpx;
	display: flex;
	align-items: center;
	justify-content: center;
	margin: 0 8rpx;
}

.popup-btn.cancel {
	background: #f5f7fa;
}

.popup-btn.confirm {
	background: #2b6eff;
}

.popup-btn.confirm.reject {
	background: #e84d4d;
}

.popup-btn-text {
	font-size: 28rpx;
	font-weight: 600;
}

.popup-btn-text.cancel { color: #7a8599; }
.popup-btn-text.confirm { color: #ffffff; }

.field-row-col {
	display: flex;
	flex-direction: column;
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
