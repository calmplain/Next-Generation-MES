<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">
		<!-- 导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="backIcon" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">计划任务</text>
				<view style="width: 72rpx;"></view>
			</view>
		</view>

		<!-- Tab 栏 -->
		<view class="tab-bar">
			<scroll-view scroll-x class="tab-scroll">
				<view class="tab-inner">
					<view class="tab-item" :class="{ active: activeTab === tab.key }"
						v-for="tab in tabs" :key="tab.key" @tap="switchTab(tab.key)">
						<text class="tab-text" :class="{ active: activeTab === tab.key }">{{ tab.label }}</text>
						<view class="tab-badge" v-if="getCount(tab.key) > 0 && tab.key !== 'archived'">
							<text class="tab-badge-num">{{ getCount(tab.key) }}</text>
						</view>
					</view>
				</view>
			</scroll-view>
		</view>

		<!-- 任务列表 -->
		<scroll-view scroll-y class="list-area" :style="{ height: listHeight + 'px' }">
			<!-- 空状态 -->
			<view class="empty" v-if="filteredTasks.length === 0">
				<text class="empty-icon">📋</text>
				<text class="empty-text">暂无{{ currentTabLabel }}的任务</text>
			</view>

			<!-- 任务卡片 -->
			<view class="task-card" v-for="task in filteredTasks" :key="task.id" @tap="openTask(task)">
				<view class="card-top">
					<view class="card-equip">
						<text class="equip-name">{{ task.equipment }}</text>
						<text class="equip-line">{{ task.line }}</text>
					</view>
					<view class="card-status" :style="{ background: getStatusBg(task.status), color: getStatusColor(task.status) }">
						<text class="status-text" :style="{ color: getStatusColor(task.status) }">{{ getStatusLabel(task.status) }}</text>
					</view>
				</view>

				<text class="card-plan">{{ task.planName }}</text>

				<view class="card-info-row">
					<view class="card-info">
						<text class="info-label">类型</text>
						<text class="info-value">{{ task.maintType }}</text>
					</view>
					<view class="card-info">
						<text class="info-label">周期</text>
						<text class="info-value">{{ task.period }}</text>
					</view>
					<view class="card-info">
						<text class="info-label">负责人</text>
						<text class="info-value">{{ task.assignee }}</text>
					</view>
				</view>

				<view class="card-bottom">
					<text class="card-deadline" v-if="task.status === 'pending'">截止：{{ task.deadline }}</text>
					<text class="card-deadline" v-else-if="task.status === 'processing'">开始：{{ task.startTime }}</text>
					<text class="card-deadline" v-else-if="task.endTime">完成：{{ task.endTime }}</text>
					<text class="card-id">{{ task.id }}</text>
				</view>

				<!-- 审核信息 -->
				<view class="card-review" v-if="task.status === 'archived' && task.reviewResult">
					<text class="review-label">审核结果：</text>
					<text class="review-pass" v-if="task.reviewResult === 'pass'">✓ 通过</text>
					<text class="review-fail" v-else>✗ 驳回</text>
					<text class="review-by">（{{ task.reviewer }}）</text>
				</view>
			</view>

			<view style="height: 40rpx;"></view>
		</scroll-view>
	</view>
</template>

<script>
import SvgIcon from '@/components/SvgIcon.vue'
import { TASK_LIST, STATUS_MAP, TABS } from '@/data/maintenance.js'
import { themeMixin } from '@/utils/theme.js'

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			listHeight: 600,
			activeTab: 'pending',
			tasks: JSON.parse(JSON.stringify(TASK_LIST)),
			tabs: TABS,
			backIcon: '<polyline points="15 18 9 12 15 6"/>',
		}
	},
	computed: {
		filteredTasks() {
			return this.tasks.filter(t => {
				if (this.activeTab === 'archived') return t.status === 'archived'
				return t.status === this.activeTab
			})
		},
		currentTabLabel() {
			const t = this.tabs.find(t => t.key === this.activeTab)
			return t ? t.label : ''
		},
	},
	onLoad() {
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		const topH = this.statusBarHeight + 44
		const tabH = 44
		this.listHeight = sys.windowHeight - topH - tabH
	},
	methods: {
		switchTab(key) {
			this.activeTab = key
		},
		getCount(key) {
			if (key === 'archived') return 0
			return this.tasks.filter(t => t.status === key).length
		},
		getStatusLabel(s) { return STATUS_MAP[s] ? STATUS_MAP[s].label : s },
		getStatusColor(s) { return STATUS_MAP[s] ? STATUS_MAP[s].color : '#7a8599' },
		getStatusBg(s) { return STATUS_MAP[s] ? STATUS_MAP[s].bg : 'rgba(0,0,0,0.04)' },
		openTask(task) {
			// 将任务 ID 传到详情页
			uni.navigateTo({
				url: '/pages/maintenance/task-detail?id=' + task.id
			})
		},
		goBack() {
			uni.navigateBack({ delta: 1, fail: () => { uni.redirectTo({ url: '/pages/home/home' }) } })
		},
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
	padding: 0 16rpx;
}

.tab-item {
	display: flex;
	flex-direction: row;
	align-items: center;
	padding: 24rpx 24rpx;
	position: relative;
	flex-shrink: 0;
}

.tab-item.active::after {
	content: '';
	position: absolute;
	bottom: 0;
	left: 24rpx;
	right: 24rpx;
	height: 6rpx;
	border-radius: 6rpx;
	background: #2b6eff;
}

.tab-text {
	font-size: 28rpx;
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
	margin-left: 8rpx;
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

.empty-icon {
	font-size: 80rpx;
	margin-bottom: 24rpx;
}

.empty-text {
	font-size: 28rpx;
	color: #7a8599;
}

/* ===== 任务卡片 ===== */
.task-card {
	background: #ffffff;
	border-radius: 28rpx;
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
	margin-bottom: 16rpx;
}

.card-equip {}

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

.card-plan {
	font-size: 26rpx;
	color: #1a2233;
	font-weight: 500;
	margin-bottom: 20rpx;
	display: block;
}

.card-info-row {
	display: flex;
	flex-direction: row;
	margin-bottom: 20rpx;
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

.card-deadline {
	font-size: 22rpx;
	color: #7a8599;
}

.card-id {
	font-size: 20rpx;
	color: #b0b8c8;
}

.card-review {
	display: flex;
	flex-direction: row;
	align-items: center;
	margin-top: 16rpx;
	padding-top: 16rpx;
	border-top: 1rpx solid rgba(0, 0, 0, 0.04);
}

.review-label {
	font-size: 22rpx;
	color: #7a8599;
}

.review-pass {
	font-size: 22rpx;
	color: #10b981;
	font-weight: 600;
}

.review-fail {
	font-size: 22rpx;
	color: #e84d4d;
	font-weight: 600;
}

.review-by {
	font-size: 22rpx;
	color: #7a8599;
}
</style>
