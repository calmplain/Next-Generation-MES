<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">

		<!-- 蓝色渐变头部 -->
		<view class="header-bg">
			<view class="header-bubble b1"></view>
			<view class="header-bubble b2"></view>
			<view class="header-bubble b3"></view>
		</view>

		<!-- 状态栏占位 -->
		<view :style="{ height: statusBarHeight + 'px' }"></view>

		<!-- 内容区域 -->
		<scroll-view scroll-y class="content" :style="{ height: contentHeight + 'px' }">

			<!-- 问候 -->
			<view class="greeting">
				<text class="hi">{{ greetText }} 👋</text>
				<text class="hi-name">张工，欢迎回来</text>
			</view>

			<!-- 数据概览 2x2宫格 -->
			<view class="overview-grid">
				<view class="ov-row">
					<view class="ov-card" v-for="(card, i) in overviewCards.slice(0, 2)" :key="i">
						<view class="ov-glow" :style="{ background: card.glowColor }"></view>
						<text class="ov-label">{{ card.label }}</text>
						<view class="ov-val-row">
							<text class="ov-value">{{ card.value }}</text>
							<text class="ov-unit">{{ card.unit }}</text>
						</view>
						<text class="ov-trend" :class="card.trendType">{{ card.trend }}</text>
					</view>
				</view>
				<view class="ov-row">
					<view class="ov-card" v-for="(card, i) in overviewCards.slice(2, 4)" :key="i+2">
						<view class="ov-glow" :style="{ background: card.glowColor }"></view>
						<text class="ov-label">{{ card.label }}</text>
						<view class="ov-val-row">
							<text class="ov-value">{{ card.value }}</text>
							<text class="ov-unit">{{ card.unit }}</text>
						</view>
						<text class="ov-trend" :class="card.trendType">{{ card.trend }}</text>
					</view>
				</view>
			</view>

			<!-- 待办事项 -->
			<view class="section-header">
				<text class="sec-title">待办事项</text>
				<text class="sec-more" @tap="showToast('查看全部')">查看全部</text>
			</view>
			<view class="task-list">
				<view class="task-item" v-for="(task, i) in tasks" :key="i" @tap="showToast(task.name)">
					<view class="task-dot" :class="{ blink: task.urgent }" :style="{ background: task.dotColor }"></view>
					<view class="task-info">
						<text class="task-name">{{ task.name }}</text>
						<text class="task-meta">{{ task.meta }}</text>
					</view>
					<view class="task-tag" :class="task.tagClass">
						<text class="task-tag-text" :class="task.tagClass">{{ task.tag }}</text>
					</view>
				</view>
			</view>

			<!-- 产线状态 -->
			<view class="section-header">
				<text class="sec-title">产线状态</text>
			</view>
			<view class="line-chips">
				<view class="chip" :class="line.status" v-for="(line, i) in lines" :key="i">
					<text class="chip-text" :class="line.status">● {{ line.name }}</text>
				</view>
			</view>

			<!-- 底部留白 -->
			<view style="height: 100rpx;"></view>
		</scroll-view>

		<!-- 遮罩 -->
		<view class="mask" :class="{ show: sheetOpen }" @tap="closeSheet"></view>

		<!-- 底部Sheet -->
		<view class="sheet" :class="{ show: sheetOpen }">
			<view class="sheet-handle"><view class="handle-bar"></view></view>
			<!-- 头部: 根菜单 -->
			<view class="sheet-head" v-if="navStack.length === 0">
				<view class="sheet-title-wrap">
					<text class="sheet-title">功能中心</text>
				</view>
				<view class="sheet-badge">
					<text class="badge-text">{{ menuData.length }} 个模块</text>
				</view>
			</view>
			<!-- 头部: 子菜单 -->
			<view class="sheet-head" v-else>
				<view class="sheet-back" @tap="goBack">
					<SvgIcon :path="backIcon" :size="32" color="#1a2233" :strokeWidth="2" />
				</view>
				<view class="sheet-title-wrap">
					<text class="sheet-title">{{ currentTitle }}</text>
					<text v-if="navStack.length > 1" class="sheet-breadcrumb">{{ breadcrumb }}</text>
				</view>
				<view class="sheet-badge">
					<text class="badge-text">{{ currentItems.length }} 项</text>
				</view>
			</view>
			<!-- 内容 -->
			<scroll-view scroll-y class="sheet-scroll">
				<!-- 网格 (≤6项) 每行3个 -->
				<view v-if="currentItems.length <= 6" class="s-grid">
					<view class="s-grid-row" v-for="(row, ri) in gridRows" :key="ri">
						<view class="s-card" v-for="item in row" :key="item.id" @tap="onItemTap(item)">
							<view v-if="item.badge" class="badge-count">
								<text class="badge-num">{{ item.badge }}</text>
							</view>
							<view class="s-ico" :style="{ background: item.color || parentColor }">
								<SvgIcon :path="item.icon || parentIcon" :size="44" color="#ffffff" :strokeWidth="1.8" />
							</view>
							<text class="s-lbl">{{ item.name }}</text>
						</view>
					</view>
				</view>
				<!-- 列表 -->
				<text class="s-sec" :style="{ marginTop: currentItems.length <= 6 ? '16rpx' : '0' }">全部功能</text>
				<view class="s-li" v-for="item in currentItems" :key="'li-'+item.id" @tap="onItemTap(item)">
					<view class="s-li-ico" :style="{ background: item.color || parentColor }">
						<SvgIcon :path="item.icon || parentIcon" :size="36" color="#ffffff" :strokeWidth="1.8" />
					</view>
					<view class="s-li-info">
						<text class="s-li-name">{{ item.name }}</text>
						<text class="s-li-desc">{{ item.desc }}</text>
					</view>
					<text v-if="item.children && item.children.length" class="s-li-arr">›</text>
					<view v-else class="s-li-tag">
						<text class="s-li-tag-text">打开</text>
					</view>
				</view>
				<view style="height: 56rpx;"></view>
			</scroll-view>
		</view>

		<!-- 底部导航栏 -->
		<view class="bottom-nav">
			<view class="nav-bg"></view>
			<view class="nav-inner">
				<view class="nav-item" :class="{ active: activeTab === 'home' }" @tap="onTabChange('home')">
					<SvgIcon :path="navIcons.home" :size="44" :color="activeTab === 'home' ? '#2b6eff' : '#7a8599'" />
					<text class="nav-label" :class="{ active: activeTab === 'home' }">首页</text>
				</view>
				<view class="nav-item" :class="{ active: activeTab === 'qa' }" @tap="onTabChange('qa')">
					<SvgIcon :path="navIcons.qa" :size="44" :color="activeTab === 'qa' ? '#2b6eff' : '#7a8599'" />
					<text class="nav-label" :class="{ active: activeTab === 'qa' }">问答</text>
				</view>
				<!-- 中心+按钮 -->
				<view class="center-wrap" :class="{ open: sheetOpen }">
					<view class="center-ring" :class="{ fast: sheetOpen }"></view>
					<view class="center-btn" :class="{ open: sheetOpen }" @tap="toggleSheet">
						<view class="plus-icon" :class="{ open: sheetOpen }">
							<view class="plus-h"></view>
							<view class="plus-v"></view>
						</view>
					</view>
				</view>
				<view class="nav-item" :class="{ active: activeTab === 'msg' }" @tap="onTabChange('msg')">
					<SvgIcon :path="navIcons.msg" :size="44" :color="activeTab === 'msg' ? '#2b6eff' : '#7a8599'" />
					<text class="nav-label" :class="{ active: activeTab === 'msg' }">消息</text>
				</view>
				<view class="nav-item" :class="{ active: activeTab === 'me' }" @tap="onTabChange('me')">
					<SvgIcon :path="navIcons.me" :size="44" :color="activeTab === 'me' ? '#2b6eff' : '#7a8599'" />
					<text class="nav-label" :class="{ active: activeTab === 'me' }">我的</text>
				</view>
			</view>
		</view>

		<!-- Toast -->
		<view class="toast" :class="{ show: toastShow }">
			<text class="toast-text">{{ toastMsg }}</text>
		</view>

	</view>
</template>

<script>
import SvgIcon from '@/components/SvgIcon.vue'
import { NAV_ICONS } from '@/utils/icons.js'
import { MENU_DATA } from '@/data/menu.js'
import { themeMixin } from '@/utils/theme.js'

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			contentHeight: 600,
			// navHeight 已移除，不再使用 paddingBottom
			activeTab: 'home',
			sheetOpen: false,
			navStack: [],
			menuData: MENU_DATA,
			navIcons: NAV_ICONS,
			backIcon: '<polyline points="15 18 9 12 15 6"/>',
			greetText: '下午好',
			toastShow: false,
			toastMsg: '',
			toastTimer: null,
			overviewCards: [
				{ label: '今日良品率', value: '98.6', unit: '%', trend: '▲ 0.3% 较昨日', trendType: 'trend-green', glowColor: '#10b981' },
				{ label: '待处理报警', value: '3', unit: ' 条', trend: '▲ 2条 较昨日', trendType: 'trend-red', glowColor: '#e84d4d' },
				{ label: '刀具寿命预警', value: '5', unit: ' 把', trend: '需及时更换', trendType: 'trend-red', glowColor: '#e6a817' },
				{ label: '设备运行中', value: '42', unit: ' /48', trend: '运行率 87.5%', trendType: 'trend-green', glowColor: '#0ea5c9' },
			],
			tasks: [
				{ name: 'CNC-07 主轴温度异常报警', meta: '设备管理 · 10分钟前', tag: '紧急', tagClass: 'tag-red', dotColor: '#e84d4d', urgent: true },
				{ name: 'A3产线安灯呼叫 - 物料短缺', meta: '安灯管理 · 25分钟前', tag: '处理中', tagClass: 'tag-blue', dotColor: '#e6a817', urgent: false },
				{ name: 'T-102 铣刀寿命剩余 8%', meta: '刀具管理 · 1小时前', tag: '待处理', tagClass: 'tag-yellow', dotColor: '#e6a817', urgent: false },
				{ name: '批次 #20260213 质检完成', meta: '质量管理 · 2小时前', tag: '已完成', tagClass: 'tag-green', dotColor: '#10b981', urgent: false },
			],
			lines: [
				{ name: 'A1 运行中', status: 'ok' },
				{ name: 'A2 运行中', status: 'ok' },
				{ name: 'A3 报警', status: 'er' },
				{ name: 'B1 运行中', status: 'ok' },
				{ name: 'B2 待机', status: 'wn' },
				{ name: 'B3 运行中', status: 'ok' },
				{ name: 'C1 运行中', status: 'ok' },
				{ name: 'C2 运行中', status: 'ok' },
			],
		}
	},
	computed: {
		currentTitle() {
			if (this.navStack.length === 0) return '功能中心'
			return this.navStack[this.navStack.length - 1].name
		},
		breadcrumb() {
			return this.navStack.map(n => n.name).join(' › ')
		},
		currentItems() {
			if (this.navStack.length === 0) return this.menuData
			return this.navStack[this.navStack.length - 1].items
		},
		parentColor() {
			if (this.navStack.length === 0) return 'linear-gradient(135deg, #2b6eff, #3b7dff)'
			return this.navStack[this.navStack.length - 1].color
		},
		parentIcon() {
			if (this.navStack.length === 0) return ''
			return this.navStack[this.navStack.length - 1].icon || ''
		},
		gridRows() {
			const items = this.currentItems.length <= 6 ? this.currentItems : this.currentItems.slice(0, 6)
			const rows = []
			for (let i = 0; i < items.length; i += 3) {
				rows.push(items.slice(i, i + 3))
			}
			return rows
		},
	},
	onLoad() {
		const sysInfo = uni.getSystemInfoSync()
		this.statusBarHeight = sysInfo.statusBarHeight || 44
		const windowHeight = sysInfo.windowHeight || 812
		// content 高度 = 窗口高度 - 状态栏 - 导航栏(50px，与我的页一致)
		this.contentHeight = windowHeight - this.statusBarHeight - 50

		const h = new Date().getHours()
		this.greetText = h < 12 ? '上午好' : h < 18 ? '下午好' : '晚上好'
	},
	onShow() {
		// 检查是否从其他页面点击+号跳转过来，需要自动打开菜单
		const app = getApp()
		if (app.globalData && app.globalData.openSheet) {
			app.globalData.openSheet = false
			this.$nextTick(() => {
				this.sheetOpen = true
				this.navStack = []
			})
		}
	},
	methods: {
		toggleSheet() {
			if (this.sheetOpen) {
				this.closeSheet()
			} else {
				this.sheetOpen = true
				this.navStack = []
			}
		},
		closeSheet() {
			this.sheetOpen = false
			setTimeout(() => { this.navStack = [] }, 400)
		},
		onItemTap(item) {
			if (item.children && item.children.length > 0) {
				this.navStack.push({
					id: item.id,
					name: item.name,
					color: item.color || this.parentColor,
					icon: item.icon,
					items: item.children,
				})
			} else if (item.route) {
				const route = item.route
				this.closeSheet()
				setTimeout(() => {
					uni.navigateTo({
						url: route,
						fail: (err) => {
							console.error('navigateTo fail:', route, err)
							this.showToast('页面跳转失败，请重启应用')
						}
					})
				}, 350)
			} else {
				this.showToast('进入「' + item.name + '」')
			}
		},
		goBack() {
			this.navStack.pop()
		},
		onTabChange(tab) {
			if (tab === 'qa') {
				uni.redirectTo({ url: '/pages/qa/qa' })
				return
			}
			if (tab === 'msg') {
				uni.navigateTo({
					url: '/pages/message/index',
					fail: () => { this.showToast('页面加载失败') }
				})
				return
			}
			if (tab === 'me') {
				uni.navigateTo({
					url: '/pages/profile/index',
					fail: () => { this.showToast('页面加载失败') }
				})
				return
			}
			this.activeTab = tab
		},
		showToast(msg) {
			this.toastMsg = msg
			this.toastShow = true
			clearTimeout(this.toastTimer)
			this.toastTimer = setTimeout(() => { this.toastShow = false }, 1200)
		},
	}
}
</script>

<style scoped>

.page {
	min-height: 100vh;
	background: #f0f4f8;
	position: relative;
}

/* ===== 头部渐变 ===== */
.header-bg {
	position: absolute;
	top: 0;
	left: 0;
	right: 0;
	height: 360rpx;
	background: linear-gradient(135deg, #3b7dff 0%, #2b6eff 40%, #5a93ff 100%);
	border-radius: 0 0 56rpx 56rpx;
	z-index: 0;
	overflow: hidden;
}

.header-bubble {
	position: absolute;
	border-radius: 50%;
	background: rgba(255, 255, 255, 0.04);
}

.header-bubble.b1 {
	width: 240rpx;
	height: 240rpx;
	top: -40rpx;
	left: -20rpx;
}

.header-bubble.b2 {
	width: 160rpx;
	height: 160rpx;
	top: 40rpx;
	right: 20rpx;
	background: rgba(255, 255, 255, 0.03);
}

.header-bubble.b3 {
	width: 200rpx;
	height: 200rpx;
	bottom: -40rpx;
	left: 50%;
	background: rgba(255, 255, 255, 0.025);
}

/* ===== 内容区 ===== */
.content {
	position: relative;
	z-index: 1;
	padding: 24rpx 32rpx 0;
}

.greeting {
	margin-bottom: 44rpx;
	padding-top: 8rpx;
}

@keyframes greet-in {
	from {
		opacity: 0;
		transform: translateY(30rpx);
	}
	to {
		opacity: 1;
		transform: translateY(0);
	}
}

.hi {
	font-size: 26rpx;
	color: rgba(255, 255, 255, 0.8);
	margin-bottom: 6rpx;
	display: block;
	animation: greet-in 0.6s ease-out both;
}

.hi-name {
	font-size: 44rpx;
	font-weight: 900;
	letter-spacing: -0.6rpx;
	color: #fff;
	display: block;
	animation: greet-in 0.6s 0.15s ease-out both;
}

/* ===== 数据概览 ===== */
.overview-grid {
	margin-bottom: 40rpx;
}

.ov-row {
	display: flex;
	flex-direction: row;
	margin-bottom: 20rpx;
}

.ov-row:last-child {
	margin-bottom: 0;
}

.ov-card {
	flex: 1;
	background: #ffffff;
	border-radius: 32rpx;
	padding: 32rpx;
	position: relative;
	overflow: hidden;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	box-shadow: 0 4rpx 24rpx rgba(0, 0, 0, 0.04);
	margin-right: 20rpx;
}

.ov-card:last-child {
	margin-right: 0;
}

.ov-glow {
	position: absolute;
	top: -20rpx;
	right: -20rpx;
	width: 100rpx;
	height: 100rpx;
	border-radius: 50%;
	filter: blur(48rpx);
	opacity: 0.12;
}

.ov-label {
	font-size: 22rpx;
	color: #7a8599;
	margin-bottom: 20rpx;
	letter-spacing: 0.6rpx;
	display: block;
}

.ov-val-row {
	display: flex;
	align-items: baseline;
}

.ov-value {
	font-size: 60rpx;
	font-weight: 900;
	letter-spacing: -3rpx;
	line-height: 1;
	color: #1a2233;
}

.ov-unit {
	font-size: 26rpx;
	font-weight: 400;
	color: #7a8599;
}

.ov-trend {
	font-size: 20rpx;
	margin-top: 16rpx;
	display: block;
}

.ov-trend.trend-green {
	color: #10b981;
}

.ov-trend.trend-red {
	color: #e84d4d;
}

/* ===== 标题行 ===== */
.section-header {
	display: flex;
	justify-content: space-between;
	align-items: center;
	margin-bottom: 28rpx;
}

.sec-title {
	font-size: 32rpx;
	font-weight: 700;
	color: #1a2233;
}

.sec-more {
	font-size: 24rpx;
	color: #2b6eff;
	font-weight: 500;
}

/* ===== 待办事项 ===== */
.task-list {
	display: flex;
	flex-direction: column;
	margin-bottom: 52rpx;
}

.task-item {
	background: #ffffff;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	border-radius: 28rpx;
	padding: 28rpx;
	display: flex;
	align-items: center;
	box-shadow: 0 4rpx 24rpx rgba(0, 0, 0, 0.04);
	margin-bottom: 16rpx;
}

.task-item:last-child {
	margin-bottom: 0;
}

.task-dot {
	width: 16rpx;
	height: 16rpx;
	border-radius: 50%;
	flex-shrink: 0;
	margin-right: 24rpx;
}

@keyframes bk {
	0%, 100% { opacity: 1; }
	50% { opacity: 0.3; }
}

.task-dot.blink {
	animation: bk 1.5s infinite;
}

.task-info {
	flex: 1;
	min-width: 0;
}

.task-name {
	font-size: 26rpx;
	font-weight: 500;
	color: #1a2233;
	display: block;
	overflow: hidden;
	text-overflow: ellipsis;
	white-space: nowrap;
}

.task-meta {
	font-size: 22rpx;
	color: #7a8599;
	margin-top: 4rpx;
	display: block;
}

.task-tag {
	padding: 6rpx 20rpx;
	border-radius: 40rpx;
	flex-shrink: 0;
	margin-left: 24rpx;
}

.task-tag-text {
	font-size: 20rpx;
	font-weight: 600;
}

.task-tag.tag-red { background: rgba(232, 77, 77, 0.08); }
.task-tag-text.tag-red { color: #e84d4d; }
.task-tag.tag-blue { background: rgba(43, 110, 255, 0.08); }
.task-tag-text.tag-blue { color: #2b6eff; }
.task-tag.tag-yellow { background: rgba(230, 168, 23, 0.08); }
.task-tag-text.tag-yellow { color: #e6a817; }
.task-tag.tag-green { background: rgba(16, 185, 129, 0.08); }
.task-tag-text.tag-green { color: #10b981; }

/* ===== 产线状态 ===== */
.line-chips {
	display: flex;
	flex-wrap: wrap;
}

.chip {
	padding: 12rpx 28rpx;
	border-radius: 20rpx;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	background: #ffffff;
	box-shadow: 0 2rpx 8rpx rgba(0, 0, 0, 0.03);
	margin-right: 12rpx;
	margin-bottom: 12rpx;
}

.chip-text {
	font-size: 22rpx;
	font-weight: 500;
}

.chip.ok { border-color: rgba(16, 185, 129, 0.25); background: rgba(16, 185, 129, 0.05); }
.chip-text.ok { color: #10b981; }
.chip.wn { border-color: rgba(230, 168, 23, 0.25); background: rgba(230, 168, 23, 0.05); }
.chip-text.wn { color: #e6a817; }
.chip.er { border-color: rgba(232, 77, 77, 0.25); background: rgba(232, 77, 77, 0.05); }
.chip-text.er { color: #e84d4d; }

/* ===== 底部导航栏 ===== */
.bottom-nav {
	position: fixed;
	bottom: 0;
	left: 0;
	right: 0;
	z-index: 100;
}

.nav-bg {
	position: absolute;
	top: 0;
	left: 0;
	right: 0;
	bottom: 0;
	background: #ffffff;
	border-top: 1rpx solid rgba(0, 0, 0, 0.06);
	box-shadow: 0 -4rpx 32rpx rgba(0, 0, 0, 0.04);
}

.nav-inner {
	position: relative;
	z-index: 1;
	display: flex;
	align-items: flex-end;
	justify-content: space-around;
	padding: 14rpx 12rpx;
	padding-bottom: calc(14rpx + constant(safe-area-inset-bottom));
	padding-bottom: calc(14rpx + env(safe-area-inset-bottom));
}

.nav-item {
	display: flex;
	flex-direction: column;
	align-items: center;
	padding: 0 28rpx;
}

.nav-label {
	font-size: 20rpx;
	color: #7a8599;
	margin-top: 6rpx;
}

.nav-label.active {
	color: #2b6eff;
	font-weight: 600;
}

/* ===== 中心按钮 ===== */
.center-wrap {
	position: relative;
	width: 128rpx;
	height: 128rpx;
	margin-top: -64rpx;
	display: flex;
	align-items: center;
	justify-content: center;
}

.center-ring {
	position: absolute;
	width: 128rpx;
	height: 128rpx;
	border-radius: 50%;
	background: linear-gradient(135deg, #10b981, #0ea5c9, #2b6eff, #7c5ce0, #e84d4d, #e6a817, #10b981);
	opacity: 0.35;
	animation: ring-spin 6s linear infinite;
	filter: blur(3rpx);
}

.center-ring.fast {
	opacity: 0.6;
	animation-duration: 2s;
}

@keyframes ring-spin {
	to {
		transform: rotate(360deg);
	}
}

.center-btn {
	position: relative;
	z-index: 2;
	width: 112rpx;
	height: 112rpx;
	border-radius: 50%;
	background: linear-gradient(145deg, #2b6eff, #3b7dff);
	display: flex;
	align-items: center;
	justify-content: center;
	border: 6rpx solid #ffffff;
	box-shadow: 0 8rpx 40rpx rgba(43, 110, 255, 0.3);
	transition: all 0.3s;
}

.center-btn.open {
	background: linear-gradient(145deg, #e84d4d, #d93636);
	box-shadow: 0 8rpx 40rpx rgba(232, 77, 77, 0.3);
}

.plus-icon {
	width: 44rpx;
	height: 44rpx;
	position: relative;
	transition: transform 0.4s;
}

.plus-icon.open {
	transform: rotate(45deg);
}

.plus-h,
.plus-v {
	position: absolute;
	background: #ffffff;
	border-radius: 3rpx;
}

.plus-h {
	width: 44rpx;
	height: 5rpx;
	top: 50%;
	left: 0;
	transform: translateY(-50%);
}

.plus-v {
	width: 5rpx;
	height: 44rpx;
	left: 50%;
	top: 0;
	transform: translateX(-50%);
}

/* ===== 遮罩 ===== */
.mask {
	position: fixed;
	top: 0;
	left: 0;
	right: 0;
	bottom: 0;
	background: rgba(0, 0, 0, 0.25);
	backdrop-filter: blur(12rpx);
	-webkit-backdrop-filter: blur(12rpx);
	z-index: 150;
	opacity: 0;
	pointer-events: none;
	transition: opacity 0.35s;
}

.mask.show {
	opacity: 1;
	pointer-events: auto;
}

/* ===== 底部 Sheet ===== */
.sheet {
	position: fixed;
	bottom: 0;
	left: 0;
	right: 0;
	z-index: 160;
	background: #ffffff;
	border-radius: 48rpx 48rpx 0 0;
	border-top: 1rpx solid rgba(0, 0, 0, 0.06);
	transform: translateY(100%);
	transition: transform 0.4s cubic-bezier(0.22, 1, 0.36, 1);
	max-height: 75vh;
	display: flex;
	flex-direction: column;
	box-shadow: 0 -20rpx 80rpx rgba(0, 0, 0, 0.08);
}

.sheet.show {
	transform: translateY(0);
}

.sheet-handle {
	display: flex;
	justify-content: center;
	padding: 24rpx 0 8rpx;
}

.handle-bar {
	width: 72rpx;
	height: 8rpx;
	border-radius: 8rpx;
	background: rgba(0, 0, 0, 0.1);
}

.sheet-head {
	display: flex;
	align-items: center;
	padding: 16rpx 40rpx 32rpx;
}

.sheet-back {
	width: 64rpx;
	height: 64rpx;
	border-radius: 20rpx;
	background: #f5f7fa;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	display: flex;
	align-items: center;
	justify-content: center;
	margin-right: 20rpx;
}

.sheet-title-wrap {
	flex: 1;
}

.sheet-title {
	font-size: 34rpx;
	font-weight: 700;
	color: #1a2233;
	display: block;
}

.sheet-breadcrumb {
	font-size: 20rpx;
	color: #7a8599;
	margin-top: 2rpx;
	display: block;
	overflow: hidden;
	text-overflow: ellipsis;
	white-space: nowrap;
}

.sheet-badge {
	padding: 6rpx 20rpx;
	border-radius: 40rpx;
	background: rgba(43, 110, 255, 0.08);
	margin-left: 20rpx;
}

.badge-text {
	font-size: 20rpx;
	color: #2b6eff;
	font-weight: 500;
}

.sheet-scroll {
	flex: 1;
	padding: 0 40rpx;
}

/* Sheet 网格 */
.s-grid {
	margin-bottom: 32rpx;
}

.s-grid-row {
	display: flex;
	flex-direction: row;
	margin-bottom: 20rpx;
}

.s-grid-row:last-child {
	margin-bottom: 0;
}

.s-card {
	width: 210rpx;
	background: #f5f7fa;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	border-radius: 32rpx;
	padding: 36rpx 16rpx;
	display: flex;
	flex-direction: column;
	align-items: center;
	position: relative;
	margin-right: 20rpx;
}

.s-card:last-child {
	margin-right: 0;
}

.badge-count {
	position: absolute;
	top: 16rpx;
	right: 16rpx;
	width: 36rpx;
	height: 36rpx;
	border-radius: 50%;
	background: #e84d4d;
	display: flex;
	align-items: center;
	justify-content: center;
}

.badge-num {
	font-size: 18rpx;
	font-weight: 700;
	color: #ffffff;
}

.s-ico {
	width: 88rpx;
	height: 88rpx;
	border-radius: 28rpx;
	display: flex;
	align-items: center;
	justify-content: center;
	margin-bottom: 20rpx;
}

.s-lbl {
	font-size: 24rpx;
	color: #7a8599;
	font-weight: 500;
}

/* Sheet 列表 */
.s-sec {
	font-size: 24rpx;
	font-weight: 600;
	color: #7a8599;
	margin: 32rpx 0 20rpx;
	display: block;
}

.s-li {
	background: #f5f7fa;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	border-radius: 28rpx;
	padding: 28rpx 32rpx;
	margin-bottom: 16rpx;
	display: flex;
	align-items: center;
}

.s-li-ico {
	width: 76rpx;
	height: 76rpx;
	border-radius: 22rpx;
	display: flex;
	align-items: center;
	justify-content: center;
	flex-shrink: 0;
	margin-right: 24rpx;
}

.s-li-info {
	flex: 1;
}

.s-li-name {
	font-size: 28rpx;
	font-weight: 500;
	color: #1a2233;
	display: block;
}

.s-li-desc {
	font-size: 22rpx;
	color: #7a8599;
	margin-top: 4rpx;
	display: block;
}

.s-li-arr {
	color: #7a8599;
	font-size: 36rpx;
	opacity: 0.4;
}

.s-li-tag {
	padding: 6rpx 16rpx;
	border-radius: 24rpx;
	background: rgba(43, 110, 255, 0.08);
}

.s-li-tag-text {
	font-size: 20rpx;
	color: #2b6eff;
	font-weight: 500;
}

/* ===== Toast ===== */
.toast {
	position: fixed;
	top: 160rpx;
	left: 50%;
	transform: translateX(-50%) translateY(-32rpx);
	background: #ffffff;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	padding: 20rpx 44rpx;
	border-radius: 28rpx;
	z-index: 999;
	opacity: 0;
	transition: all 0.3s;
	pointer-events: none;
	box-shadow: 0 16rpx 60rpx rgba(0, 0, 0, 0.1);
}

.toast.show {
	opacity: 1;
	transform: translateX(-50%) translateY(0);
}

.toast-text {
	font-size: 26rpx;
	color: #1a2233;
	white-space: nowrap;
}

/* 深色主题 */
.dark-theme .header-bg { background: linear-gradient(160deg, #1e293b 0%, #0f172a 100%) !important; }
.dark-theme .overview-card { background: rgba(255,255,255,0.06) !important; }
.dark-theme .ov-val { color: #e2e8f0 !important; }
.dark-theme .ov-label { color: #94a3b8 !important; }
.dark-theme .s-card { background: #1e293b !important; border-color: rgba(255,255,255,0.06) !important; }
.dark-theme .s-label { color: #e2e8f0 !important; }
.dark-theme .s-item { background: rgba(255,255,255,0.04) !important; border-color: rgba(255,255,255,0.06) !important; }
.dark-theme .s-name { color: #cbd5e1 !important; }
.dark-theme .sheet-body { background: #1e293b !important; }
.dark-theme .sh-label { color: #e2e8f0 !important; }
.dark-theme .sh-name { color: #cbd5e1 !important; }
</style>
