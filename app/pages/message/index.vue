<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">
		<!-- 导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="icons.back" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">消息中心</text>
				<view class="action-btn" @tap="markAllRead">
					<SvgIcon :path="icons.checkAll" :size="32" color="#ffffff" :strokeWidth="1.8" />
				</view>
			</view>
		</view>

		<!-- 分类标签横向滚动 -->
		<view class="cat-bar">
			<scroll-view scroll-x class="cat-scroll" :show-scrollbar="false">
				<view class="cat-inner">
					<view class="cat-item" :class="{ active: activeCat === cat.key }" v-for="cat in categories" :key="cat.key" @tap="switchCat(cat.key)">
						<SvgIcon :path="cat.icon" :size="28" :color="activeCat === cat.key ? '#ffffff' : cat.color" :strokeWidth="1.8" />
						<text class="cat-label" :class="{ active: activeCat === cat.key }">{{ cat.label }}</text>
						<view class="cat-badge" v-if="getUnread(cat.key) > 0">
							<text class="cat-badge-text">{{ getUnread(cat.key) > 99 ? '99+' : getUnread(cat.key) }}</text>
						</view>
					</view>
				</view>
			</scroll-view>
		</view>

		<!-- 消息列表 -->
		<scroll-view scroll-y class="scroll-area" :style="{ height: scrollHeight + 'px' }">
			<!-- 统计摘要 -->
			<view class="stats-bar">
				<text class="stats-text">共 {{ filteredMessages.length }} 条消息</text>
				<text class="stats-unread" v-if="getUnread(activeCat) > 0">{{ getUnread(activeCat) }} 条未读</text>
			</view>

			<view class="msg-list">
				<view class="msg-card" :class="{ unread: !msg.read }" v-for="msg in filteredMessages" :key="msg.id" @tap="openDetail(msg)">
					<!-- 左侧图标 -->
					<view class="msg-icon-wrap" :style="{ background: getCatColor(msg.category, 0.1) }">
						<SvgIcon :path="getCatIcon(msg.category)" :size="36" :color="getCatColor(msg.category)" :strokeWidth="1.6" />
						<view class="msg-dot" v-if="!msg.read"></view>
					</view>
					<!-- 内容 -->
					<view class="msg-body">
						<view class="msg-head">
							<text class="msg-title" :class="{ unread: !msg.read }">{{ msg.title }}</text>
							<view class="msg-level" :style="{ background: getLevelBg(msg.level), color: getLevelColor(msg.level) }">
								<text class="msg-level-text" :style="{ color: getLevelColor(msg.level) }">{{ getLevelLabel(msg.level) }}</text>
							</view>
						</view>
						<text class="msg-summary">{{ msg.summary }}</text>
						<view class="msg-foot">
							<text class="msg-device" v-if="msg.device">{{ msg.device }}</text>
							<text class="msg-time">{{ formatTime(msg.time) }}</text>
						</view>
					</view>
				</view>
			</view>

			<!-- 空状态 -->
			<view class="empty" v-if="filteredMessages.length === 0">
				<SvgIcon :path="icons.inbox" :size="80" color="#d0d5dd" :strokeWidth="1.2" />
				<text class="empty-text">暂无消息</text>
			</view>

			<!-- 底部留白由 scroll-view 高度控制 -->
		</scroll-view>

		<!-- 底部导航栏 -->
		<view class="bottom-nav">
			<view class="nav-bg"></view>
			<view class="nav-inner">
				<view class="nav-item" @tap="goTab('home')">
					<SvgIcon :path="navIcons.home" :size="44" color="#7a8599" :strokeWidth="1.6" />
					<text class="nav-label">首页</text>
				</view>
				<view class="nav-item" @tap="goTab('qa')">
					<SvgIcon :path="navIcons.qa" :size="44" color="#7a8599" :strokeWidth="1.6" />
					<text class="nav-label">问答</text>
				</view>
				<view class="center-wrap">
					<view class="center-ring"></view>
					<view class="center-btn" @tap="goHomeWithSheet">
						<view class="plus-icon">
							<view class="plus-h"></view>
							<view class="plus-v"></view>
						</view>
					</view>
				</view>
				<view class="nav-item active">
					<SvgIcon :path="navIcons.msg" :size="44" color="#2b6eff" :strokeWidth="1.6" />
					<text class="nav-label active">消息</text>
				</view>
				<view class="nav-item" @tap="goTab('me')">
					<SvgIcon :path="navIcons.me" :size="44" color="#7a8599" :strokeWidth="1.6" />
					<text class="nav-label">我的</text>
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
import { NAV_ICONS } from '@/utils/icons.js'
import { MSG_CATEGORIES, MSG_LEVELS, MESSAGES, getUnreadCount, getMessagesByCategory } from '@/data/message.js'
import { themeMixin } from '@/utils/theme.js'

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			scrollHeight: 600,
			activeCat: 'all',
			categories: MSG_CATEGORIES,
			messages: JSON.parse(JSON.stringify(MESSAGES)),
			toastText: '',
			toastTimer: null,
			navIcons: NAV_ICONS,
			icons: {
				back: '<polyline points="15 18 9 12 15 6"/>',
				checkAll: '<polyline points="9 11 12 14 22 4"/><path d="M21 12v7a2 2 0 01-2 2H5a2 2 0 01-2-2V5a2 2 0 012-2h11"/>',
				inbox: '<polyline points="22 12 16 12 14 15 10 15 8 12 2 12"/><path d="M5.45 5.11L2 12v6a2 2 0 002 2h16a2 2 0 002-2v-6l-3.45-6.89A2 2 0 0016.76 4H7.24a2 2 0 00-1.79 1.11z"/>',
			},
		}
	},
	computed: {
		filteredMessages() {
			if (this.activeCat === 'all') {
				return [...this.messages].sort((a, b) => b.time.localeCompare(a.time))
			}
			return this.messages.filter(m => m.category === this.activeCat).sort((a, b) => b.time.localeCompare(a.time))
		}
	},
	onLoad() {
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		const topH = this.statusBarHeight + 44
		const catH = 44 // 分类栏实际高度约 86rpx ≈ 44px
		const navH = 50 // 底部导航栏
		this.scrollHeight = sys.windowHeight - topH - catH - navH
	},
	methods: {
		switchCat(key) {
			this.activeCat = key
		},
		getUnread(category) {
			if (category === 'all') return this.messages.filter(m => !m.read).length
			return this.messages.filter(m => m.category === category && !m.read).length
		},
		getCatColor(category, alpha) {
			const cat = this.categories.find(c => c.key === category)
			if (!cat) return alpha !== undefined ? 'rgba(122,133,153,' + alpha + ')' : '#7a8599'
			if (alpha !== undefined) {
				return this.hexToRgba(cat.color, alpha)
			}
			return cat.color
		},
		hexToRgba(hex, alpha) {
			if (!hex || !hex.startsWith('#')) return 'rgba(122,133,153,' + alpha + ')'
			const r = parseInt(hex.slice(1, 3), 16)
			const g = parseInt(hex.slice(3, 5), 16)
			const b = parseInt(hex.slice(5, 7), 16)
			return 'rgba(' + r + ',' + g + ',' + b + ',' + alpha + ')'
		},
		getCatIcon(category) {
			const cat = this.categories.find(c => c.key === category)
			return cat ? cat.icon : ''
		},
		getLevelColor(level) {
			return MSG_LEVELS[level] ? MSG_LEVELS[level].color : '#7a8599'
		},
		getLevelBg(level) {
			return MSG_LEVELS[level] ? MSG_LEVELS[level].bg : 'rgba(122,133,153,0.08)'
		},
		getLevelLabel(level) {
			return MSG_LEVELS[level] ? MSG_LEVELS[level].label : ''
		},
		formatTime(time) {
			if (!time) return ''
			const now = new Date()
			const t = new Date(time.replace(/-/g, '/'))
			const diff = now - t
			if (diff < 60000) return '刚刚'
			if (diff < 3600000) return Math.floor(diff / 60000) + '分钟前'
			if (diff < 86400000) return Math.floor(diff / 3600000) + '小时前'
			// 同年则不显示年份
			if (t.getFullYear() === now.getFullYear()) {
				return (t.getMonth() + 1) + '-' + t.getDate() + ' ' + String(t.getHours()).padStart(2, '0') + ':' + String(t.getMinutes()).padStart(2, '0')
			}
			return time.substring(0, 16)
		},
		openDetail(msg) {
			// 触发提醒
			this.triggerAlert(msg.level)
			// 标记已读
			msg.read = true
			// 导航到详情
			getApp().globalData = getApp().globalData || {}
			getApp().globalData._currentMsg = JSON.parse(JSON.stringify(msg))
			uni.navigateTo({
				url: '/pages/message/detail',
				fail: () => { this.showToast('页面加载失败，请重启应用') }
			})
		},
		triggerAlert(level) {
			// 读取系统设置（从全局）
			const app = getApp()
			const cfg = (app.globalData && app.globalData.sysConfig) || { vibrate: true, soundEnabled: false }
			// 震动
			if (cfg.vibrate) {
				if (level === 'critical') {
					uni.vibrateLong({ fail: () => {} })
				} else {
					uni.vibrateShort({ fail: () => {} })
				}
			}
			// 声音
			if (cfg.soundEnabled) {
				// 模拟播放系统提示音
				try {
					const audio = uni.createInnerAudioContext()
					audio.src = '/static/alert.mp3'
					audio.play()
					setTimeout(() => { audio.destroy() }, 2000)
				} catch(e) {}
			}
		},
		markAllRead() {
			let count = 0
			this.messages.forEach(m => {
				if (this.activeCat === 'all' || m.category === this.activeCat) {
					if (!m.read) { m.read = true; count++ }
				}
			})
			this.showToast(count > 0 ? '已全部标记为已读（' + count + '条）' : '没有未读消息')
		},
		goBack() {
			uni.navigateBack({ delta: 1, fail: () => { uni.redirectTo({ url: '/pages/home/home' }) } })
		},
		goTab(tab) {
			if (tab === 'home') {
				uni.redirectTo({ url: '/pages/home/home' })
			} else if (tab === 'qa') {
				uni.redirectTo({ url: '/pages/qa/qa' })
			} else if (tab === 'me') {
				uni.redirectTo({ url: '/pages/profile/index' })
			}
		},
		goHomeWithSheet() {
			const app = getApp()
			app.globalData = app.globalData || {}
			app.globalData.openSheet = true
			uni.redirectTo({ url: '/pages/home/home' })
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
.top-bar { background: linear-gradient(135deg, #2b6eff 0%, #1a4fd4 100%); z-index: 10; }
.top-bar-inner { height: 88rpx; display: flex; align-items: center; justify-content: space-between; padding: 0 24rpx; }
.back-btn { width: 72rpx; height: 72rpx; display: flex; align-items: center; justify-content: center; }
.top-title { font-size: 34rpx; font-weight: 700; color: #ffffff; }
.action-btn { width: 72rpx; height: 72rpx; display: flex; align-items: center; justify-content: center; }

/* 分类横向滚动 */
.cat-bar { background: #ffffff; border-bottom: 1rpx solid rgba(0,0,0,0.06); }
.cat-scroll { white-space: nowrap; }
.cat-inner { display: flex; flex-direction: row; padding: 16rpx 20rpx; }
.cat-item {
	display: inline-flex; flex-direction: row; align-items: center;
	padding: 12rpx 24rpx; border-radius: 32rpx; margin-right: 16rpx;
	background: #f5f7fa; border: 1rpx solid rgba(0,0,0,0.04);
	flex-shrink: 0; position: relative;
}
.cat-item.active {
	background: linear-gradient(135deg, #2b6eff, #1a4fd4); border-color: transparent;
}
.cat-label { font-size: 24rpx; color: #3d4a5c; font-weight: 500; margin-left: 8rpx; }
.cat-label.active { color: #ffffff; font-weight: 600; }
.cat-badge {
	position: absolute; top: -6rpx; right: -6rpx;
	min-width: 28rpx; height: 28rpx; border-radius: 14rpx;
	background: #ef4444; display: flex; align-items: center; justify-content: center;
	padding: 0 6rpx;
}
.cat-badge-text { font-size: 18rpx; color: #ffffff; font-weight: 700; }

/* 统计 */
.stats-bar { display: flex; flex-direction: row; justify-content: space-between; padding: 20rpx 32rpx 8rpx; }
.stats-text { font-size: 22rpx; color: #7a8599; }
.stats-unread { font-size: 22rpx; color: #ef4444; font-weight: 600; }

/* 消息列表 */
.msg-list { padding: 0 24rpx; }
.msg-card {
	display: flex; flex-direction: row; background: #ffffff; border-radius: 20rpx;
	padding: 24rpx; margin-bottom: 16rpx;
	border: 1rpx solid rgba(0,0,0,0.04); box-shadow: 0 4rpx 16rpx rgba(0,0,0,0.03);
}
/* unread 样式通过未读红点和标题加粗体现 */

/* 左侧图标 */
.msg-icon-wrap {
	width: 80rpx; height: 80rpx; border-radius: 20rpx;
	display: flex; align-items: center; justify-content: center;
	flex-shrink: 0; position: relative;
}
.msg-dot {
	position: absolute; top: -4rpx; right: -4rpx;
	width: 16rpx; height: 16rpx; border-radius: 8rpx;
	background: #ef4444; border: 2rpx solid #ffffff;
}

/* 内容 */
.msg-body { flex: 1; margin-left: 20rpx; overflow: hidden; }
.msg-head { display: flex; flex-direction: row; align-items: center; justify-content: space-between; margin-bottom: 8rpx; }
.msg-title { font-size: 28rpx; color: #1a2233; font-weight: 600; flex: 1; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.msg-title.unread { color: #1a2233; font-weight: 700; }
.msg-level { padding: 4rpx 14rpx; border-radius: 8rpx; margin-left: 12rpx; flex-shrink: 0; }
.msg-level-text { font-size: 20rpx; font-weight: 600; }
.msg-summary {
	font-size: 24rpx; color: #7a8599; line-height: 1.5;
	overflow: hidden; text-overflow: ellipsis;
	display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical;
}
.msg-foot { display: flex; flex-direction: row; align-items: center; margin-top: 12rpx; }
.msg-device {
	font-size: 20rpx; color: #06b6d4; background: rgba(6,182,212,0.08);
	padding: 4rpx 12rpx; border-radius: 6rpx; margin-right: 12rpx;
}
.msg-time { font-size: 20rpx; color: #b0b8c8; }

/* 空状态 */
.empty { display: flex; flex-direction: column; align-items: center; padding: 120rpx 0; }
.empty-text { font-size: 28rpx; color: #b0b8c8; margin-top: 20rpx; }

/* 底部导航栏 */
.bottom-nav {
	position: fixed; bottom: 0; left: 0; right: 0; z-index: 100;
}
.nav-bg {
	position: absolute; top: 0; left: 0; right: 0; bottom: 0;
	background: #ffffff; border-top: 1rpx solid rgba(0,0,0,0.06);
	box-shadow: 0 -4rpx 32rpx rgba(0,0,0,0.04);
}
.nav-inner {
	position: relative; z-index: 1; display: flex; align-items: flex-end; justify-content: space-around;
	padding: 14rpx 12rpx;
	padding-bottom: calc(14rpx + constant(safe-area-inset-bottom));
	padding-bottom: calc(14rpx + env(safe-area-inset-bottom));
}
.nav-item { display: flex; flex-direction: column; align-items: center; padding: 0 28rpx; }
.nav-label { font-size: 20rpx; color: #7a8599; margin-top: 6rpx; }
.nav-label.active { color: #2b6eff; font-weight: 600; }

/* 中间+按钮 — 与首页完全一致 */
.center-wrap {
	position: relative; width: 128rpx; height: 128rpx; margin-top: -64rpx;
	display: flex; align-items: center; justify-content: center;
}
.center-ring {
	position: absolute; width: 128rpx; height: 128rpx; border-radius: 50%;
	background: linear-gradient(135deg, #10b981, #0ea5c9, #2b6eff, #7c5ce0, #e84d4d, #e6a817, #10b981);
	opacity: 0.35; animation: ring-spin 6s linear infinite; filter: blur(3rpx);
}
@keyframes ring-spin { to { transform: rotate(360deg); } }
.center-btn {
	position: relative; z-index: 2; width: 112rpx; height: 112rpx; border-radius: 50%;
	background: linear-gradient(145deg, #2b6eff, #3b7dff);
	display: flex; align-items: center; justify-content: center;
	border: 6rpx solid #ffffff;
	box-shadow: 0 8rpx 40rpx rgba(43,110,255,0.3); transition: all 0.3s;
}
.plus-icon { width: 44rpx; height: 44rpx; position: relative; }
.plus-h, .plus-v { position: absolute; background: #ffffff; border-radius: 3rpx; }
.plus-h { width: 44rpx; height: 5rpx; top: 50%; left: 0; transform: translateY(-50%); }
.plus-v { width: 5rpx; height: 44rpx; left: 50%; top: 0; transform: translateX(-50%); }

/* 深色主题 */
.dark-theme .top-bar { background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%) !important; }
.dark-theme .cat-item { background: rgba(255,255,255,0.04) !important; }
.dark-theme .cat-name { color: #94a3b8 !important; }
.dark-theme .cat-item.active .cat-name { color: #ffffff !important; }
.dark-theme .msg-card { background: #1e293b !important; border-color: rgba(255,255,255,0.06) !important; }
.dark-theme .msg-title { color: #e2e8f0 !important; }
.dark-theme .msg-summary { color: #94a3b8 !important; }
.dark-theme .msg-time { color: #64748b !important; }
.dark-theme .msg-device { color: #64748b !important; }
.dark-theme .empty-text { color: #64748b !important; }

/* Toast */
.toast {
	position: fixed; left: 50%; transform: translateX(-50%);
	background: rgba(0,0,0,0.72); border-radius: 16rpx; padding: 16rpx 40rpx; z-index: 9999;
}
.toast-text { font-size: 26rpx; color: #ffffff; }
</style>
