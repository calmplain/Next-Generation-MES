<template>
	<view class="page" :class="[themeClass]">
		<!-- 顶部个人信息卡片（蓝色渐变背景） -->
		<view class="profile-header" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="header-bubbles">
				<view class="hb hb1"></view>
				<view class="hb hb2"></view>
				<view class="hb hb3"></view>
			</view>
			<!-- 顶部操作栏 -->
			<view class="top-action">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="icons.back" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">我的</text>
				<view class="setting-btn" @tap="showSettings = true">
					<SvgIcon :path="icons.settings" :size="32" color="#ffffff" :strokeWidth="1.8" />
				</view>
			</view>
			<!-- 头像 & 信息 -->
			<view class="profile-card">
				<view class="avatar-wrap">
					<view class="avatar">
						<text class="avatar-text">{{ user.name.charAt(0) }}</text>
					</view>
					<view class="online-dot"></view>
				</view>
				<view class="user-main">
					<text class="user-name">{{ user.name }}</text>
					<view class="role-tag">
						<SvgIcon :path="icons.shield" :size="22" color="#ffffff" :strokeWidth="1.6" />
						<text class="role-text">{{ user.role }}</text>
					</view>
					<view class="dept-row">
						<text class="dept-text">{{ user.dept }} · {{ user.workshop }}</text>
					</view>
				</view>
			</view>
			<!-- 统计卡片 -->
			<view class="stats-row">
				<view class="stat-box" @tap="activeSection = 'report'">
					<text class="stat-val">{{ stats.thisMonth.reportCount }}</text>
					<text class="stat-lbl">本月报工</text>
				</view>
				<view class="stat-divider"></view>
				<view class="stat-box" @tap="activeSection = 'report'">
					<text class="stat-val">{{ stats.thisMonth.taskCompleted }}</text>
					<text class="stat-lbl">完成任务</text>
				</view>
				<view class="stat-divider"></view>
				<view class="stat-box" @tap="activeSection = 'score'">
					<text class="stat-val">{{ stats.thisMonth.avgScore }}</text>
					<text class="stat-lbl">月均评分</text>
				</view>
				<view class="stat-divider"></view>
				<view class="stat-box">
					<text class="stat-val">{{ stats.thisMonth.workDays }}</text>
					<text class="stat-lbl">出勤天数</text>
				</view>
			</view>
		</view>

		<!-- 内容区域 -->
		<scroll-view scroll-y class="scroll-area" :style="{ height: scrollHeight + 'px' }">

			<!-- 我的待办 -->
			<view class="card" @tap="activeSection = activeSection === 'todo' ? '' : 'todo'">
				<view class="card-head">
					<view class="card-icon-wrap" style="background: rgba(239,68,68,0.1);">
						<SvgIcon :path="icons.checkSquare" :size="32" color="#ef4444" :strokeWidth="1.6" />
					</view>
					<text class="card-title">我的待办</text>
					<text class="card-count" v-if="pendingTodoCount > 0" style="color: #ef4444;">{{ pendingTodoCount }}项待处理</text>
					<text class="card-arr" :class="{ open: activeSection === 'todo' }">›</text>
				</view>
				<view class="card-body" v-if="activeSection === 'todo'" @tap.stop>
					<!-- 待办Tab筛选 -->
					<view class="todo-tabs">
						<view class="todo-tab" :class="{ active: todoFilter === 'all' }" @tap="todoFilter = 'all'">
							<text class="todo-tab-text" :class="{ active: todoFilter === 'all' }">全部({{ todos.length }})</text>
						</view>
						<view class="todo-tab" :class="{ active: todoFilter === 'pending' }" @tap="todoFilter = 'pending'">
							<text class="todo-tab-text" :class="{ active: todoFilter === 'pending' }">待处理({{ countByStatus('pending') }})</text>
						</view>
						<view class="todo-tab" :class="{ active: todoFilter === 'doing' }" @tap="todoFilter = 'doing'">
							<text class="todo-tab-text" :class="{ active: todoFilter === 'doing' }">处理中({{ countByStatus('doing') }})</text>
						</view>
						<view class="todo-tab" :class="{ active: todoFilter === 'overdue' }" @tap="todoFilter = 'overdue'">
							<text class="todo-tab-text overdue" :class="{ active: todoFilter === 'overdue' }">已超期({{ countByStatus('overdue') }})</text>
						</view>
						<view class="todo-tab" :class="{ active: todoFilter === 'done' }" @tap="todoFilter = 'done'">
							<text class="todo-tab-text" :class="{ active: todoFilter === 'done' }">已完成({{ countByStatus('done') }})</text>
						</view>
					</view>
					<!-- 待办列表 -->
					<view class="todo-list">
						<view class="todo-item" v-for="t in filteredTodos" :key="t.id" @tap="onTodoTap(t)">
							<view class="todo-left">
								<view class="todo-check" :class="{ done: t.status === 'done' }">
									<SvgIcon v-if="t.status === 'done'" :path="icons.checkSmall" :size="22" color="#ffffff" :strokeWidth="2.5" />
								</view>
							</view>
							<view class="todo-body">
								<text class="todo-title" :class="{ done: t.status === 'done' }">{{ t.title }}</text>
								<view class="todo-meta-row">
									<text class="todo-module">{{ t.module }}</text>
									<text class="todo-type">{{ t.type }}</text>
								</view>
								<view class="todo-meta-row">
									<SvgIcon :path="icons.clock" :size="20" color="#b0b8c8" :strokeWidth="1.5" />
									<text class="todo-time">截止 {{ formatDeadline(t.deadline) }}</text>
								</view>
							</view>
							<view class="todo-right">
								<view class="todo-priority" :style="{ background: todoPriority[t.priority].bg }">
									<text class="todo-priority-text" :style="{ color: todoPriority[t.priority].color }">{{ todoPriority[t.priority].label }}</text>
								</view>
								<view class="todo-status" :style="{ background: todoStatus[t.status].bg }">
									<text class="todo-status-text" :style="{ color: todoStatus[t.status].color }">{{ todoStatus[t.status].label }}</text>
								</view>
							</view>
						</view>
						<view class="todo-empty" v-if="filteredTodos.length === 0">
							<text class="todo-empty-text">暂无待办</text>
						</view>
					</view>
				</view>
			</view>

			<!-- 个人信息卡片 -->
			<view class="card" @tap="activeSection = activeSection === 'info' ? '' : 'info'">
				<view class="card-head">
					<view class="card-icon-wrap" style="background: rgba(43,110,255,0.1);">
						<SvgIcon :path="icons.user" :size="32" color="#2b6eff" :strokeWidth="1.6" />
					</view>
					<text class="card-title">个人信息</text>
					<text class="card-arr" :class="{ open: activeSection === 'info' }">›</text>
				</view>
				<view class="card-body" v-if="activeSection === 'info'" @tap.stop>
					<view class="info-row">
						<text class="info-label">工号</text>
						<text class="info-val highlight">{{ user.empNo }}</text>
					</view>
					<view class="info-row">
						<text class="info-label">姓名</text>
						<text class="info-val">{{ user.name }}</text>
					</view>
					<view class="info-row">
						<text class="info-label">角色</text>
						<text class="info-val">{{ user.role }}</text>
					</view>
					<view class="info-row">
						<text class="info-label">部门</text>
						<text class="info-val">{{ user.dept }}</text>
					</view>
					<view class="info-row">
						<text class="info-label">车间</text>
						<text class="info-val">{{ user.workshop }}</text>
					</view>
					<view class="info-row">
						<text class="info-label">手机</text>
						<text class="info-val">{{ user.phone }}</text>
					</view>
					<view class="info-row">
						<text class="info-label">邮箱</text>
						<text class="info-val">{{ user.email }}</text>
					</view>
					<view class="info-row">
						<text class="info-label">入职日期</text>
						<text class="info-val">{{ user.entryDate }}</text>
					</view>
					<view class="info-row">
						<text class="info-label">技能</text>
						<view class="tags-row">
							<text class="skill-tag" v-for="(s, i) in user.skills" :key="i">{{ s }}</text>
						</view>
					</view>
					<view class="info-row" style="border-bottom: none;">
						<text class="info-label">资质证书</text>
						<view class="tags-row">
							<text class="cert-tag" v-for="(c, i) in user.certifications" :key="i">{{ c }}</text>
						</view>
					</view>
				</view>
			</view>

			<!-- 报工记录 -->
			<view class="card" @tap="activeSection = activeSection === 'report' ? '' : 'report'">
				<view class="card-head">
					<view class="card-icon-wrap" style="background: rgba(16,185,129,0.1);">
						<SvgIcon :path="icons.clipboard" :size="32" color="#10b981" :strokeWidth="1.6" />
					</view>
					<text class="card-title">报工记录</text>
					<text class="card-count">{{ reports.length }}条</text>
					<text class="card-arr" :class="{ open: activeSection === 'report' }">›</text>
				</view>
				<view class="card-body" v-if="activeSection === 'report'" @tap.stop>
					<view class="report-item" v-for="r in reports" :key="r.id">
						<view class="rpt-left">
							<view class="rpt-type-dot" :style="{ background: getTypeColor(r.type) }"></view>
							<view class="rpt-info">
								<text class="rpt-content">{{ r.content }}</text>
								<text class="rpt-meta">{{ r.date }} {{ r.shift }} · {{ r.device }} · {{ r.duration }}</text>
							</view>
						</view>
						<view class="rpt-right">
							<view class="rpt-status" :style="{ background: reportStatus[r.status].bg }">
								<text class="rpt-status-text" :style="{ color: reportStatus[r.status].color }">{{ reportStatus[r.status].label }}</text>
							</view>
							<view class="rpt-score" v-if="r.score > 0">
								<text class="rpt-star" v-for="s in 5" :key="s" :class="{ filled: s <= r.score }">★</text>
							</view>
						</view>
					</view>
				</view>
			</view>

			<!-- 评分记录 -->
			<view class="card" @tap="activeSection = activeSection === 'score' ? '' : 'score'">
				<view class="card-head">
					<view class="card-icon-wrap" style="background: rgba(245,158,11,0.1);">
						<SvgIcon :path="icons.star" :size="32" color="#f59e0b" :strokeWidth="1.6" />
					</view>
					<text class="card-title">月度评分</text>
					<text class="card-arr" :class="{ open: activeSection === 'score' }">›</text>
				</view>
				<view class="card-body" v-if="activeSection === 'score'" @tap.stop>
					<view class="score-item" v-for="s in scores" :key="s.month">
						<view class="sc-left">
							<text class="sc-month">{{ formatMonth(s.month) }}</text>
							<view class="sc-bar-wrap">
								<view class="sc-bar" :style="{ width: (s.score / 5 * 100) + '%', background: getScoreColor(s.label) }"></view>
							</view>
						</view>
						<view class="sc-mid">
							<text class="sc-val" :style="{ color: getScoreColor(s.label) }">{{ s.score }}</text>
							<view class="sc-level-tag" :style="{ background: getScoreBg(s.label) }">
								<text class="sc-level-text" :style="{ color: getScoreColor(s.label) }">{{ s.label }}</text>
							</view>
						</view>
						<view class="sc-right">
							<text class="sc-rank">第{{ s.rank }}名</text>
							<text class="sc-total">/{{ s.total }}人</text>
						</view>
					</view>
				</view>
			</view>

			<!-- 功能菜单 -->
			<view class="menu-section">
				<view class="menu-item" @tap="onMenuTap('style')">
					<view class="menu-icon-wrap" style="background: rgba(139,92,246,0.1);">
						<SvgIcon :path="icons.palette" :size="30" color="#8b5cf6" :strokeWidth="1.6" />
					</view>
					<text class="menu-label">风格设置</text>
					<text class="menu-desc">主题 · 字号 · 布局</text>
					<text class="menu-arr">›</text>
				</view>
				<view class="menu-item" @tap="onMenuTap('system')">
					<view class="menu-icon-wrap" style="background: rgba(6,182,212,0.1);">
						<SvgIcon :path="icons.settings" :size="30" color="#06b6d4" :strokeWidth="1.6" />
					</view>
					<text class="menu-label">系统设置</text>
					<text class="menu-desc">通知 · 缓存 · 版本</text>
					<text class="menu-arr">›</text>
				</view>
				<view class="menu-item" @tap="onMenuTap('help')">
					<view class="menu-icon-wrap" style="background: rgba(43,110,255,0.1);">
						<SvgIcon :path="icons.helpCircle" :size="30" color="#2b6eff" :strokeWidth="1.6" />
					</view>
					<text class="menu-label">帮助反馈</text>
					<text class="menu-desc">常见问题 · 意见反馈</text>
					<text class="menu-arr">›</text>
				</view>
				<view class="menu-item" @tap="onMenuTap('about')">
					<view class="menu-icon-wrap" style="background: rgba(16,185,129,0.1);">
						<SvgIcon :path="icons.info" :size="30" color="#10b981" :strokeWidth="1.6" />
					</view>
					<text class="menu-label">关于系统</text>
					<text class="menu-desc">MES数字工厂 v2.1.0</text>
					<text class="menu-arr">›</text>
				</view>
			</view>

			<!-- 退出登录 -->
			<view class="logout-area">
				<view class="logout-btn" @tap="onLogout">
					<SvgIcon :path="icons.logOut" :size="32" color="#e84d4d" :strokeWidth="1.8" />
					<text class="logout-text">退出登录</text>
				</view>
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
				<view class="nav-item" @tap="goTab('msg')">
					<SvgIcon :path="navIcons.msg" :size="44" color="#7a8599" :strokeWidth="1.6" />
					<text class="nav-label">消息</text>
				</view>
				<view class="nav-item active">
					<SvgIcon :path="navIcons.me" :size="44" color="#2b6eff" :strokeWidth="1.6" />
					<text class="nav-label active">我的</text>
				</view>
			</view>
		</view>

		<!-- ===== 风格设置弹窗 ===== -->
		<view class="mask" v-if="showStylePanel" @tap="showStylePanel = false">
			<view class="panel-popup" @tap.stop>
				<view class="panel-header">
					<text class="panel-title">风格设置</text>
					<view class="panel-close" @tap="showStylePanel = false">
						<text class="panel-close-x">×</text>
					</view>
				</view>
				<scroll-view scroll-y style="max-height: 700rpx;">
					<!-- 系统风格 -->
					<view class="panel-section">
						<text class="panel-sec-title">系统风格</text>
						<view class="style-mode-row">
							<view class="style-mode-item" :class="{ active: styleConfig.mode === m.key }"
								v-for="m in styleModes" :key="m.key" @tap="styleConfig.mode = m.key">
								<view class="style-mode-icon" :class="[m.key]">
									<SvgIcon :path="m.icon" :size="36" :color="styleConfig.mode === m.key ? '#ffffff' : '#3d4a5c'" :strokeWidth="1.6" />
								</view>
								<text class="style-mode-label" :class="{ active: styleConfig.mode === m.key }">{{ m.label }}</text>
							</view>
						</view>
					</view>
					<!-- 主题色 -->
					<view class="panel-section">
						<text class="panel-sec-title">主题色</text>
						<view class="color-grid">
							<view class="color-item" :class="{ active: styleConfig.theme === c.key }"
								v-for="c in themeColors" :key="c.key" @tap="styleConfig.theme = c.key">
								<view class="color-dot" :style="{ background: c.color }"></view>
								<text class="color-name">{{ c.label }}</text>
							</view>
						</view>
					</view>
					<!-- 字号 -->
					<view class="panel-section">
						<text class="panel-sec-title">字号大小</text>
						<view class="size-row">
							<view class="size-item" :class="{ active: styleConfig.fontSize === s }"
								v-for="s in ['small', 'default', 'large']" :key="s" @tap="styleConfig.fontSize = s">
								<text class="size-text" :class="['fs-' + s]">{{ s === 'small' ? '小' : s === 'default' ? '标准' : '大' }}</text>
							</view>
						</view>
					</view>
					<!-- 列表风格 -->
					<view class="panel-section">
						<text class="panel-sec-title">列表风格</text>
						<view class="size-row">
							<view class="size-item" :class="{ active: styleConfig.listStyle === s }"
								v-for="s in ['compact', 'default', 'loose']" :key="s" @tap="styleConfig.listStyle = s">
								<text class="size-text">{{ s === 'compact' ? '紧凑' : s === 'default' ? '标准' : '宽松' }}</text>
							</view>
						</view>
					</view>
				</scroll-view>
				<view class="panel-action">
					<view class="panel-btn" @tap="saveStyle">
						<text class="panel-btn-text">保存设置</text>
					</view>
				</view>
			</view>
		</view>

		<!-- ===== 系统设置弹窗 ===== -->
		<view class="mask" v-if="showSettings" @tap="showSettings = false">
			<view class="panel-popup" @tap.stop>
				<view class="panel-header">
					<text class="panel-title">系统设置</text>
					<view class="panel-close" @tap="showSettings = false">
						<text class="panel-close-x">×</text>
					</view>
				</view>
				<scroll-view scroll-y style="max-height: 700rpx;">
					<view class="setting-item">
						<view class="setting-left">
							<SvgIcon :path="icons.bell" :size="32" color="#2b6eff" :strokeWidth="1.6" />
							<text class="setting-label">消息推送</text>
						</view>
						<switch :checked="sysConfig.pushEnabled" @change="onConfigChange('pushEnabled', $event)" color="#2b6eff" />
					</view>
					<view class="setting-item">
						<view class="setting-left">
							<SvgIcon :path="icons.bellAlert" :size="32" color="#ef4444" :strokeWidth="1.6" />
							<text class="setting-label">报警振动</text>
						</view>
						<switch :checked="sysConfig.vibrate" @change="onConfigChange('vibrate', $event)" color="#2b6eff" />
					</view>
					<view class="setting-item">
						<view class="setting-left">
							<SvgIcon :path="icons.volume" :size="32" color="#f59e0b" :strokeWidth="1.6" />
							<text class="setting-label">声音提醒</text>
						</view>
						<switch :checked="sysConfig.soundEnabled" @change="onConfigChange('soundEnabled', $event)" color="#2b6eff" />
					</view>
					<view class="setting-item" @tap="clearCache">
						<view class="setting-left">
							<SvgIcon :path="icons.trash" :size="32" color="#7a8599" :strokeWidth="1.6" />
							<text class="setting-label">清除缓存</text>
						</view>
						<text class="setting-val">{{ cacheSize }}</text>
					</view>
					<view class="setting-item">
						<view class="setting-left">
							<SvgIcon :path="icons.info" :size="32" color="#10b981" :strokeWidth="1.6" />
							<text class="setting-label">当前版本</text>
						</view>
						<text class="setting-val">v2.1.0</text>
					</view>
					<view class="setting-item" @tap="checkUpdate">
						<view class="setting-left">
							<SvgIcon :path="icons.download" :size="32" color="#8b5cf6" :strokeWidth="1.6" />
							<text class="setting-label">检查更新</text>
						</view>
						<text class="setting-arr">›</text>
					</view>
				</scroll-view>
			</view>
		</view>

		<!-- ===== 退出确认弹窗 ===== -->
		<view class="mask" v-if="showLogoutConfirm" @tap="showLogoutConfirm = false">
			<view class="confirm-popup" @tap.stop>
				<view class="confirm-icon-wrap">
					<SvgIcon :path="icons.alertTriangle" :size="60" color="#e6a817" :strokeWidth="1.6" />
				</view>
				<text class="confirm-title">确认退出登录？</text>
				<text class="confirm-desc">退出后将清除本地登录信息，需要重新登录</text>
				<view class="confirm-btns">
					<view class="confirm-cancel" @tap="showLogoutConfirm = false">
						<text class="confirm-cancel-text">取消</text>
					</view>
					<view class="confirm-ok" @tap="doLogout">
						<text class="confirm-ok-text">确认退出</text>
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
import { NAV_ICONS } from '@/utils/icons.js'
import { USER_INFO, WORK_STATS, WORK_REPORTS, REPORT_STATUS, SCORE_RECORDS, SCORE_LEVELS, MY_TODOS, TODO_PRIORITY, TODO_STATUS } from '@/data/user.js'
import { themeMixin } from '@/utils/theme.js'

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			scrollHeight: 600,
			navIcons: NAV_ICONS,
			user: USER_INFO,
			stats: WORK_STATS,
			reports: WORK_REPORTS,
			reportStatus: REPORT_STATUS,
			scores: SCORE_RECORDS,
			scoreLevels: SCORE_LEVELS,
			todos: JSON.parse(JSON.stringify(MY_TODOS)),
			todoPriority: TODO_PRIORITY,
			todoStatus: TODO_STATUS,
			todoFilter: 'all',
			activeSection: '',  // 'todo' | 'info' | 'report' | 'score' | ''
			showStylePanel: false,
			showSettings: false,
			showLogoutConfirm: false,
			cacheSize: '12.3 MB',
			// 风格设置
			styleConfig: {
				mode: 'light',  // light | dark | auto
				theme: 'blue',
				fontSize: 'default',
				listStyle: 'default',
			},
			styleModes: [
				{ key: 'light', label: '浅色模式', icon: '<circle cx="12" cy="12" r="5"/><line x1="12" y1="1" x2="12" y2="3"/><line x1="12" y1="21" x2="12" y2="23"/><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"/><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"/><line x1="1" y1="12" x2="3" y2="12"/><line x1="21" y1="12" x2="23" y2="12"/><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"/><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"/>' },
				{ key: 'dark',  label: '深色模式', icon: '<path d="M21 12.79A9 9 0 1111.21 3 7 7 0 0021 12.79z"/>' },
				{ key: 'auto',  label: '跟随系统', icon: '<rect x="2" y="3" width="20" height="14" rx="2"/><path d="M8 21h8m-4-4v4"/>' },
			],
			themeColors: [
				{ key: 'blue',   label: '科技蓝', color: '#2b6eff' },
				{ key: 'green',  label: '自然绿', color: '#10b981' },
				{ key: 'purple', label: '优雅紫', color: '#8b5cf6' },
				{ key: 'orange', label: '活力橙', color: '#f59e0b' },
				{ key: 'cyan',   label: '清新青', color: '#06b6d4' },
				{ key: 'red',    label: '热情红', color: '#ef4444' },
			],
			// 系统设置
			sysConfig: {
				pushEnabled: true,
				vibrate: true,
				soundEnabled: false,
			},
			toastText: '',
			toastTimer: null,
			icons: {
				back: '<polyline points="15 18 9 12 15 6"/>',
				settings: '<circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.65 1.65 0 00.33 1.82l.06.06a2 2 0 010 2.83 2 2 0 01-2.83 0l-.06-.06a1.65 1.65 0 00-1.82-.33 1.65 1.65 0 00-1 1.51V21a2 2 0 01-2 2 2 2 0 01-2-2v-.09A1.65 1.65 0 009 19.4a1.65 1.65 0 00-1.82.33l-.06.06a2 2 0 01-2.83 0 2 2 0 010-2.83l.06-.06A1.65 1.65 0 004.68 15a1.65 1.65 0 00-1.51-1H3a2 2 0 01-2-2 2 2 0 012-2h.09A1.65 1.65 0 004.6 9a1.65 1.65 0 00-.33-1.82l-.06-.06a2 2 0 010-2.83 2 2 0 012.83 0l.06.06A1.65 1.65 0 009 4.68a1.65 1.65 0 001-1.51V3a2 2 0 012-2 2 2 0 012 2v.09a1.65 1.65 0 001 1.51 1.65 1.65 0 001.82-.33l.06-.06a2 2 0 012.83 0 2 2 0 010 2.83l-.06.06A1.65 1.65 0 0019.4 9a1.65 1.65 0 001.51 1H21a2 2 0 012 2 2 2 0 01-2 2h-.09a1.65 1.65 0 00-1.51 1z"/>',
				shield: '<path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/>',
				user: '<path d="M20 21v-2a4 4 0 00-4-4H8a4 4 0 00-4 4v2"/><circle cx="12" cy="7" r="4"/>',
				clipboard: '<path d="M16 4h2a2 2 0 012 2v14a2 2 0 01-2 2H6a2 2 0 01-2-2V6a2 2 0 012-2h2"/><rect x="8" y="2" width="8" height="4" rx="1"/>',
				star: '<polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"/>',
				palette: '<circle cx="13.5" cy="6.5" r="1.5"/><circle cx="17.5" cy="10.5" r="1.5"/><circle cx="8.5" cy="7.5" r="1.5"/><circle cx="6.5" cy="12" r="1.5"/><path d="M12 2C6.5 2 2 6.5 2 12s4.5 10 10 10c.93 0 1.5-.67 1.5-1.5 0-.39-.15-.74-.39-1.04-.24-.3-.39-.65-.39-1.04 0-.83.67-1.5 1.5-1.5H16c3.31 0 6-2.69 6-6 0-5.17-4.36-8.92-10-8.92z"/>',
				helpCircle: '<circle cx="12" cy="12" r="10"/><path d="M9.09 9a3 3 0 015.83 1c0 2-3 3-3 3"/><line x1="12" y1="17" x2="12.01" y2="17"/>',
				info: '<circle cx="12" cy="12" r="10"/><line x1="12" y1="16" x2="12" y2="12"/><line x1="12" y1="8" x2="12.01" y2="8"/>',
				logOut: '<path d="M9 21H5a2 2 0 01-2-2V5a2 2 0 012-2h4"/><polyline points="16 17 21 12 16 7"/><line x1="21" y1="12" x2="9" y2="12"/>',
				bell: '<path d="M18 8A6 6 0 006 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 01-3.46 0"/>',
				bellAlert: '<path d="M18 8A6 6 0 006 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 01-3.46 0"/><line x1="12" y1="2" x2="12" y2="4"/>',
				volume: '<polygon points="11 5 6 9 2 9 2 15 6 15 11 19 11 5"/><path d="M15.54 8.46a5 5 0 010 7.07"/><path d="M19.07 4.93a10 10 0 010 14.14"/>',
				trash: '<polyline points="3 6 5 6 21 6"/><path d="M19 6v14a2 2 0 01-2 2H7a2 2 0 01-2-2V6m3 0V4a2 2 0 012-2h4a2 2 0 012 2v2"/>',
				download: '<path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/>',
				alertTriangle: '<path d="M10.29 3.86L1.82 18a2 2 0 001.71 3h16.94a2 2 0 001.71-3L13.71 3.86a2 2 0 00-3.42 0z"/><line x1="12" y1="9" x2="12" y2="13"/><line x1="12" y1="17" x2="12.01" y2="17"/>',
				checkSquare: '<polyline points="9 11 12 14 22 4"/><path d="M21 12v7a2 2 0 01-2 2H5a2 2 0 01-2-2V5a2 2 0 012-2h11"/>',
				checkSmall: '<polyline points="20 6 9 17 4 12"/>',
				clock: '<circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>',
			},
		}
	},
	computed: {
		pendingTodoCount() {
			return this.todos.filter(t => t.status === 'pending' || t.status === 'doing' || t.status === 'overdue').length
		},
		filteredTodos() {
			if (this.todoFilter === 'all') return this.todos
			return this.todos.filter(t => t.status === this.todoFilter)
		},
		themeClass() {
			if (this.styleConfig.mode === 'dark') return 'dark-theme'
			if (this.styleConfig.mode === 'auto') {
				// 跟随系统：检测系统深色模式
				try {
					const sys = uni.getSystemInfoSync()
					if (sys.theme === 'dark' || (sys.osTheme && sys.osTheme === 'dark')) {
						return 'dark-theme'
					}
				} catch(e) {}
			}
			return ''
		},
	},
	onLoad() {
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		// 头部: statusBar + topAction(44px) + profileCard(~90px) + statsRow(~50px) + padding(~14px)
		const headerPx = this.statusBarHeight + 44 + 90 + 50 + 14
		const navPx = 50 // 底部导航
		this.scrollHeight = sys.windowHeight - headerPx - navPx
		// 同步系统设置到全局
		this.syncConfigToGlobal()
		// 从本地存储读取风格设置
		try {
			const savedStyle = uni.getStorageSync('styleConfig')
			if (savedStyle) {
				this.styleConfig = JSON.parse(savedStyle)
			}
		} catch(e) {}
	},
	methods: {
		countByStatus(status) {
			return this.todos.filter(t => t.status === status).length
		},
		formatDeadline(dl) {
			if (!dl) return ''
			// 简化：只展示月-日 时:分
			const parts = dl.split(' ')
			if (parts.length < 2) return dl
			const d = parts[0].split('-')
			return d[1] + '-' + d[2] + ' ' + parts[1]
		},
		onTodoTap(todo) {
			// 触发提醒
			this.triggerAlert(todo.priority)
			if (todo.route) {
				uni.navigateTo({
					url: todo.route,
					fail: () => { this.showToast('页面跳转失败') }
				})
			} else {
				this.showToast('「' + todo.title + '」功能开发中')
			}
		},
		triggerAlert(level) {
			if (this.sysConfig.vibrate) {
				if (level === 'urgent' || level === 'critical') {
					uni.vibrateLong({ fail: () => {} })
				} else {
					uni.vibrateShort({ fail: () => {} })
				}
			}
			if (this.sysConfig.soundEnabled) {
				try {
					const audio = uni.createInnerAudioContext()
					audio.src = '/static/alert.mp3'
					audio.play()
					setTimeout(() => { audio.destroy() }, 2000)
				} catch(e) {}
			}
		},
		getTypeColor(type) {
			const map = {
				'设备维修': '#2b6eff',
				'日常保养': '#10b981',
				'故障维修': '#ef4444',
				'设备点检': '#06b6d4',
				'技术支持': '#8b5cf6',
				'紧急维修': '#e84d4d',
				'换刀作业': '#f59e0b',
			}
			return map[type] || '#7a8599'
		},
		getScoreColor(label) {
			return this.scoreLevels[label] ? this.scoreLevels[label].color : '#7a8599'
		},
		getScoreBg(label) {
			return this.scoreLevels[label] ? this.scoreLevels[label].bg : 'rgba(122,133,153,0.1)'
		},
		formatMonth(m) {
			const parts = m.split('-')
			return parts[0] + '年' + parseInt(parts[1]) + '月'
		},
		onMenuTap(type) {
			switch (type) {
				case 'style':
					this.showStylePanel = true
					break
				case 'system':
					this.showSettings = true
					break
				case 'help':
					this.showToast('帮助反馈功能开发中')
					break
				case 'about':
					this.showToast('MES数字工厂 v2.1.0')
					break
			}
		},
		saveStyle() {
			this.showStylePanel = false
			// 保存到本地存储
			try {
				uni.setStorageSync('styleConfig', JSON.stringify(this.styleConfig))
			} catch(e) {}
			// 同步到全局 globalData
			const app = getApp()
			app.globalData = app.globalData || {}
			app.globalData.styleConfig = { ...this.styleConfig }
			// 立即刷新当前页面的主题状态（themeMixin 中的 isDarkTheme）
			const mode = this.styleConfig.mode
			if (mode === 'dark') {
				this.isDarkTheme = true
			} else if (mode === 'auto') {
				try {
					const sys = uni.getSystemInfoSync()
					this.isDarkTheme = sys.theme === 'dark' || (sys.osTheme && sys.osTheme === 'dark')
				} catch(e) { this.isDarkTheme = false }
			} else {
				this.isDarkTheme = false
			}
			// 更新 Android 底部导航栏颜色
			// #ifdef APP-PLUS
			try {
				if (plus.android) {
					const Color = plus.android.importClass('android.graphics.Color')
					const main = plus.android.runtimeMainActivity()
					const win = main.getWindow()
					if (win) win.setNavigationBarColor(Color.parseColor(this.isDarkTheme ? '#0f172a' : '#FFFFFF'))
				}
			} catch(e) {}
			// #endif
			const modeLabel = this.styleModes.find(m => m.key === mode)
			this.showToast('已切换为' + (modeLabel ? modeLabel.label : '默认模式'))
		},
		onConfigChange(key, e) {
			this.sysConfig[key] = e.detail.value
			this.syncConfigToGlobal()
			// 演示效果
			if (key === 'vibrate' && e.detail.value) {
				uni.vibrateShort({ fail: () => {} })
				this.showToast('振动已开启，消息/待办将触发振动')
			}
			if (key === 'soundEnabled' && e.detail.value) {
				this.showToast('声音已开启，消息/待办将触发提示音')
			}
		},
		clearCache() {
			this.cacheSize = '0 MB'
			this.showToast('缓存已清除')
		},
		checkUpdate() {
			this.showToast('当前已是最新版本')
		},
		onLogout() {
			this.showLogoutConfirm = true
		},
		doLogout() {
			this.showLogoutConfirm = false
			this.showToast('正在退出...')
			setTimeout(() => {
				uni.redirectTo({ url: '/pages/login/login' })
			}, 800)
		},
		goBack() {
			uni.navigateBack({ delta: 1, fail: () => { uni.redirectTo({ url: '/pages/home/home' }) } })
		},
		goTab(tab) {
			if (tab === 'home') {
				uni.redirectTo({ url: '/pages/home/home' })
			} else if (tab === 'qa') {
				uni.redirectTo({ url: '/pages/qa/qa' })
			} else if (tab === 'msg') {
				uni.redirectTo({ url: '/pages/message/index' })
			}
		},
		goHomeWithSheet() {
			const app = getApp()
			app.globalData = app.globalData || {}
			app.globalData.openSheet = true
			uni.redirectTo({ url: '/pages/home/home' })
		},
		syncConfigToGlobal() {
			const app = getApp()
			app.globalData = app.globalData || {}
			app.globalData.sysConfig = { ...this.sysConfig }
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

/* ===== 顶部头像区域 ===== */
.profile-header {
	background: linear-gradient(135deg, #2b6eff 0%, #1a4fd4 100%);
	position: relative; overflow: hidden; padding-bottom: 28rpx;
}
.header-bubbles { position: absolute; top: 0; left: 0; right: 0; bottom: 0; pointer-events: none; }
.hb { position: absolute; border-radius: 50%; background: rgba(255,255,255,0.06); }
.hb1 { width: 240rpx; height: 240rpx; top: -60rpx; right: -40rpx; }
.hb2 { width: 180rpx; height: 180rpx; bottom: -20rpx; left: -30rpx; }
.hb3 { width: 100rpx; height: 100rpx; top: 40%; left: 65%; }

.top-action {
	height: 88rpx; display: flex; align-items: center; justify-content: space-between;
	padding: 0 24rpx; position: relative; z-index: 2;
}
.back-btn { width: 72rpx; height: 72rpx; display: flex; align-items: center; justify-content: center; }
.top-title { font-size: 34rpx; font-weight: 700; color: #ffffff; }
.setting-btn { width: 72rpx; height: 72rpx; display: flex; align-items: center; justify-content: center; }

/* 头像卡片 */
.profile-card {
	display: flex; flex-direction: row; align-items: center;
	padding: 16rpx 36rpx 24rpx; position: relative; z-index: 2;
}
.avatar-wrap { position: relative; margin-right: 28rpx; }
.avatar {
	width: 112rpx; height: 112rpx; border-radius: 56rpx;
	background: rgba(255,255,255,0.2); border: 4rpx solid rgba(255,255,255,0.4);
	display: flex; align-items: center; justify-content: center;
}
.avatar-text { font-size: 48rpx; font-weight: 700; color: #ffffff; }
.online-dot {
	position: absolute; bottom: 4rpx; right: 4rpx;
	width: 24rpx; height: 24rpx; border-radius: 12rpx;
	background: #10b981; border: 4rpx solid #2b6eff;
}
.user-main { flex: 1; }
.user-name { font-size: 36rpx; font-weight: 700; color: #ffffff; display: block; }
.role-tag {
	display: inline-flex; flex-direction: row; align-items: center;
	background: rgba(255,255,255,0.15); border-radius: 20rpx;
	padding: 4rpx 16rpx; margin-top: 8rpx;
}
.role-text { font-size: 22rpx; color: #ffffff; font-weight: 500; margin-left: 6rpx; }
.dept-row { margin-top: 8rpx; }
.dept-text { font-size: 24rpx; color: rgba(255,255,255,0.75); }

/* 统计行 */
.stats-row {
	display: flex; flex-direction: row; align-items: center;
	background: rgba(255,255,255,0.12); border-radius: 20rpx;
	margin: 0 28rpx; padding: 20rpx 0; position: relative; z-index: 2;
}
.stat-box { flex: 1; display: flex; flex-direction: column; align-items: center; }
.stat-val { font-size: 36rpx; font-weight: 700; color: #ffffff; }
.stat-lbl { font-size: 20rpx; color: rgba(255,255,255,0.7); margin-top: 4rpx; }
.stat-divider { width: 1rpx; height: 48rpx; background: rgba(255,255,255,0.2); }

/* ===== 内容区 ===== */
.scroll-area { position: relative; }

/* 卡片 */
.card {
	background: #ffffff; border-radius: 24rpx; margin: 20rpx 24rpx 0;
	border: 1rpx solid rgba(0,0,0,0.06); box-shadow: 0 4rpx 24rpx rgba(0,0,0,0.04);
	overflow: hidden;
}
.card-head {
	display: flex; flex-direction: row; align-items: center; padding: 24rpx 28rpx;
}
.card-icon-wrap {
	width: 56rpx; height: 56rpx; border-radius: 14rpx;
	display: flex; align-items: center; justify-content: center; margin-right: 16rpx;
}
.card-title { font-size: 28rpx; font-weight: 700; color: #1a2233; flex: 1; }
.card-count { font-size: 22rpx; color: #7a8599; margin-right: 8rpx; }
.card-arr { font-size: 36rpx; color: #b0b8c8; transition: transform 0.2s; }
.card-arr.open { transform: rotate(90deg); }

/* 卡片展开内容 */
.card-body { padding: 0 28rpx 24rpx; border-top: 1rpx solid rgba(0,0,0,0.04); }

/* 个人信息 */
.info-row {
	display: flex; flex-direction: row; align-items: flex-start; padding: 18rpx 0;
	border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.info-label { font-size: 24rpx; color: #7a8599; width: 140rpx; flex-shrink: 0; padding-top: 4rpx; }
.info-val { font-size: 26rpx; color: #1a2233; font-weight: 500; flex: 1; }
.info-val.highlight { color: #2b6eff; font-weight: 600; }
.tags-row { display: flex; flex-direction: row; flex-wrap: wrap; flex: 1; }
.skill-tag {
	font-size: 22rpx; color: #2b6eff; background: rgba(43,110,255,0.08);
	padding: 6rpx 16rpx; border-radius: 8rpx; margin: 0 10rpx 8rpx 0;
}
.cert-tag {
	font-size: 22rpx; color: #f59e0b; background: rgba(245,158,11,0.08);
	padding: 6rpx 16rpx; border-radius: 8rpx; margin: 0 10rpx 8rpx 0;
}

/* 报工记录 */
.report-item {
	display: flex; flex-direction: row; align-items: flex-start; justify-content: space-between;
	padding: 20rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.report-item:last-child { border-bottom: none; }
.rpt-left { display: flex; flex-direction: row; flex: 1; overflow: hidden; }
.rpt-type-dot { width: 10rpx; height: 10rpx; border-radius: 5rpx; margin-top: 14rpx; margin-right: 12rpx; flex-shrink: 0; }
.rpt-info { flex: 1; overflow: hidden; }
.rpt-content { font-size: 26rpx; color: #1a2233; font-weight: 500; display: block; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.rpt-meta { font-size: 20rpx; color: #7a8599; display: block; margin-top: 6rpx; }
.rpt-right { display: flex; flex-direction: column; align-items: flex-end; margin-left: 16rpx; flex-shrink: 0; }
.rpt-status { padding: 4rpx 14rpx; border-radius: 8rpx; }
.rpt-status-text { font-size: 20rpx; font-weight: 600; }
.rpt-score { display: flex; flex-direction: row; margin-top: 8rpx; }
.rpt-star { font-size: 20rpx; color: #e2e6ed; }
.rpt-star.filled { color: #f59e0b; }

/* 评分记录 */
.score-item {
	display: flex; flex-direction: row; align-items: center;
	padding: 20rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.score-item:last-child { border-bottom: none; }
.sc-left { flex: 1; }
.sc-month { font-size: 24rpx; color: #3d4a5c; font-weight: 500; display: block; }
.sc-bar-wrap { height: 10rpx; background: #f0f2f5; border-radius: 5rpx; margin-top: 10rpx; overflow: hidden; }
.sc-bar { height: 10rpx; border-radius: 5rpx; transition: width 0.3s; }
.sc-mid { display: flex; flex-direction: column; align-items: center; margin: 0 20rpx; min-width: 80rpx; }
.sc-val { font-size: 32rpx; font-weight: 700; }
.sc-level-tag { padding: 2rpx 12rpx; border-radius: 6rpx; margin-top: 4rpx; }
.sc-level-text { font-size: 18rpx; font-weight: 600; }
.sc-right { display: flex; flex-direction: row; align-items: baseline; }
.sc-rank { font-size: 24rpx; color: #1a2233; font-weight: 600; }
.sc-total { font-size: 20rpx; color: #b0b8c8; }

/* ===== 功能菜单 ===== */
.menu-section {
	background: #ffffff; border-radius: 24rpx; margin: 20rpx 24rpx 0;
	border: 1rpx solid rgba(0,0,0,0.06); box-shadow: 0 4rpx 24rpx rgba(0,0,0,0.04);
	overflow: hidden;
}
.menu-item {
	display: flex; flex-direction: row; align-items: center;
	padding: 24rpx 28rpx; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.menu-item:last-child { border-bottom: none; }
.menu-icon-wrap {
	width: 56rpx; height: 56rpx; border-radius: 14rpx;
	display: flex; align-items: center; justify-content: center; margin-right: 16rpx;
}
.menu-label { font-size: 28rpx; color: #1a2233; font-weight: 600; }
.menu-desc { font-size: 22rpx; color: #b0b8c8; margin-left: 12rpx; flex: 1; }
.menu-arr { font-size: 32rpx; color: #b0b8c8; }

/* 退出登录 */
.logout-area { padding: 32rpx 24rpx 0; }
.logout-btn {
	height: 88rpx; border-radius: 44rpx; background: #ffffff;
	border: 2rpx solid rgba(232,77,77,0.2);
	display: flex; flex-direction: row; align-items: center; justify-content: center;
	box-shadow: 0 4rpx 24rpx rgba(232,77,77,0.08);
}
.logout-text { font-size: 28rpx; font-weight: 600; color: #e84d4d; margin-left: 12rpx; }

/* ===== 弹窗通用 ===== */
.mask {
	position: fixed; top: 0; left: 0; right: 0; bottom: 0;
	background: rgba(0,0,0,0.45); display: flex; align-items: flex-end; z-index: 999;
}
.panel-popup {
	width: 100%; background: #ffffff; border-radius: 32rpx 32rpx 0 0;
	padding: 0 36rpx 40rpx; max-height: 80vh;
}
.panel-header {
	display: flex; flex-direction: row; align-items: center; justify-content: space-between;
	padding: 32rpx 0 20rpx; border-bottom: 1rpx solid rgba(0,0,0,0.06);
}
.panel-title { font-size: 30rpx; font-weight: 700; color: #1a2233; }
.panel-close { width: 56rpx; height: 56rpx; display: flex; align-items: center; justify-content: center; }
.panel-close-x { font-size: 40rpx; color: #7a8599; }

/* 风格设置 */
.panel-section { padding: 24rpx 0 0; }
.panel-sec-title { font-size: 24rpx; color: #7a8599; font-weight: 600; display: block; margin-bottom: 16rpx; }
.color-grid { display: flex; flex-direction: row; flex-wrap: wrap; }
.color-item {
	display: flex; flex-direction: column; align-items: center;
	width: 33.33%; margin-bottom: 20rpx;
}
.color-item.active .color-dot { border: 4rpx solid #1a2233; transform: scale(1.15); }
.color-dot { width: 56rpx; height: 56rpx; border-radius: 28rpx; margin-bottom: 8rpx; border: 4rpx solid transparent; }
.color-name { font-size: 22rpx; color: #3d4a5c; }
.size-row { display: flex; flex-direction: row; }
.size-item {
	flex: 1; height: 72rpx; border-radius: 14rpx; background: #f5f7fa;
	display: flex; align-items: center; justify-content: center;
	margin-right: 16rpx; border: 2rpx solid transparent;
}
.size-item:last-child { margin-right: 0; }
.size-item.active { background: rgba(43,110,255,0.08); border-color: #2b6eff; }
.size-text { font-size: 26rpx; color: #3d4a5c; font-weight: 500; }
.size-item.active .size-text { color: #2b6eff; font-weight: 600; }
.fs-small { font-size: 22rpx; }
.fs-default { font-size: 26rpx; }
.fs-large { font-size: 30rpx; }
.panel-action { padding: 24rpx 0 0; }
.panel-btn {
	height: 88rpx; border-radius: 44rpx;
	background: linear-gradient(135deg, #2b6eff, #1a4fd4);
	display: flex; align-items: center; justify-content: center;
}
.panel-btn-text { font-size: 28rpx; font-weight: 700; color: #ffffff; }

/* 系统设置 */
.setting-item {
	display: flex; flex-direction: row; align-items: center; justify-content: space-between;
	padding: 24rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.setting-item:last-child { border-bottom: none; }
.setting-left { display: flex; flex-direction: row; align-items: center; }
.setting-label { font-size: 28rpx; color: #1a2233; font-weight: 500; margin-left: 16rpx; }
.setting-val { font-size: 24rpx; color: #7a8599; }
.setting-arr { font-size: 32rpx; color: #b0b8c8; }

/* 退出确认 */
.confirm-popup {
	width: 600rpx; background: #ffffff; border-radius: 28rpx;
	padding: 48rpx 40rpx 36rpx; position: absolute;
	top: 50%; left: 50%; transform: translate(-50%, -50%);
	display: flex; flex-direction: column; align-items: center;
}
.confirm-icon-wrap { margin-bottom: 16rpx; }
.confirm-title { font-size: 32rpx; font-weight: 700; color: #1a2233; margin-bottom: 12rpx; }
.confirm-desc { font-size: 24rpx; color: #7a8599; text-align: center; line-height: 1.5; margin-bottom: 32rpx; }
.confirm-btns { display: flex; flex-direction: row; width: 100%; }
.confirm-cancel {
	flex: 1; height: 80rpx; border-radius: 40rpx; background: #f5f7fa;
	display: flex; align-items: center; justify-content: center; margin-right: 16rpx;
}
.confirm-cancel-text { font-size: 28rpx; color: #7a8599; font-weight: 600; }
.confirm-ok {
	flex: 1; height: 80rpx; border-radius: 40rpx;
	background: linear-gradient(135deg, #e84d4d, #dc2626);
	display: flex; align-items: center; justify-content: center;
}
.confirm-ok-text { font-size: 28rpx; color: #ffffff; font-weight: 700; }

/* ===== 我的待办 ===== */
.todo-tabs {
	display: flex; flex-direction: row; flex-wrap: wrap; margin-bottom: 16rpx; padding-top: 16rpx;
}
.todo-tab {
	padding: 8rpx 20rpx; border-radius: 24rpx; background: #f5f7fa;
	margin: 0 10rpx 10rpx 0;
}
.todo-tab.active { background: rgba(43,110,255,0.1); }
.todo-tab-text { font-size: 22rpx; color: #7a8599; font-weight: 500; }
.todo-tab-text.active { color: #2b6eff; font-weight: 600; }
.todo-tab-text.overdue { color: #ef4444; }

.todo-list { }
.todo-item {
	display: flex; flex-direction: row; align-items: flex-start;
	padding: 20rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.todo-item:last-child { border-bottom: none; }
.todo-left { margin-right: 16rpx; padding-top: 4rpx; }
.todo-check {
	width: 36rpx; height: 36rpx; border-radius: 8rpx;
	border: 2rpx solid #d0d5dd; display: flex; align-items: center; justify-content: center;
}
.todo-check.done { background: #10b981; border-color: #10b981; }
.todo-body { flex: 1; overflow: hidden; }
.todo-title { font-size: 26rpx; color: #1a2233; font-weight: 600; display: block; line-height: 1.4; }
.todo-title.done { color: #b0b8c8; text-decoration: line-through; }
.todo-meta-row { display: flex; flex-direction: row; align-items: center; margin-top: 6rpx; }
.todo-module {
	font-size: 20rpx; color: #2b6eff; background: rgba(43,110,255,0.06);
	padding: 2rpx 10rpx; border-radius: 6rpx; margin-right: 8rpx;
}
.todo-type { font-size: 20rpx; color: #7a8599; }
.todo-time { font-size: 20rpx; color: #b0b8c8; margin-left: 4rpx; }
.todo-right { display: flex; flex-direction: column; align-items: flex-end; margin-left: 12rpx; flex-shrink: 0; }
.todo-priority { padding: 2rpx 12rpx; border-radius: 6rpx; margin-bottom: 6rpx; }
.todo-priority-text { font-size: 18rpx; font-weight: 600; }
.todo-status { padding: 2rpx 12rpx; border-radius: 6rpx; }
.todo-status-text { font-size: 18rpx; font-weight: 600; }
.todo-empty { padding: 40rpx 0; display: flex; align-items: center; justify-content: center; }
.todo-empty-text { font-size: 24rpx; color: #b0b8c8; }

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

/* 系统风格选择 */
.style-mode-row { display: flex; flex-direction: row; justify-content: space-between; }
.style-mode-item {
	flex: 1; display: flex; flex-direction: column; align-items: center;
	padding: 16rpx 0; margin-right: 16rpx; border-radius: 18rpx;
	border: 2rpx solid rgba(0,0,0,0.06); background: #f8fafc;
}
.style-mode-item:last-child { margin-right: 0; }
.style-mode-item.active { border-color: #2b6eff; background: rgba(43,110,255,0.04); }
.style-mode-icon {
	width: 72rpx; height: 72rpx; border-radius: 36rpx;
	display: flex; align-items: center; justify-content: center;
	margin-bottom: 8rpx; background: #e8ecf0;
}
.style-mode-icon.light { background: linear-gradient(135deg, #fbbf24, #f59e0b); }
.style-mode-icon.dark { background: linear-gradient(135deg, #334155, #1e293b); }
.style-mode-icon.auto { background: linear-gradient(135deg, #2b6eff, #1a4fd4); }
.style-mode-item.active .style-mode-icon.light { box-shadow: 0 4rpx 16rpx rgba(245,158,11,0.4); }
.style-mode-item.active .style-mode-icon.dark { box-shadow: 0 4rpx 16rpx rgba(30,41,59,0.4); }
.style-mode-item.active .style-mode-icon.auto { box-shadow: 0 4rpx 16rpx rgba(43,110,255,0.4); }
.style-mode-label { font-size: 22rpx; color: #7a8599; font-weight: 500; }
.style-mode-label.active { color: #2b6eff; font-weight: 600; }

/* ===== 深色主题 ===== */
.page.dark-theme { background: #0f172a; }
.dark-theme .profile-header {
	background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%);
}
.dark-theme .stats-row { background: rgba(255,255,255,0.06); }
.dark-theme .card {
	background: #1e293b; border-color: rgba(255,255,255,0.06);
	box-shadow: 0 4rpx 24rpx rgba(0,0,0,0.3);
}
.dark-theme .card-title { color: #e2e8f0; }
.dark-theme .card-count { color: #94a3b8; }
.dark-theme .card-arr { color: #64748b; }
.dark-theme .card-body { border-top-color: rgba(255,255,255,0.06); }
.dark-theme .info-row { border-bottom-color: rgba(255,255,255,0.06); }
.dark-theme .info-label { color: #94a3b8; }
.dark-theme .info-val { color: #e2e8f0; }
.dark-theme .rpt-content { color: #e2e8f0; }
.dark-theme .rpt-meta { color: #94a3b8; }
.dark-theme .report-item { border-bottom-color: rgba(255,255,255,0.06); }
.dark-theme .score-item { border-bottom-color: rgba(255,255,255,0.06); }
.dark-theme .score-name { color: #e2e8f0; }
.dark-theme .score-meta { color: #94a3b8; }
.dark-theme .menu-section {
	background: #1e293b; border-color: rgba(255,255,255,0.06);
	box-shadow: 0 4rpx 24rpx rgba(0,0,0,0.3);
}
.dark-theme .menu-item { border-bottom-color: rgba(255,255,255,0.06); }
.dark-theme .menu-label { color: #e2e8f0; }
.dark-theme .menu-desc { color: #64748b; }
.dark-theme .menu-arr { color: #64748b; }
.dark-theme .logout-btn {
	background: #1e293b; border-color: rgba(232,77,77,0.3);
	box-shadow: 0 4rpx 24rpx rgba(232,77,77,0.12);
}
.dark-theme .tab-text { color: #94a3b8; }
.dark-theme .tab-text.active { color: #2b6eff; }
.dark-theme .todo-title { color: #e2e8f0; }
.dark-theme .todo-module { color: #94a3b8; }
.dark-theme .todo-type { color: #94a3b8; }
.dark-theme .todo-deadline-text { color: #94a3b8; }
.dark-theme .todo-item { border-bottom-color: rgba(255,255,255,0.06); }
.dark-theme .todo-empty-text { color: #64748b; }
.dark-theme .nav-bg {
	background: rgba(15,23,42,0.95); border-top-color: rgba(255,255,255,0.06);
	box-shadow: 0 -4rpx 32rpx rgba(0,0,0,0.2);
}
.dark-theme .nav-label { color: #94a3b8; }
/* 弹窗深色 */
.dark-theme .panel-popup {
	background: #1e293b;
}
.dark-theme .panel-header { border-bottom-color: rgba(255,255,255,0.06); }
.dark-theme .panel-close-x { color: #94a3b8; }
.dark-theme .color-name { color: #94a3b8; }
.dark-theme .panel-title { color: #e2e8f0; }
.dark-theme .panel-sec-title { color: #94a3b8; }
.dark-theme .style-mode-item {
	border-color: rgba(255,255,255,0.08); background: #0f172a;
}
.dark-theme .style-mode-item.active {
	border-color: #2b6eff; background: rgba(43,110,255,0.1);
}
.dark-theme .style-mode-label { color: #94a3b8; }
.dark-theme .size-item { border-color: rgba(255,255,255,0.08); background: #0f172a; }
.dark-theme .size-item.active { border-color: #2b6eff; background: rgba(43,110,255,0.1); }
.dark-theme .size-text { color: #94a3b8; }
.dark-theme .setting-item { border-bottom-color: rgba(255,255,255,0.06); }
.dark-theme .setting-label { color: #e2e8f0; }
.dark-theme .setting-desc { color: #64748b; }
.dark-theme .setting-val { color: #94a3b8; }
.dark-theme .settings-popup { background: #1e293b; }

/* Toast */
.toast {
	position: fixed; left: 50%; transform: translateX(-50%);
	background: rgba(0,0,0,0.72); border-radius: 16rpx; padding: 16rpx 40rpx; z-index: 9999;
}
.toast-text { font-size: 26rpx; color: #ffffff; }
</style>
