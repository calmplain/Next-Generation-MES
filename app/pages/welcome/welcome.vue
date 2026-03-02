<template>
	<view class="container" @tap="goLogin">
		<image class="bg-image" src="/static/welcome-bg.png" mode="aspectFill"></image>
		<view class="overlay">
			<view class="welcome-text">Welcome to</view>
			<view class="title">PSIT MES</view>
			<view class="company">湖南泊松智能科技有限公司</view>
		</view>
	</view>
</template>

<script>
export default {
	data() {
		return {
			timer: null
		}
	},
	onLoad() {
		// 欢迎页自动跳转登录页（约 5 秒）
		this.timer = setTimeout(() => {
			this.goLogin()
		}, 5000)
	},
	onUnload() {
		if (this.timer) {
			clearTimeout(this.timer)
			this.timer = null
		}
	},
	methods: {
		goLogin() {
			uni.reLaunch({
				url: '/pages/login/login'
			})
		}
	}
}
</script>

<style scoped>
/* 整页就是欢迎页：高度含安全区，插画铺满到底，底部无其它颜色 */
.container {
	position: relative;
	width: 100%;
	min-height: 100vh;
	min-height: calc(100vh + constant(safe-area-inset-bottom));
	min-height: calc(100vh + env(safe-area-inset-bottom));
	height: 100%;
	overflow: hidden;
	font-family: 'Inter', sans-serif;
	box-sizing: border-box;
}

.bg-image {
	position: absolute;
	left: 0;
	top: 0;
	width: 100%;
	height: 100%;
	min-height: 100%;
}

.overlay {
	position: absolute;
	left: 0;
	top: 0;
	right: 0;
	bottom: 0;
	width: 100%;
	height: 100%;
	min-height: 100%;
	display: flex;
	flex-direction: column;
	align-items: stretch;
}

.welcome-text {
	margin-top: 80rpx;
	width: 100%;
	display: flex;
	justify-content: center;
	color: #FFFFFF;
	font-size: 68rpx;
	font-weight: 400;
	line-height: 96rpx;
	letter-spacing: 0.6rpx;
	text-align: center;
}

.title {
	margin-top: 20rpx;
	width: 100%;
	display: flex;
	justify-content: center;
	color: #FFFFFF;
	font-size: 144rpx;
	font-weight: 700;
	line-height: 168rpx;
	letter-spacing: 2.4rpx;
	text-align: center;
}

.company {
	margin-top: auto;
	margin-bottom: 40rpx;
	width: 100%;
	color: #FFFFFF;
	font-size: 28rpx;
	font-weight: 500;
	line-height: 24rpx;
	letter-spacing: 1.6rpx;
	text-align: center;
}
</style>

