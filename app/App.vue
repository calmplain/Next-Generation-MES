<script>
	export default {
		globalData: {
			styleConfig: { mode: 'light', theme: 'blue', fontSize: 'default', listStyle: 'default' },
			sysConfig: { pushEnabled: true, vibrate: true, soundEnabled: false },
		},
		onLaunch: function() {
			console.log('App Launch')
			this.loadTheme()
			this.setAndroidNavBar()
			setTimeout(() => this.setAndroidNavBar(), 300)
		},
		onShow: function() {
			console.log('App Show')
			this.setAndroidNavBar()
		},
		onHide: function() {
			console.log('App Hide')
		},
		methods: {
			loadTheme() {
				try {
					const saved = uni.getStorageSync('styleConfig')
					if (saved) {
						this.globalData.styleConfig = JSON.parse(saved)
					}
				} catch(e) {}
			},
			setAndroidNavBar() {
				// #ifdef APP-PLUS
				try {
					if (typeof plus !== 'undefined' && plus.android) {
						var Color = plus.android.importClass('android.graphics.Color')
						var main = plus.android.runtimeMainActivity()
						var win = main.getWindow()
						var isDark = this.globalData.styleConfig && this.globalData.styleConfig.mode === 'dark'
						var navColor = isDark ? '#0f172a' : '#FFFFFF'
						if (win) win.setNavigationBarColor(Color.parseColor(navColor))
					}
				} catch (e) {
					console.log('setNavigationBarColor:', e)
				}
				// #endif
			}
		}
	}
</script>

<style>
	/* 全局 box-sizing：与原始 HTML 保持一致，border/padding 包含在宽度内 */
	*,
	*::before,
	*::after {
		box-sizing: border-box;
		margin: 0;
		padding: 0;
	}

	/* 全局：整应用底部不留灰条，全部由页面控制 */
	page,
	html,
	body {
		background-color: #FFFFFF !important;
		min-height: 100%;
		height: 100%;
	}
	#app {
		background-color: #FFFFFF !important;
		min-height: 100%;
		height: 100%;
	}

	/* ===== 全局深色主题覆盖（所有页面共享） ===== */
	/* 页面背景 */
	.dark-theme { background: #0f172a !important; }

	/* 通用顶部栏 */
	.dark-theme .top-bar { background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%) !important; }

	/* 通用卡片 */
	.dark-theme .card,
	.dark-theme .section-card,
	.dark-theme .form-card {
		background: #1e293b !important;
		border-color: rgba(255,255,255,0.06) !important;
		box-shadow: 0 4rpx 24rpx rgba(0,0,0,0.3) !important;
	}

	/* 通用标题文字 */
	.dark-theme .card-title,
	.dark-theme .section-title,
	.dark-theme .form-label,
	.dark-theme .detail-label { color: #e2e8f0 !important; }

	/* 通用正文文字 */
	.dark-theme .card-desc,
	.dark-theme .detail-val,
	.dark-theme .form-val,
	.dark-theme .info-val { color: #cbd5e1 !important; }

	/* 通用副文本 */
	.dark-theme .card-count,
	.dark-theme .info-label,
	.dark-theme .menu-desc,
	.dark-theme .hint-text { color: #94a3b8 !important; }

	/* 通用输入框 */
	.dark-theme input,
	.dark-theme textarea,
	.dark-theme .input-field,
	.dark-theme .uni-input-input {
		color: #e2e8f0 !important;
		background: #0f172a !important;
	}

	/* 通用分割线/边框 */
	.dark-theme .card-body,
	.dark-theme .info-row,
	.dark-theme .menu-item,
	.dark-theme .report-item,
	.dark-theme .score-item,
	.dark-theme .setting-item,
	.dark-theme .todo-item {
		border-color: rgba(255,255,255,0.06) !important;
	}

	/* 底部导航栏 */
	.dark-theme .nav-bg {
		background: #0f172a !important;
		border-top-color: rgba(255,255,255,0.06) !important;
		box-shadow: 0 -4rpx 32rpx rgba(0,0,0,0.2) !important;
	}
	.dark-theme .nav-label { color: #94a3b8 !important; }

	/* 通用弹窗 */
	.dark-theme .panel-popup,
	.dark-theme .settings-popup,
	.dark-theme .popup-body {
		background: #1e293b !important;
	}
	.dark-theme .panel-title { color: #e2e8f0 !important; }
	.dark-theme .panel-header { border-bottom-color: rgba(255,255,255,0.06) !important; }
	.dark-theme .panel-close-x { color: #94a3b8 !important; }
	.dark-theme .panel-sec-title { color: #94a3b8 !important; }

	/* 标签页/Tabs */
	.dark-theme .tab-text { color: #94a3b8 !important; }
	.dark-theme .tab-item.active .tab-text,
	.dark-theme .tab-text.active { color: #2b6eff !important; }

	/* 菜单 */
	.dark-theme .menu-section {
		background: #1e293b !important;
		border-color: rgba(255,255,255,0.06) !important;
	}
	.dark-theme .menu-label { color: #e2e8f0 !important; }
	.dark-theme .menu-arr { color: #64748b !important; }

	/* 退出按钮 */
	.dark-theme .logout-btn {
		background: #1e293b !important;
		border-color: rgba(232,77,77,0.3) !important;
	}

	/* 风格选择 */
	.dark-theme .style-mode-item {
		border-color: rgba(255,255,255,0.08) !important;
		background: #0f172a !important;
	}
	.dark-theme .style-mode-item.active {
		border-color: #2b6eff !important;
		background: rgba(43,110,255,0.1) !important;
	}
	.dark-theme .style-mode-label { color: #94a3b8 !important; }
	.dark-theme .size-item {
		border-color: rgba(255,255,255,0.08) !important;
		background: #0f172a !important;
	}
	.dark-theme .size-text { color: #94a3b8 !important; }
	.dark-theme .color-name { color: #94a3b8 !important; }
	.dark-theme .setting-label { color: #e2e8f0 !important; }
</style>
