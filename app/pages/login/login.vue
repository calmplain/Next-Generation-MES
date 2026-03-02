<template>
	<view class="container">
		<!-- Logo -->
		<view class="logo">
			<text>L</text>
		</view>

		<!-- 欢迎文案 -->
		<view class="welcome">您好,欢迎回来!</view>
		<view class="subtitle">请输入您的账号信息</view>

		<!-- 账号 -->
		<view class="form-group">
			<view class="form-label">
				账号
				<text class="required">*</text>
			</view>
			<view class="input-wrapper">
				<image src="https://miaoduo.fbcontent.cn/private/resource/image/19c48598e9ae5a7-a4223315-830f-4c52-af93-0dba00bf9dc5.svg"
					mode="widthFix"></image>
				<input class="input"
					type="text"
					v-model="username"
					placeholder="请输入账号"
					placeholder-style="color:#8A94A6;" />
			</view>
		</view>

		<!-- 密码 -->
		<view class="form-group" style="margin-top: 30rpx;">
			<view class="form-label">
				密码
				<text class="required">*</text>
			</view>
			<view class="input-wrapper">
				<image src="https://miaoduo.fbcontent.cn/private/resource/image/19c48598e9a9c6e-6189f491-8457-45af-ae8b-43be74e653c9.svg"
					mode="widthFix"></image>
				<input class="input"
					:password="!showPassword"
					type="text"
					v-model="password"
					placeholder="请输入密码"
					placeholder-style="color:#8A94A6;" />
			</view>
		</view>

		<!-- 记住密码 / 忘记密码 -->
		<view class="form-options">
			<view class="remember" @tap="toggleRemember">
				<view class="checkbox" :class="{'checkbox-checked': rememberPassword}"></view>
				<text class="remember-text">记住密码</text>
			</view>
			<text class="forgot" @tap="onForgotPassword">忘记密码?</text>
		</view>

		<!-- 登录按钮 -->
		<view class="login-btn" :class="{ disabled: loginLoading }" @tap="onLogin">
			<text>{{ loginLoading ? '登录中...' : '登录' }}</text>
		</view>

		<!-- 服务配置入口 -->
		<view class="service-config" @tap="showServiceConfig = true">
			<image src="https://miaoduo.fbcontent.cn/private/resource/image/19c48598e9a28c7-0a479bd5-d040-4353-9d70-b005ce10c611.svg"
				mode="widthFix"></image>
			<text class="service-config-text">服务配置</text>
		</view>

		<!-- 服务配置抽屉 -->
		<view class="modal-overlay" v-if="showServiceConfig" @tap="closeServiceConfig">
			<view class="service-drawer" @tap.stop>
				<view class="drawer-handle"></view>
				<view class="drawer-title">服务配置</view>

				<!-- IP 地址 -->
				<view class="field-label">IP 地址</view>
				<view class="input-field">
					<input type="text"
						v-model="serviceConfig.ip"
						placeholder="请输入IP地址"
						placeholder-style="color:#999999;" />
				</view>

				<!-- 端口标签 -->
				<view class="port-labels">
					<text class="port-label">服务端口</text>
					<text class="port-label" style="margin-right: 138rpx;">资源端口</text>
				</view>

				<!-- 端口输入 -->
				<view class="port-fields">
					<view class="port-group">
						<view class="input-field">
							<input type="number"
								v-model="serviceConfig.servicePort"
								placeholder="端口号"
								placeholder-style="color:#999999;" />
						</view>
					</view>
					<view class="port-group">
						<view class="input-field">
							<input type="number"
								v-model="serviceConfig.resourcePort"
								placeholder="端口号"
								placeholder-style="color:#999999;" />
						</view>
					</view>
				</view>

				<!-- 按钮 -->
				<view class="button-group">
					<view class="btn btn-cancel" @tap="onClearServiceConfig">清除</view>
					<view class="btn btn-confirm" @tap="onConfirmServiceConfig">确认</view>
				</view>
			</view>
		</view>
	</view>
</template>

<script>
export default {
	data() {
		return {
			username: '',
			password: '',
			rememberPassword: false,
			showPassword: false,
			showServiceConfig: false,
			loginLoading: false,
			serviceConfig: {
				ip: '',
				servicePort: '',
				resourcePort: ''
			}
		}
	},
	onLoad() {
		// 读取本地记住的账号密码，若无则使用默认账号 admin / smd@123
		const saved = uni.getStorageSync('loginForm')
		if (saved && saved.username) {
			this.username = saved.username
			this.password = saved.password || ''
			this.rememberPassword = !!saved.rememberPassword
		} else {
			this.username = 'admin'
			this.password = 'smd@123'
		}

		// 读取服务配置
		const cfg = uni.getStorageSync('serviceConfig')
		if (cfg && typeof cfg === 'object') {
			this.serviceConfig = Object.assign({}, this.serviceConfig, cfg)
		}
	},
	methods: {
		toggleRemember() {
			this.rememberPassword = !this.rememberPassword
		},
		onForgotPassword() {
			uni.showToast({
				title: '请联系管理员重置密码',
				icon: 'none'
			})
		},
		onLogin() {
			if (this.loginLoading) return
			const u = (this.username || '').trim()
			const p = (this.password || '').trim()
			if (!u) {
				uni.showToast({ title: '请输入账号', icon: 'none' })
				return
			}
			if (!p) {
				uni.showToast({ title: '请输入密码', icon: 'none' })
				return
			}

			this.loginLoading = true
			uni.showLoading({ title: '登录中...', mask: true })

			// 根据记住密码选项存储
			if (this.rememberPassword) {
				uni.setStorageSync('loginForm', {
					username: u,
					password: p,
					rememberPassword: true
				})
			} else {
				uni.setStorageSync('loginForm', {
					username: u,
					password: '',
					rememberPassword: false
				})
			}

			// 登录成功跳转首页（默认账号 admin / smd@123 直接通过）
			setTimeout(() => {
				uni.hideLoading()
				uni.reLaunch({
					url: '/pages/home/home',
					success: () => {
						this.loginLoading = false
					},
					fail: (err) => {
						this.loginLoading = false
						uni.showToast({ title: '跳转失败', icon: 'none' })
					}
				})
			}, 100)
		},
		closeServiceConfig() {
			this.showServiceConfig = false
		},
		onClearServiceConfig() {
			this.serviceConfig = {
				ip: '',
				servicePort: '',
				resourcePort: ''
			}
			uni.removeStorageSync('serviceConfig')
		},
		onConfirmServiceConfig() {
			uni.setStorageSync('serviceConfig', this.serviceConfig)
			uni.showToast({
				title: '保存成功',
				icon: 'success'
			})
			this.showServiceConfig = false
		}
	}
}
</script>

<style scoped>
/* 整页就是登录页：高度含安全区，白底铺满到底，底部无其它颜色 */
.container {
	background: #FFFFFF;
	min-height: 100vh;
	min-height: calc(100vh + constant(safe-area-inset-bottom));
	min-height: calc(100vh + env(safe-area-inset-bottom));
	padding: 40rpx 40rpx 120rpx;
	padding-bottom: calc(120rpx + constant(safe-area-inset-bottom));
	padding-bottom: calc(120rpx + env(safe-area-inset-bottom));
	box-sizing: border-box;
	font-family: 'Inter', 'Source Han Sans SC', sans-serif;
}

.logo {
	background: #2F5BFF;
	border-radius: 32rpx;
	width: 160rpx;
	height: 160rpx;
	margin: 80rpx auto 0;
	display: flex;
	align-items: center;
	justify-content: center;
	color: #FFFFFF;
	font-size: 60rpx;
	font-weight: 700;
	line-height: 72rpx;
}

.welcome {
	color: #9CA3AF;
	font-size: 48rpx;
	font-weight: 500;
	line-height: 64rpx;
	text-align: center;
	margin-top: 32rpx;
	margin-bottom: 8rpx;
	background: linear-gradient(90deg, #60A5FA, #2563EB);
	-webkit-background-clip: text;
	color: transparent;
	animation: fadeInUp 0.8s ease-out both;
}

.subtitle {
	color: #8A94A6;
	font-size: 28rpx;
	line-height: 40rpx;
	text-align: center;
	margin-top: 8rpx;
	margin-bottom: 40rpx;
	animation: fadeInUp 0.8s ease-out both;
	animation-delay: 0.15s;
}

.form-group {
	margin-top: 80rpx;
}

.form-label {
	color: #1F2A37;
	font-size: 26rpx;
	font-weight: 500;
	line-height: 39rpx;
	padding-left: 24rpx;
	margin-bottom: 1rpx;
}

.required {
	color: #EF4444;
}

.input-wrapper {
	background: #FFFFFF;
	border: 1px solid #EEF2F7;
	border-radius: 24rpx;
	display: flex;
	flex-direction: row;
	align-items: center;
	padding: 24rpx;
	margin-top: 1rpx;
}

.input-wrapper image {
	width: 48rpx;
	height: 48rpx;
}

.input {
	flex: 1;
	margin-left: 16rpx;
	color: #1F2A37;
	font-size: 28rpx;
}

.form-options {
	display: flex;
	flex-direction: row;
	align-items: center;
	justify-content: space-between;
	margin-top: 28rpx;
	padding: 0 24rpx;
}

.remember {
	display: flex;
	flex-direction: row;
	align-items: center;
}

.checkbox {
	width: 40rpx;
	height: 40rpx;
	border: 1px solid #8A94A6;
	border-radius: 8rpx;
	box-sizing: border-box;
}

.checkbox-checked {
	background-color: #2F5BFF;
	border-color: #2F5BFF;
}

.remember-text {
	color: #1F2A37;
	font-size: 28rpx;
	line-height: 40rpx;
	margin-left: 16rpx;
}

.forgot {
	color: #2F5BFF;
	font-size: 28rpx;
	line-height: 40rpx;
}

.login-btn {
	background: #2F5BFF;
	border-radius: 24rpx;
	color: #FFFFFF;
	font-size: 30rpx;
	font-weight: 500;
	line-height: 40rpx;
	text-align: center;
	padding: 28rpx 0;
	margin-top: 60rpx;
}
.login-btn.disabled {
	opacity: 0.8;
}

.service-config {
	display: flex;
	flex-direction: row;
	align-items: center;
	justify-content: center;
	margin-top: 28rpx;
}

.service-config image {
	width: 40rpx;
	height: 40rpx;
	margin-right: 16rpx;
}

.service-config-text {
	color: #2563EB;
	font-size: 32rpx;
	font-weight: 500;
	line-height: 48rpx;
}

/* 服务配置弹窗 */
.modal-overlay {
	position: fixed;
	left: 0;
	right: 0;
	top: 0;
	bottom: 0;
	background: rgba(196, 196, 196, 0.30);
	display: flex;
	align-items: flex-end;
	justify-content: center;
	z-index: 999;
}

.service-drawer {
	background: #FFFFFF;
	box-shadow: 0px -25rpx 50rpx -12rpx rgba(0, 0, 0, 0.25);
	border-radius: 32rpx 32rpx 0 0;
	width: 100%;
	padding: 16rpx 40rpx 66rpx;
	box-sizing: border-box;
}

.drawer-handle {
	width: 64rpx;
	height: 8rpx;
	background: #D1D5DB;
	border-radius: 4rpx;
	margin: 0 auto;
}

.drawer-title {
	color: #1A1A1A;
	font-size: 36rpx;
	font-weight: 500;
	line-height: 56rpx;
	margin-top: 22rpx;
}

.field-label {
	color: #333333;
	font-size: 28rpx;
	line-height: 40rpx;
	margin-top: 36rpx;
}

.input-field {
	background: #FFFFFF;
	border: 1px solid #E5E5E5;
	border-radius: 16rpx;
	padding: 24rpx;
	margin-top: 16rpx;
}

.input-field input {
	width: 100%;
	color: #333333;
	font-size: 28rpx;
	line-height: 40rpx;
}

.port-labels {
	display: flex;
	flex-direction: row;
	justify-content: space-between;
	margin-top: 20rpx;
}

.port-label {
	color: #333333;
	font-size: 28rpx;
	line-height: 40rpx;
}

.port-fields {
	display: flex;
	flex-direction: row;
	justify-content: space-between;
	margin-top: 20rpx;
}

.port-group {
	flex: 1;
}

.port-group + .port-group {
	margin-left: 24rpx;
}

.button-group {
	display: flex;
	flex-direction: row;
	justify-content: space-between;
	margin-top: 40rpx;
}

.btn {
	flex: 1;
	padding: 28rpx 0;
	border-radius: 16rpx;
	text-align: center;
	font-size: 28rpx;
	line-height: 40rpx;
}

.btn-cancel {
	background: #FFFFFF;
	border: 1px solid #E5E5E5;
	color: #333333;
	margin-right: 24rpx;
}

.btn-confirm {
	background: #2F5BFF;
	color: #FFFFFF;
}

@keyframes fadeInUp {
	0% {
		opacity: 0;
		transform: translateY(20rpx);
	}

	100% {
		opacity: 1;
		transform: translateY(0);
	}
}
</style>

