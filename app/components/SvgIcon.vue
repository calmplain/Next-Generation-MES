<template>
	<image class="svg-icon" :src="dataUri" :style="iconStyle" mode="aspectFit" />
</template>

<script>
export default {
	props: {
		path: { type: String, required: true },
		size: { type: Number, default: 44 },
		color: { type: String, default: '#7a8599' },
		strokeWidth: { type: Number, default: 1.6 },
		fill: { type: String, default: 'none' },
	},
	computed: {
		iconStyle() {
			return {
				width: this.size + 'rpx',
				height: this.size + 'rpx'
			}
		},
		dataUri() {
			// 替换 currentColor 为实际颜色
			const pathStr = this.path.replace(/currentColor/g, this.color)
			const svg = '<svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="' + this.fill + '" stroke="' + this.color + '" stroke-width="' + this.strokeWidth + '" stroke-linecap="round" stroke-linejoin="round">' + pathStr + '</svg>'
			return 'data:image/svg+xml,' + encodeURIComponent(svg)
		}
	}
}
</script>

<style scoped>
.svg-icon {
	flex-shrink: 0;
}
</style>
