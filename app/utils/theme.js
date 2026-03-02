/**
 * 全局主题管理工具
 * 提供 Vue mixin 让所有页面自动响应深色/浅色模式切换
 */

/**
 * 获取当前是否为深色模式
 * @returns {boolean}
 */
export function isDarkMode() {
	try {
		const app = getApp()
		const config = app && app.globalData && app.globalData.styleConfig
		if (!config) {
			// 尝试从本地存储读取
			const saved = uni.getStorageSync('styleConfig')
			if (saved) {
				const parsed = JSON.parse(saved)
				if (parsed.mode === 'dark') return true
				if (parsed.mode === 'auto') return isSystemDark()
			}
			return false
		}
		if (config.mode === 'dark') return true
		if (config.mode === 'auto') return isSystemDark()
		return false
	} catch(e) {
		return false
	}
}

/**
 * 检测系统是否为深色模式
 */
function isSystemDark() {
	try {
		const sys = uni.getSystemInfoSync()
		return sys.theme === 'dark' || (sys.osTheme && sys.osTheme === 'dark')
	} catch(e) {
		return false
	}
}

/**
 * Vue Mixin：混入所有页面自动支持主题切换
 * 
 * 使用方法：
 * import { themeMixin } from '@/utils/theme.js'
 * export default { mixins: [themeMixin], ... }
 * 
 * 模板中绑定：
 * <view class="page" :class="{ 'dark-theme': isDarkTheme }">
 */
export const themeMixin = {
	data() {
		return {
			isDarkTheme: false,
		}
	},
	onShow() {
		this.isDarkTheme = isDarkMode()
	},
	onLoad() {
		this.isDarkTheme = isDarkMode()
	},
}

export default {
	isDarkMode,
	themeMixin,
}
