<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">
		<!-- 导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="icons.back" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">消息详情</text>
				<view style="width: 72rpx;"></view>
			</view>
		</view>

		<scroll-view scroll-y class="scroll-area" :style="{ height: scrollHeight + 'px' }" v-if="msg">

			<!-- 消息头部 -->
			<view class="msg-header">
				<view class="header-top">
					<view class="cat-tag" :style="{ background: catBgColor }">
						<SvgIcon :path="catIcon" :size="28" :color="catColor" :strokeWidth="1.6" />
						<text class="cat-tag-text" :style="{ color: catColor }">{{ catLabel }}</text>
					</view>
					<view class="level-tag" :style="{ background: levelBg, color: levelColor }">
						<text class="level-tag-text" :style="{ color: levelColor }">{{ levelLabel }}</text>
					</view>
				</view>
				<text class="msg-title">{{ msg.title }}</text>
				<view class="meta-row">
					<SvgIcon :path="icons.clock" :size="24" color="#b0b8c8" :strokeWidth="1.6" />
					<text class="meta-text">{{ msg.time }}</text>
				</view>
				<view class="meta-row" v-if="msg.device">
					<SvgIcon :path="icons.monitor" :size="24" color="#b0b8c8" :strokeWidth="1.6" />
					<text class="meta-text">{{ msg.device }}</text>
				</view>
				<view class="meta-row" v-if="msg.workshop">
					<SvgIcon :path="icons.building" :size="24" color="#b0b8c8" :strokeWidth="1.6" />
					<text class="meta-text">{{ msg.workshop }}{{ msg.line ? ' · ' + msg.line : '' }}</text>
				</view>
			</view>

			<!-- 摘要 -->
			<view class="card">
				<text class="card-title">
					<SvgIcon :path="icons.fileText" :size="28" color="#2b6eff" :strokeWidth="1.6" style="margin-right: 10rpx; vertical-align: middle;" />
					消息摘要
				</text>
				<text class="summary-text">{{ msg.summary }}</text>
			</view>

			<!-- 详情信息 -->
			<view class="card" v-if="msg.detail">
				<text class="card-title">
					<SvgIcon :path="icons.list" :size="28" color="#2b6eff" :strokeWidth="1.6" style="margin-right: 10rpx; vertical-align: middle;" />
					详细信息
				</text>
				<view class="detail-list">
					<view class="detail-item" v-for="(item, idx) in detailFields" :key="idx">
						<text class="detail-label">{{ item.label }}</text>
						<text class="detail-val" :class="{ highlight: item.highlight }">{{ item.value }}</text>
					</view>
				</view>
			</view>

			<!-- 处置建议 -->
			<view class="card" v-if="msg.detail && msg.detail.suggestion">
				<text class="card-title">
					<SvgIcon :path="icons.lightbulb" :size="28" color="#f59e0b" :strokeWidth="1.6" style="margin-right: 10rpx; vertical-align: middle;" />
					处置建议
				</text>
				<view class="suggestion-box">
					<view class="sugg-line" v-for="(line, i) in suggestionLines" :key="i">
						<text class="sugg-text">{{ line }}</text>
					</view>
				</view>
			</view>

			<!-- 底部操作 -->
			<view class="action-area">
				<view class="secondary-btn" @tap="goBack">
					<text class="secondary-btn-text">返回列表</text>
				</view>
				<view class="primary-btn" @tap="handleAction">
					<text class="primary-btn-text">{{ actionLabel }}</text>
				</view>
			</view>

			<view style="height: 60rpx;"></view>
		</scroll-view>

		<!-- 无数据 -->
		<view class="empty" v-if="!msg">
			<text class="empty-text">消息数据加载失败</text>
		</view>

		<!-- Toast -->
		<view class="toast" v-if="toastText" :style="{ top: (statusBarHeight + 100) + 'px' }">
			<text class="toast-text">{{ toastText }}</text>
		</view>
	</view>
</template>

<script>
import SvgIcon from '@/components/SvgIcon.vue'
import { MSG_CATEGORIES, MSG_LEVELS } from '@/data/message.js'
import { themeMixin } from '@/utils/theme.js'

// 详情字段映射 — 根据分类不同展示不同字段
const FIELD_MAP = {
	alarm: [
		{ key: 'alarmCode', label: '报警编号' },
		{ key: 'alarmType', label: '报警类型' },
		{ key: 'currentVal', label: '当前值', highlight: true },
		{ key: 'threshold', label: '阈值' },
		{ key: 'duration', label: '持续时间' },
	],
	produce: [
		{ key: 'planNo', label: '计划编号' },
		{ key: 'orderNo', label: '订单编号' },
		{ key: 'product', label: '产品名称' },
		{ key: 'fromProduct', label: '换型前产品' },
		{ key: 'toProduct', label: '换型后产品' },
		{ key: 'targetQty', label: '目标产量' },
		{ key: 'completedQty', label: '完成数量' },
		{ key: 'currentQty', label: '当前产量' },
		{ key: 'passRate', label: '合格率', highlight: true },
		{ key: 'defectQty', label: '不良品数' },
		{ key: 'progress', label: '进度' },
		{ key: 'startTime', label: '开始时间' },
		{ key: 'endTime', label: '结束时间' },
		{ key: 'switchTime', label: '换型时间' },
		{ key: 'estimatedDuration', label: '预计耗时' },
	],
	device: [
		{ key: 'orderNo', label: '工单编号' },
		{ key: 'maintType', label: '保养类型' },
		{ key: 'currentHours', label: '已运行' },
		{ key: 'maintCycle', label: '保养周期' },
		{ key: 'remainHours', label: '剩余时间' },
		{ key: 'items', label: '保养项目' },
		{ key: 'repairContent', label: '维修内容' },
		{ key: 'repairer', label: '维修人员' },
		{ key: 'repairDuration', label: '维修耗时' },
		{ key: 'testResult', label: '试运行结果' },
		{ key: 'availability', label: '可用率' },
		{ key: 'performance', label: '性能率' },
		{ key: 'quality', label: '质量率' },
		{ key: 'oee', label: 'OEE', highlight: true },
		{ key: 'target', label: '目标值' },
	],
	quality: [
		{ key: 'parameter', label: '检测参数' },
		{ key: 'controlChart', label: '控制图类型' },
		{ key: 'abnormality', label: '异常描述', highlight: true },
		{ key: 'cpk', label: 'Cpk值', highlight: true },
		{ key: 'affectedBatch', label: '受影响批次' },
		{ key: 'supplier', label: '供应商' },
		{ key: 'material', label: '物料' },
		{ key: 'batchNo', label: '批次号' },
		{ key: 'checkItem', label: '检测项目' },
		{ key: 'standard', label: '标准值' },
		{ key: 'actual', label: '实测值', highlight: true },
		{ key: 'product', label: '产品' },
		{ key: 'checkItems', label: '检测项数' },
		{ key: 'inspector', label: '检验员' },
		{ key: 'result', label: '检验结论' },
	],
	andon: [
		{ key: 'andonNo', label: '安灯编号' },
		{ key: 'station', label: '工位' },
		{ key: 'andonType', label: '安灯类型', highlight: true },
		{ key: 'reason', label: '呼叫原因' },
		{ key: 'caller', label: '呼叫人' },
		{ key: 'responseTime', label: '响应时间' },
		{ key: 'resolution', label: '处理结果' },
		{ key: 'totalDowntime', label: '总停机时间' },
	],
	tool: [
		{ key: 'toolPos', label: '刀位号' },
		{ key: 'toolName', label: '刀具名称' },
		{ key: 'toolCode', label: '刀具编号' },
		{ key: 'lifeTotal', label: '总寿命' },
		{ key: 'lifeUsed', label: '已用寿命', highlight: true },
		{ key: 'estimatedRemain', label: '预计剩余' },
		{ key: 'wearValue', label: '磨损值', highlight: true },
		{ key: 'wearLimit', label: '磨损极限' },
		{ key: 'setter', label: '对刀仪' },
		{ key: 'radius', label: '测量半径' },
		{ key: 'settingTime', label: '对刀时间' },
		{ key: 'oldTool', label: '旧刀具' },
		{ key: 'newTool', label: '新刀具' },
		{ key: 'reason', label: '换刀原因' },
		{ key: 'operator', label: '操作人' },
	],
}

// 操作按钮文本映射
const ACTION_MAP = {
	alarm: '去处理报警',
	produce: '查看生产详情',
	device: '查看设备详情',
	quality: '查看质量详情',
	andon: '去处理安灯',
	tool: '查看刀具管理',
}

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			scrollHeight: 600,
			msg: null,
			toastText: '',
			toastTimer: null,
			icons: {
				back: '<polyline points="15 18 9 12 15 6"/>',
				clock: '<circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>',
				monitor: '<rect x="2" y="3" width="20" height="14" rx="2"/><path d="M8 21h8m-4-4v4"/>',
				building: '<path d="M2 20h20"/><path d="M5 20V8l7-5 7 5v12"/><path d="M9 20v-6h6v6"/>',
				fileText: '<path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/><line x1="16" y1="13" x2="8" y2="13"/><line x1="16" y1="17" x2="8" y2="17"/><polyline points="10 9 9 9 8 9"/>',
				list: '<line x1="8" y1="6" x2="21" y2="6"/><line x1="8" y1="12" x2="21" y2="12"/><line x1="8" y1="18" x2="21" y2="18"/><line x1="3" y1="6" x2="3.01" y2="6"/><line x1="3" y1="12" x2="3.01" y2="12"/><line x1="3" y1="18" x2="3.01" y2="18"/>',
				lightbulb: '<path d="M9 18h6"/><path d="M10 22h4"/><path d="M12 2a7 7 0 00-4 12.7V17h8v-2.3A7 7 0 0012 2z"/>',
			},
		}
	},
	computed: {
		catColor() {
			const cat = MSG_CATEGORIES.find(c => c.key === (this.msg ? this.msg.category : ''))
			return cat ? cat.color : '#7a8599'
		},
		catBgColor() {
			const c = this.catColor
			// 简化处理，返回低透明度背景
			return this.hexToRgba(c, 0.1)
		},
		catIcon() {
			const cat = MSG_CATEGORIES.find(c => c.key === (this.msg ? this.msg.category : ''))
			return cat ? cat.icon : ''
		},
		catLabel() {
			const cat = MSG_CATEGORIES.find(c => c.key === (this.msg ? this.msg.category : ''))
			return cat ? cat.label : ''
		},
		levelColor() {
			return this.msg && MSG_LEVELS[this.msg.level] ? MSG_LEVELS[this.msg.level].color : '#7a8599'
		},
		levelBg() {
			return this.msg && MSG_LEVELS[this.msg.level] ? MSG_LEVELS[this.msg.level].bg : 'rgba(122,133,153,0.08)'
		},
		levelLabel() {
			return this.msg && MSG_LEVELS[this.msg.level] ? MSG_LEVELS[this.msg.level].label : ''
		},
		detailFields() {
			if (!this.msg || !this.msg.detail) return []
			const fields = FIELD_MAP[this.msg.category] || []
			return fields
				.filter(f => this.msg.detail[f.key] !== undefined && this.msg.detail[f.key] !== '')
				.map(f => ({
					label: f.label,
					value: this.msg.detail[f.key],
					highlight: !!f.highlight,
				}))
		},
		suggestionLines() {
			if (!this.msg || !this.msg.detail || !this.msg.detail.suggestion) return []
			return this.msg.detail.suggestion.split('\n').filter(l => l.trim())
		},
		actionLabel() {
			return this.msg ? (ACTION_MAP[this.msg.category] || '知道了') : '返回'
		},
	},
	onLoad() {
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		const topH = this.statusBarHeight + 44
		this.scrollHeight = sys.windowHeight - topH
		// 获取消息数据
		const app = getApp()
		if (app.globalData && app.globalData._currentMsg) {
			this.msg = app.globalData._currentMsg
		}
	},
	methods: {
		handleAction() {
			if (!this.msg) return
			const routeMap = {
				alarm: '/pages/home/home',
				produce: '/pages/home/home',
				device: '/pages/repair/index',
				quality: '/pages/home/home',
				andon: '/pages/home/home',
				tool: '/pages/tool/mount',
			}
			const url = routeMap[this.msg.category] || '/pages/home/home'
			this.showToast('即将跳转至对应功能模块')
			setTimeout(() => {
				uni.navigateTo({
					url: url,
					fail: () => {
						uni.redirectTo({ url: '/pages/home/home' })
					}
				})
			}, 800)
		},
		hexToRgba(hex, alpha) {
			if (!hex || !hex.startsWith('#')) return 'rgba(122,133,153,' + alpha + ')'
			const r = parseInt(hex.slice(1, 3), 16)
			const g = parseInt(hex.slice(3, 5), 16)
			const b = parseInt(hex.slice(5, 7), 16)
			return 'rgba(' + r + ',' + g + ',' + b + ',' + alpha + ')'
		},
		goBack() {
			uni.navigateBack({ delta: 1, fail: () => { uni.redirectTo({ url: '/pages/message/index' }) } })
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

/* 消息头部 */
.msg-header {
	background: #ffffff; padding: 28rpx 32rpx; margin: 20rpx 24rpx 0;
	border-radius: 24rpx; border: 1rpx solid rgba(0,0,0,0.06);
	box-shadow: 0 4rpx 24rpx rgba(0,0,0,0.04);
}
.header-top { display: flex; flex-direction: row; align-items: center; justify-content: space-between; margin-bottom: 16rpx; }
.cat-tag {
	display: flex; flex-direction: row; align-items: center;
	padding: 6rpx 16rpx; border-radius: 10rpx;
}
.cat-tag-text { font-size: 22rpx; font-weight: 600; margin-left: 6rpx; }
.level-tag { padding: 6rpx 16rpx; border-radius: 10rpx; }
.level-tag-text { font-size: 22rpx; font-weight: 600; }
.msg-title { font-size: 34rpx; font-weight: 700; color: #1a2233; display: block; margin-bottom: 16rpx; line-height: 1.4; }
.meta-row { display: flex; flex-direction: row; align-items: center; margin-bottom: 8rpx; }
.meta-text { font-size: 24rpx; color: #7a8599; margin-left: 8rpx; }

/* 卡片 */
.card {
	background: #ffffff; padding: 28rpx 32rpx; margin: 16rpx 24rpx 0;
	border-radius: 24rpx; border: 1rpx solid rgba(0,0,0,0.06);
	box-shadow: 0 4rpx 24rpx rgba(0,0,0,0.04);
}
.card-title { font-size: 28rpx; font-weight: 700; color: #1a2233; display: block; margin-bottom: 20rpx; }

/* 摘要 */
.summary-text { font-size: 26rpx; color: #3d4a5c; line-height: 1.6; display: block; }

/* 详情列表 */
.detail-list { }
.detail-item {
	display: flex; flex-direction: row; align-items: flex-start; justify-content: space-between;
	padding: 16rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.detail-item:last-child { border-bottom: none; }
.detail-label { font-size: 24rpx; color: #7a8599; width: 180rpx; flex-shrink: 0; }
.detail-val { font-size: 24rpx; color: #1a2233; font-weight: 500; flex: 1; text-align: right; }
.detail-val.highlight { color: #2b6eff; font-weight: 600; }

/* 建议 */
.suggestion-box {
	background: rgba(245,158,11,0.06); border-radius: 14rpx; padding: 20rpx 24rpx;
	border: 1rpx solid rgba(245,158,11,0.15);
}
.sugg-line { margin-bottom: 10rpx; }
.sugg-line:last-child { margin-bottom: 0; }
.sugg-text { font-size: 24rpx; color: #3d4a5c; line-height: 1.6; }

/* 操作按钮 */
.action-area { display: flex; flex-direction: row; padding: 32rpx 24rpx 16rpx; }
.primary-btn {
	flex: 1; height: 88rpx; border-radius: 44rpx;
	background: linear-gradient(135deg, #2b6eff, #1a4fd4);
	display: flex; align-items: center; justify-content: center;
	box-shadow: 0 8rpx 32rpx rgba(43,110,255,0.25); margin-left: 16rpx;
}
.primary-btn-text { font-size: 28rpx; font-weight: 700; color: #ffffff; }
.secondary-btn {
	height: 88rpx; border-radius: 44rpx; background: #f5f7fa; border: 1rpx solid rgba(0,0,0,0.08);
	display: flex; align-items: center; justify-content: center; padding: 0 40rpx;
}
.secondary-btn-text { font-size: 28rpx; font-weight: 600; color: #7a8599; }

/* 空状态 */
.empty { display: flex; flex-direction: column; align-items: center; padding: 200rpx 0; }
.empty-text { font-size: 28rpx; color: #b0b8c8; }

/* Toast */
.toast {
	position: fixed; left: 50%; transform: translateX(-50%);
	background: rgba(0,0,0,0.72); border-radius: 16rpx; padding: 16rpx 40rpx; z-index: 9999;
}
.toast-text { font-size: 26rpx; color: #ffffff; }
</style>
