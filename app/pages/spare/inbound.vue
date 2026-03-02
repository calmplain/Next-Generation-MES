<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">
		<!-- 导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="icons.back" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">备件入库</text>
				<view class="top-right-btn" @tap="viewStock">
					<SvgIcon :path="icons.search" :size="28" color="#ffffff" :strokeWidth="2" />
					<text class="top-right-text">库存查询</text>
				</view>
			</view>
		</view>

		<scroll-view scroll-y class="scroll-area" :style="{ height: scrollHeight + 'px' }">
			<view class="content">

				<!-- 入库单号 -->
				<view class="card">
					<view class="field-row">
						<text class="field-label">入库单号</text>
						<text class="field-readonly">{{ inNo }}</text>
					</view>
				</view>

				<!-- 批次/序列号 — 输入框 + 扫码小按钮 -->
				<view class="card">
					<text class="card-title">批次 / 序列号</text>
					<view class="batch-row">
						<input class="batch-input" v-model="form.batchNo" placeholder="输入或扫描批次/序列号" placeholder-style="color:#b0b8c8" />
						<view class="batch-scan-btn" @tap="onScanBatch">
							<SvgIcon :path="icons.scan" :size="36" color="#2b6eff" :strokeWidth="1.8" />
						</view>
					</view>
					<view class="batch-hint" v-if="form.batchNo">
						<SvgIcon :path="icons.check" :size="24" color="#10b981" :strokeWidth="2.2" />
						<text class="batch-hint-text">{{ form.batchNo }}</text>
					</view>
				</view>

				<!-- 备件信息 -->
				<view class="card">
					<text class="card-title">备件信息</text>

					<view class="field-row" @tap="showSpareSearch">
						<text class="field-label req">备件编号</text>
						<text class="field-value" :class="{ placeholder: !form.spareCode }">{{ form.spareCode || '搜索或选择备件' }}</text>
						<text class="field-arrow">›</text>
					</view>
					<view class="field-row" v-if="form.spareName">
						<text class="field-label">备件名称</text>
						<text class="field-value">{{ form.spareName }}</text>
					</view>
					<view class="field-row" v-if="form.spareSpec">
						<text class="field-label">规格型号</text>
						<text class="field-value">{{ form.spareSpec }}</text>
					</view>

					<view class="field-row" @tap="showSupplierSearch">
						<text class="field-label req">供应商</text>
						<text class="field-value" :class="{ placeholder: !form.supplierName }">{{ form.supplierName || '搜索或选择供应商' }}</text>
						<text class="field-arrow">›</text>
					</view>

					<view class="field-row">
						<text class="field-label req">入库数量</text>
						<view class="qty-row">
							<view class="qty-btn" @tap="changeQty(-1)"><text class="qty-btn-text">－</text></view>
							<input class="qty-input" type="number" v-model="form.qty" />
							<view class="qty-btn" @tap="changeQty(1)"><text class="qty-btn-text">＋</text></view>
						</view>
					</view>
					<view class="field-row" v-if="form.spareUnit">
						<text class="field-label">单位</text>
						<text class="field-value">{{ form.spareUnit }}</text>
					</view>
				</view>

				<!-- 储位信息 -->
				<view class="card">
					<text class="card-title">储位信息</text>
					<view class="batch-row">
						<input class="batch-input" v-model="form.location" placeholder="输入或扫描储位编号 如 A-01-03" placeholder-style="color:#b0b8c8" />
						<view class="batch-scan-btn" @tap="onScanLocation">
							<SvgIcon :path="icons.scanLine" :size="36" color="#2b6eff" :strokeWidth="1.8" />
						</view>
					</view>
					<view class="loc-hint" v-if="form.location && suggestedLocation">
						<SvgIcon :path="icons.lightbulb" :size="28" color="#e6a817" :strokeWidth="1.8" />
						<text class="loc-hint-text">建议储位：{{ suggestedLocation }}（与现有库存一致）</text>
					</view>
				</view>

				<!-- 备注 -->
				<view class="card">
					<text class="card-title">备注</text>
					<textarea class="remark-input" v-model="form.remark" placeholder="填写备注信息（可选）"
						placeholder-style="color:#b0b8c8" :maxlength="300" />
				</view>

				<view style="height: 40rpx;"></view>
			</view>
		</scroll-view>

		<!-- 底部提交 -->
		<view class="bottom-bar">
			<view class="bar-btn save" @tap="onSave"><text class="bar-btn-text save-text">暂存</text></view>
			<view class="bar-btn submit" @tap="onSubmit"><text class="bar-btn-text submit-text">确认入库</text></view>
		</view>

		<!-- ===== 备件搜索弹窗 ===== -->
		<view class="picker-mask" v-if="spareSearchVisible" @tap="spareSearchVisible = false"></view>
		<view class="search-panel" :class="{ show: spareSearchVisible }">
			<view class="picker-header">
				<text class="picker-title">选择备件</text>
				<view class="picker-close" @tap="spareSearchVisible = false">
					<text class="picker-close-icon">×</text>
				</view>
			</view>
			<view class="search-bar">
				<input class="search-input" v-model="spareKeyword" placeholder="输入备件编号或名称搜索" placeholder-style="color:#b0b8c8" />
			</view>
			<scroll-view scroll-y class="search-list">
				<view class="search-opt" v-for="sp in filteredSpares" :key="sp.id" @tap="onSpareSelect(sp)">
					<view class="search-opt-top">
						<text class="search-opt-code">{{ sp.code }}</text>
						<text class="search-opt-loc">储位 {{ sp.location }}</text>
					</view>
					<text class="search-opt-name">{{ sp.name }}</text>
					<text class="search-opt-spec">{{ sp.spec }} · 库存 {{ sp.stock }} {{ sp.unit }}</text>
				</view>
				<view class="picker-empty" v-if="filteredSpares.length === 0">
					<text class="picker-empty-text">未找到匹配备件</text>
				</view>
			</scroll-view>
		</view>

		<!-- ===== 供应商搜索弹窗 ===== -->
		<view class="picker-mask" v-if="supplierSearchVisible" @tap="supplierSearchVisible = false"></view>
		<view class="search-panel" :class="{ show: supplierSearchVisible }">
			<view class="picker-header">
				<text class="picker-title">选择供应商</text>
				<view class="picker-close" @tap="supplierSearchVisible = false">
					<text class="picker-close-icon">×</text>
				</view>
			</view>
			<view class="search-bar">
				<input class="search-input" v-model="supplierKeyword" placeholder="输入供应商名称搜索" placeholder-style="color:#b0b8c8" />
			</view>
			<scroll-view scroll-y class="search-list">
				<view class="search-opt" v-for="s in filteredSuppliers" :key="s.id" @tap="onSupplierSelect(s)">
					<text class="search-opt-name">{{ s.name }}</text>
					<text class="search-opt-spec">简称: {{ s.short }}</text>
				</view>
				<view class="picker-empty" v-if="filteredSuppliers.length === 0">
					<text class="picker-empty-text">未找到匹配供应商</text>
				</view>
			</scroll-view>
		</view>

		<!-- ===== 库存查询弹窗 ===== -->
		<view class="picker-mask" v-if="stockVisible" @tap="stockVisible = false"></view>
		<view class="search-panel tall" :class="{ show: stockVisible }">
			<view class="picker-header">
				<text class="picker-title">库存查询</text>
				<view class="picker-close" @tap="stockVisible = false">
					<text class="picker-close-icon">×</text>
				</view>
			</view>
			<view class="search-bar">
				<input class="search-input" v-model="stockKeyword" placeholder="搜索备件编号或名称" placeholder-style="color:#b0b8c8" />
			</view>
			<scroll-view scroll-y class="search-list tall">
				<view class="stock-row" v-for="sp in filteredStock" :key="sp.id">
					<view class="stock-row-top">
						<text class="stock-code">{{ sp.code }}</text>
						<view class="stock-qty-tag" :class="{ low: sp.stock <= 5 }">
							<text class="stock-qty-text" :class="{ low: sp.stock <= 5 }">{{ sp.stock }} {{ sp.unit }}</text>
						</view>
					</view>
					<text class="stock-name">{{ sp.name }}</text>
					<text class="stock-detail">{{ sp.spec }} · 储位 {{ sp.location }}</text>
				</view>
				<view class="picker-empty" v-if="filteredStock.length === 0">
					<text class="picker-empty-text">暂无匹配库存</text>
				</view>
			</scroll-view>
		</view>

		<!-- Toast -->
		<view class="toast" :class="{ show: toastShow }">
			<text class="toast-text">{{ toastMsg }}</text>
		</view>
	</view>
</template>

<script>
import SvgIcon from '@/components/SvgIcon.vue'
import { SPARE_PARTS, SUPPLIERS, genInNo } from '@/data/spare-parts.js'
import { requestCamera } from '@/utils/permission.js'
import { themeMixin } from '@/utils/theme.js'

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			scrollHeight: 600,
			inNo: '',
			
			form: {
				batchNo: '',
				spareId: '', spareCode: '', spareName: '', spareSpec: '', spareUnit: '',
				supplierId: '', supplierName: '',
				qty: 1,
				location: '',
				remark: '',
			},
			// 搜索
			spareSearchVisible: false,
			spareKeyword: '',
			supplierSearchVisible: false,
			supplierKeyword: '',
			// 库存查询
			stockVisible: false,
			stockKeyword: '',
			// toast
			toastShow: false,
			toastMsg: '',
			toastTimer: null,
			// Lucide 风格 SVG icons
			icons: {
				back: '<polyline points="15 18 9 12 15 6"/>',
				search: '<circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/>',
				scan: '<path d="M3 7V5a2 2 0 012-2h2"/><path d="M17 3h2a2 2 0 012 2v2"/><path d="M21 17v2a2 2 0 01-2 2h-2"/><path d="M7 21H5a2 2 0 01-2-2v-2"/>',
				scanLine: '<path d="M3 7V5a2 2 0 012-2h2"/><path d="M17 3h2a2 2 0 012 2v2"/><path d="M21 17v2a2 2 0 01-2 2h-2"/><path d="M7 21H5a2 2 0 01-2-2v-2"/><line x1="7" y1="12" x2="17" y2="12"/>',
				edit: '<path d="M17 3a2.85 2.85 0 114 4L7.5 20.5 2 22l1.5-5.5Z"/><path d="m15 5 4 4"/>',
				check: '<polyline points="20 6 9 17 4 12"/>',
				lightbulb: '<path d="M15 14c.2-1 .7-1.7 1.5-2.5 1-.9 1.5-2.2 1.5-3.5A6 6 0 006 8c0 1 .2 2.2 1.5 3.5.7.7 1.3 1.5 1.5 2.5"/><path d="M9 18h6"/><path d="M10 22h4"/>',
			},
		}
	},
	computed: {
		filteredSpares() {
			const kw = this.spareKeyword.trim().toLowerCase()
			if (!kw) return SPARE_PARTS
			return SPARE_PARTS.filter(s => s.code.toLowerCase().includes(kw) || s.name.toLowerCase().includes(kw))
		},
		filteredSuppliers() {
			const kw = this.supplierKeyword.trim().toLowerCase()
			if (!kw) return SUPPLIERS
			return SUPPLIERS.filter(s => s.name.toLowerCase().includes(kw) || s.short.toLowerCase().includes(kw))
		},
		filteredStock() {
			const kw = this.stockKeyword.trim().toLowerCase()
			if (!kw) return SPARE_PARTS
			return SPARE_PARTS.filter(s => s.code.toLowerCase().includes(kw) || s.name.toLowerCase().includes(kw))
		},
		suggestedLocation() {
			if (!this.form.spareId) return ''
			const sp = SPARE_PARTS.find(s => s.id === this.form.spareId)
			return sp ? sp.location : ''
		},
	},
	onLoad() {
		this.inNo = genInNo()
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		this.scrollHeight = sys.windowHeight - this.statusBarHeight - 44 - 60
	},
	methods: {
		// ===== 批次扫码 =====
		async onScanBatch() {
			// #ifdef APP-PLUS
			const ok = await requestCamera()
			if (!ok) return
			uni.scanCode({
				scanType: ['barCode', 'qrCode'],
				success: (res) => {
					this.form.batchNo = res.result
					this.handleScanResult(res.result)
				},
				fail: () => { this.simulateScan() }
			})
			// #endif
			// #ifndef APP-PLUS
			this.simulateScan()
			// #endif
		},
		simulateScan() {
			const sp = SPARE_PARTS[Math.floor(Math.random() * SPARE_PARTS.length)]
			this.form.batchNo = 'BAT-' + new Date().getTime().toString().slice(-8)
			this.handleScanResult(sp.code)
		},
		handleScanResult(code) {
			const sp = SPARE_PARTS.find(s => s.code === code)
			if (sp) {
				this.form.spareId = sp.id
				this.form.spareCode = sp.code
				this.form.spareName = sp.name
				this.form.spareSpec = sp.spec
				this.form.spareUnit = sp.unit
				this.form.location = sp.location
				const sup = SUPPLIERS.find(s => s.id === sp.supplierId)
				if (sup) { this.form.supplierId = sup.id; this.form.supplierName = sup.name }
				this.showToast('扫码成功: ' + sp.name)
			}
		},
		async onScanLocation() {
			// #ifdef APP-PLUS
			const ok = await requestCamera()
			if (!ok) return
			uni.scanCode({
				scanType: ['barCode', 'qrCode'],
				success: (res) => { this.form.location = res.result; this.showToast('储位: ' + res.result) },
				fail: () => { this.form.location = this.suggestedLocation || 'A-01-03'; this.showToast('模拟储位: ' + this.form.location) }
			})
			// #endif
			// #ifndef APP-PLUS
			this.form.location = this.suggestedLocation || 'A-01-03'
			this.showToast('模拟扫码储位: ' + this.form.location)
			// #endif
		},

		// ===== 备件搜索 =====
		showSpareSearch() { this.spareKeyword = ''; this.spareSearchVisible = true },
		onSpareSelect(sp) {
			this.form.spareId = sp.id
			this.form.spareCode = sp.code
			this.form.spareName = sp.name
			this.form.spareSpec = sp.spec
			this.form.spareUnit = sp.unit
			if (!this.form.location) this.form.location = sp.location
			const sup = SUPPLIERS.find(s => s.id === sp.supplierId)
			if (sup && !this.form.supplierId) { this.form.supplierId = sup.id; this.form.supplierName = sup.name }
			this.spareSearchVisible = false
		},

		// ===== 供应商搜索 =====
		showSupplierSearch() { this.supplierKeyword = ''; this.supplierSearchVisible = true },
		onSupplierSelect(s) {
			this.form.supplierId = s.id
			this.form.supplierName = s.name
			this.supplierSearchVisible = false
		},

		// ===== 库存查询 =====
		viewStock() { this.stockKeyword = ''; this.stockVisible = true },

		// ===== 数量 =====
		changeQty(delta) {
			let q = parseInt(this.form.qty) || 1
			q += delta
			if (q < 1) q = 1
			this.form.qty = q
		},

		// ===== 提交 =====
		onSave() { this.showToast('已暂存') },
		onSubmit() {
			if (!this.form.batchNo.trim()) { this.showToast('请输入或扫描批次/序列号'); return }
			if (!this.form.spareId) { this.showToast('请选择备件'); return }
			if (!this.form.supplierId) { this.showToast('请选择供应商'); return }
			const qty = parseInt(this.form.qty) || 0
			if (qty < 1) { this.showToast('入库数量至少为1'); return }
			if (!this.form.location.trim()) { this.showToast('请填写或扫描储位'); return }
			this.showToast('入库成功，单号 ' + this.inNo)
			setTimeout(() => { this.goBack() }, 1200)
		},

		goBack() { uni.navigateBack({ delta: 1 }) },
		showToast(msg) {
			this.toastMsg = msg; this.toastShow = true
			clearTimeout(this.toastTimer)
			this.toastTimer = setTimeout(() => { this.toastShow = false }, 1500)
		},
	}
}
</script>

<style scoped>
.page { min-height: 100vh; background: #f0f4f8; }

/* 导航栏 */
.top-bar { background: linear-gradient(135deg, #3b7dff 0%, #2b6eff 40%, #5a93ff 100%); z-index: 10; }
.top-bar-inner { height: 88rpx; display: flex; align-items: center; justify-content: space-between; padding: 0 24rpx; }
.back-btn { width: 72rpx; height: 72rpx; display: flex; align-items: center; justify-content: center; }
.top-title { font-size: 34rpx; font-weight: 700; color: #ffffff; }
.top-right-btn {
	display: flex; flex-direction: row; align-items: center;
	padding: 10rpx 24rpx; border-radius: 24rpx;
	background: rgba(255,255,255,0.15); border: 1rpx solid rgba(255,255,255,0.3);
}
.top-right-text { font-size: 24rpx; color: #ffffff; font-weight: 500; margin-left: 8rpx; }

.scroll-area { position: relative; }
.content { padding: 24rpx 24rpx 0; }

/* 卡片 */
.card {
	background: #ffffff; border-radius: 28rpx; padding: 28rpx 32rpx; margin-bottom: 20rpx;
	border: 1rpx solid rgba(0,0,0,0.06); box-shadow: 0 4rpx 24rpx rgba(0,0,0,0.04);
}
.card-title { font-size: 30rpx; font-weight: 700; color: #1a2233; display: block; margin-bottom: 24rpx; }

/* 字段 */
.field-row {
	display: flex; flex-direction: row; align-items: center; padding: 20rpx 0;
	border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.field-row:last-child { border-bottom: none; }
.field-label { font-size: 26rpx; color: #7a8599; width: 160rpx; flex-shrink: 0; }
.field-label.req::before { content: '*'; color: #e84d4d; margin-right: 4rpx; }
.field-value { flex: 1; font-size: 26rpx; color: #1a2233; font-weight: 500; text-align: right; }
.field-value.placeholder { color: #b0b8c8; font-weight: 400; }
.field-readonly { flex: 1; font-size: 26rpx; color: #2b6eff; font-weight: 600; text-align: right; }
.field-arrow { font-size: 32rpx; color: #b0b8c8; margin-left: 8rpx; flex-shrink: 0; }
.field-input {
	flex: 1; height: 56rpx; font-size: 26rpx; color: #1a2233; font-weight: 500; text-align: right;
	border: none; background: transparent;
}

/* 批次输入行 */
.batch-row {
	display: flex; flex-direction: row; align-items: center;
}
.batch-input {
	flex: 1; height: 76rpx; background: #f5f7fa; border-radius: 20rpx; padding: 0 24rpx;
	font-size: 28rpx; font-weight: 500; color: #1a2233;
	border: 2rpx solid rgba(0,0,0,0.06);
}
.batch-scan-btn {
	width: 76rpx; height: 76rpx; border-radius: 20rpx; margin-left: 16rpx;
	background: rgba(43,110,255,0.06); border: 2rpx solid rgba(43,110,255,0.2);
	display: flex; align-items: center; justify-content: center; flex-shrink: 0;
}
.batch-hint {
	display: flex; flex-direction: row; align-items: center; margin-top: 16rpx;
}
.batch-hint-text { font-size: 22rpx; color: #10b981; font-weight: 500; margin-left: 8rpx; }

/* 模式切换 */
.mode-switch { display: flex; flex-direction: row; margin-bottom: 20rpx; }
.mode-btn {
	flex: 1; display: flex; flex-direction: row; align-items: center; justify-content: center;
	padding: 16rpx 0; border-radius: 20rpx; background: #f5f7fa;
	border: 2rpx solid rgba(0,0,0,0.06); margin-right: 16rpx;
}
.mode-btn:last-child { margin-right: 0; }
.mode-btn.on { background: rgba(43,110,255,0.06); border-color: rgba(43,110,255,0.25); }
.mode-btn-text { font-size: 26rpx; color: #7a8599; font-weight: 500; margin-left: 8rpx; }
.mode-btn-text.on { color: #2b6eff; font-weight: 600; }

/* 扫码区 */
.scan-area { display: flex; flex-direction: column; align-items: center; padding: 8rpx 0; }
.scan-btn {
	display: flex; flex-direction: row; align-items: center; justify-content: center;
	width: 100%; height: 100rpx; border-radius: 24rpx;
	background: linear-gradient(135deg, rgba(43,110,255,0.06), rgba(43,110,255,0.02));
	border: 2rpx dashed rgba(43,110,255,0.25);
}
.scan-btn-text { font-size: 28rpx; color: #2b6eff; font-weight: 600; margin-left: 12rpx; }

/* 储位提示 */
.loc-hint {
	display: flex; flex-direction: row; align-items: flex-start;
	background: rgba(230,168,23,0.06); border-radius: 16rpx; padding: 16rpx 20rpx; margin-top: 12rpx;
}
.loc-hint-text { font-size: 22rpx; color: #4a5568; line-height: 1.5; margin-left: 8rpx; }

/* 数量 */
.qty-row { display: flex; flex-direction: row; align-items: center; margin-left: auto; }
.qty-btn {
	width: 56rpx; height: 56rpx; border-radius: 50%; background: #f0f4f8;
	display: flex; align-items: center; justify-content: center;
	border: 1rpx solid rgba(0,0,0,0.06);
}
.qty-btn-text { font-size: 32rpx; color: #1a2233; font-weight: 600; }
.qty-input {
	width: 100rpx; height: 56rpx; text-align: center; font-size: 30rpx; font-weight: 700; color: #1a2233;
	border: none; background: transparent;
}

/* 备注 */
.remark-input {
	width: 100%; min-height: 140rpx; background: #f5f7fa; border-radius: 20rpx;
	padding: 20rpx 24rpx; font-size: 26rpx; color: #1a2233; border: 1rpx solid rgba(0,0,0,0.06);
}

/* 底部 */
.bottom-bar {
	position: fixed; bottom: 0; left: 0; right: 0; height: 120rpx; background: #ffffff;
	border-top: 1rpx solid rgba(0,0,0,0.06); display: flex; flex-direction: row;
	align-items: center; justify-content: flex-end; padding: 0 32rpx; z-index: 50;
	padding-bottom: constant(safe-area-inset-bottom); padding-bottom: env(safe-area-inset-bottom);
}
.bar-btn {
	height: 80rpx; border-radius: 40rpx; display: flex; align-items: center; justify-content: center;
	padding: 0 48rpx; margin-left: 20rpx;
}
.bar-btn.save { background: #f0f4f8; border: 1rpx solid rgba(0,0,0,0.08); }
.bar-btn.submit { background: linear-gradient(135deg, #10b981, #059669); box-shadow: 0 4rpx 20rpx rgba(16,185,129,0.25); }
.bar-btn-text { font-size: 28rpx; font-weight: 600; }
.save-text { color: #7a8599; }
.submit-text { color: #ffffff; }

/* ===== 搜索弹窗通用 ===== */
.picker-mask {
	position: fixed; top: 0; left: 0; right: 0; bottom: 0;
	background: rgba(0,0,0,0.45); z-index: 200;
}
.search-panel {
	position: fixed; bottom: 0; left: 0; right: 0; background: #ffffff;
	border-radius: 36rpx 36rpx 0 0; z-index: 201; max-height: 70vh;
	padding: 0 36rpx; transform: translateY(100%); transition: transform 0.3s ease;
	display: flex; flex-direction: column;
	padding-bottom: constant(safe-area-inset-bottom); padding-bottom: env(safe-area-inset-bottom);
}
.search-panel.show { transform: translateY(0); }
.search-panel.tall { max-height: 85vh; }
.picker-header {
	display: flex; flex-direction: row; align-items: center; justify-content: space-between;
	padding: 32rpx 0 24rpx; border-bottom: 1rpx solid rgba(0,0,0,0.06);
}
.picker-title { font-size: 32rpx; font-weight: 700; color: #1a2233; }
.picker-close {
	width: 56rpx; height: 56rpx; border-radius: 50%; background: #f0f4f8;
	display: flex; align-items: center; justify-content: center;
}
.picker-close-icon { font-size: 32rpx; color: #7a8599; font-weight: 700; }
.search-bar { padding: 20rpx 0; }
.search-input {
	height: 76rpx; background: #f5f7fa; border-radius: 20rpx; padding: 0 24rpx;
	font-size: 26rpx; color: #1a2233; border: 2rpx solid rgba(0,0,0,0.06);
}
.search-list { flex: 1; max-height: 45vh; padding-bottom: 36rpx; }
.search-list.tall { max-height: 60vh; }

.search-opt { padding: 24rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04); }
.search-opt-top { display: flex; flex-direction: row; align-items: center; justify-content: space-between; margin-bottom: 6rpx; }
.search-opt-code { font-size: 24rpx; color: #2b6eff; font-weight: 600; }
.search-opt-loc { font-size: 20rpx; color: #7a8599; }
.search-opt-name { font-size: 28rpx; color: #1a2233; font-weight: 500; display: block; }
.search-opt-spec { font-size: 22rpx; color: #7a8599; margin-top: 4rpx; display: block; }
.picker-empty { padding: 60rpx 0; display: flex; align-items: center; justify-content: center; }
.picker-empty-text { font-size: 26rpx; color: #b0b8c8; }

/* 库存查询 */
.stock-row { padding: 24rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04); }
.stock-row-top { display: flex; flex-direction: row; align-items: center; justify-content: space-between; margin-bottom: 6rpx; }
.stock-code { font-size: 24rpx; color: #2b6eff; font-weight: 600; }
.stock-qty-tag { padding: 4rpx 16rpx; border-radius: 16rpx; background: rgba(16,185,129,0.08); }
.stock-qty-tag.low { background: rgba(232,77,77,0.08); }
.stock-qty-text { font-size: 22rpx; color: #10b981; font-weight: 600; }
.stock-qty-text.low { color: #e84d4d; }
.stock-name { font-size: 28rpx; color: #1a2233; font-weight: 500; display: block; }
.stock-detail { font-size: 22rpx; color: #7a8599; margin-top: 4rpx; display: block; }

/* Toast */
.toast {
	position: fixed; top: 160rpx; left: 50%; transform: translateX(-50%) translateY(-32rpx);
	background: #ffffff; border: 1rpx solid rgba(0,0,0,0.06); padding: 20rpx 44rpx;
	border-radius: 28rpx; z-index: 999; opacity: 0; transition: all 0.3s;
	pointer-events: none; box-shadow: 0 16rpx 60rpx rgba(0,0,0,0.1);
}
.toast.show { opacity: 1; transform: translateX(-50%) translateY(0); }
.toast-text { font-size: 26rpx; color: #1a2233; white-space: nowrap; }
</style>
