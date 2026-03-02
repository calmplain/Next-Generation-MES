<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">
		<!-- 导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="backIcon" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">{{ task ? task.planName : '任务详情' }}</text>
				<view style="width: 72rpx;"></view>
			</view>
		</view>

		<scroll-view scroll-y class="scroll-area" :style="{ height: scrollHeight + 'px' }">
			<view class="content" v-if="task">

				<!-- 基本信息卡片 -->
				<view class="info-card">
					<view class="info-header">
						<text class="info-card-title">基本信息</text>
						<view class="status-tag" :style="{ background: statusBg, color: statusColor }">
							<text class="status-tag-text" :style="{ color: statusColor }">{{ statusLabel }}</text>
						</view>
					</view>
					<view class="info-grid">
						<view class="info-cell">
							<text class="cell-label">设备</text>
							<text class="cell-value">{{ task.equipment }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">产线</text>
							<text class="cell-value">{{ task.line }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">维护类型</text>
							<text class="cell-value">{{ task.maintType }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">执行周期</text>
							<text class="cell-value">{{ task.period }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">负责人</text>
							<text class="cell-value">{{ task.assignee }}</text>
						</view>
						<view class="info-cell">
							<text class="cell-label">截止时间</text>
							<text class="cell-value">{{ task.deadline }}</text>
						</view>
					</view>
				</view>

				<!-- 任务描述 -->
				<view class="section-card">
					<view class="section-header">
						<view class="section-icon-wrap desc-bg">
							<SvgIcon :path="descIcon" :size="32" color="#2b6eff" :strokeWidth="1.8" />
						</view>
						<text class="section-title-inline">任务描述</text>
					</view>
					<text class="desc-text">{{ task.desc }}</text>
				</view>

				<!-- 相关文档 -->
				<view class="section-card" v-if="task.documents && task.documents.length > 0">
					<view class="section-header">
						<view class="section-icon-wrap doc-bg">
							<SvgIcon :path="docIcon" :size="32" color="#f59e0b" :strokeWidth="1.8" />
						</view>
						<text class="section-title-inline">相关文档</text>
						<text class="section-count">{{ task.documents.length }}份</text>
					</view>
					<view class="doc-item" v-for="(doc, i) in task.documents" :key="'doc-'+i" @tap="onDocTap(doc)">
						<view class="doc-file-icon">
							<text class="doc-file-ext">{{ getFileExt(doc.name) }}</text>
						</view>
						<view class="doc-info">
							<text class="doc-name">{{ doc.name }}</text>
							<text class="doc-size">{{ doc.size }}</text>
						</view>
						<text class="doc-open">查看</text>
					</view>
				</view>

				<!-- 操作视频 -->
				<view class="section-card" v-if="task.videos && task.videos.length > 0">
					<view class="section-header">
						<view class="section-icon-wrap video-bg">
							<SvgIcon :path="videoIcon" :size="32" color="#e84d4d" :strokeWidth="1.8" />
						</view>
						<text class="section-title-inline">操作视频</text>
						<text class="section-count">{{ task.videos.length }}个</text>
					</view>
					<view class="video-item" v-for="(v, i) in task.videos" :key="'vid-'+i" @tap="onVideoTap(v)">
						<view class="video-thumb">
							<text class="video-play-icon">▶</text>
						</view>
						<view class="video-info">
							<text class="video-name">{{ v.name }}</text>
							<text class="video-dur">时长 {{ v.duration }}</text>
						</view>
					</view>
				</view>

				<!-- 备品备件 -->
				<view class="section-card" v-if="task.spareParts && task.spareParts.length > 0">
					<view class="section-header">
						<view class="section-icon-wrap spare-bg">
							<SvgIcon :path="spareIcon" :size="32" color="#8b5cf6" :strokeWidth="1.8" />
						</view>
						<text class="section-title-inline">备品备件</text>
						<text class="section-count">{{ task.spareParts.length }}项</text>
					</view>
					<view class="spare-table">
						<view class="spare-head">
							<text class="spare-th" style="flex:2;">名称</text>
							<text class="spare-th" style="flex:1.5;">规格</text>
							<text class="spare-th" style="flex:1;">数量</text>
						</view>
						<view class="spare-row" v-for="(sp, i) in task.spareParts" :key="'sp-'+i">
							<text class="spare-td" style="flex:2;">{{ sp.name }}</text>
							<text class="spare-td spec" style="flex:1.5;">{{ sp.spec }}</text>
							<text class="spare-td" style="flex:1;">{{ sp.quantity }} {{ sp.unit }}</text>
						</view>
					</view>
				</view>

				<!-- 确认型检查项 -->
				<view class="section-card" v-if="confirmItems.length > 0">
					<text class="section-title">确认型检查项</text>
					<text class="section-desc">逐项检查，勾选合格或不合格</text>

					<view class="check-item-wrap" v-for="(item, i) in confirmItems" :key="item.id">
						<view class="check-item">
							<view class="check-left">
								<text class="check-seq">{{ i + 1 }}</text>
								<text class="check-name">{{ item.name }}</text>
							</view>
							<view class="check-right" v-if="editable">
								<view class="check-btn pass" :class="{ on: item.value === true }" @tap="setConfirm(item, true)">
									<text class="check-btn-text" :class="{ on: item.value === true }">✓ 合格</text>
								</view>
								<view class="check-btn fail" :class="{ on: item.value === false }" @tap="setConfirm(item, false)">
									<text class="check-btn-text fail-text" :class="{ on: item.value === false }">✗ 不合格</text>
								</view>
							</view>
							<view class="check-right" v-else>
								<text class="result-pass" v-if="item.value === true">✓ 合格</text>
								<text class="result-fail" v-else-if="item.value === false">✗ 不合格</text>
								<text class="result-none" v-else>—</text>
							</view>
						</view>
						<!-- 不合格异常提示条 -->
						<view class="anomaly-bar" v-if="item.value === false" @tap="openAnomalyPopup(item)">
							<text class="anomaly-icon">⚠️</text>
							<text class="anomaly-text">发现异常，点击记录</text>
							<text class="anomaly-arrow">›</text>
							<view class="anomaly-recorded" v-if="anomalyMap[item.id]">
								<text class="anomaly-recorded-text">已记录</text>
							</view>
						</view>
					</view>
				</view>

				<!-- 数值型检查项 -->
				<view class="section-card" v-if="numericItems.length > 0">
					<text class="section-title">数值型检查项</text>
					<text class="section-desc">填写实测数值，超限自动标红</text>

					<view class="num-item-wrap" v-for="(item, i) in numericItems" :key="item.id">
						<view class="num-item">
							<view class="num-header">
								<text class="num-seq">{{ i + 1 }}</text>
								<text class="num-name">{{ item.name }}</text>
							</view>
							<view class="num-range">
								<text class="range-text">下限 {{ item.lower }}{{ item.unit }}</text>
								<text class="range-std">标准 {{ item.standard }}{{ item.unit }}</text>
								<text class="range-text">上限 {{ item.upper }}{{ item.unit }}</text>
							</view>
							<view class="num-input-row" v-if="editable">
								<input class="num-input" :class="{ danger: isOutOfRange(item), ok: isInRange(item) }"
									type="digit" :placeholder="'输入' + item.name"
									:value="item.value !== null ? String(item.value) : ''"
									@input="onNumInput(item, $event)" />
								<text class="num-unit">{{ item.unit }}</text>
								<text class="num-status-icon" v-if="item.value !== null">
									{{ isOutOfRange(item) ? '⚠️' : '✅' }}
								</text>
							</view>
							<view class="num-result-row" v-else>
								<text class="num-result" :class="{ danger: isOutOfRange(item) }">
									{{ item.value !== null ? item.value + ' ' + item.unit : '—' }}
								</text>
								<text class="num-status-icon" v-if="item.value !== null">
									{{ isOutOfRange(item) ? '⚠️' : '✅' }}
								</text>
							</view>
						</view>
						<!-- 超限异常提示条 -->
						<view class="anomaly-bar" v-if="isOutOfRange(item)" @tap="openAnomalyPopup(item)">
							<text class="anomaly-icon">⚠️</text>
							<text class="anomaly-text">发现异常，点击记录</text>
							<text class="anomaly-arrow">›</text>
							<view class="anomaly-recorded" v-if="anomalyMap[item.id]">
								<text class="anomaly-recorded-text">已记录</text>
							</view>
						</view>
					</view>
				</view>

				<!-- 现场拍照（仅可编辑时） -->
				<view class="section-card" v-if="editable">
					<text class="section-title">现场拍照</text>
					<view class="photo-list">
						<view class="photo-item" v-for="(p, i) in photos" :key="i" @tap="previewPhoto(i)">
							<image class="photo-img" :src="p" mode="aspectFill" />
							<view class="photo-del" @tap.stop="removePhoto(i)">
								<text class="photo-del-text">×</text>
							</view>
						</view>
						<view class="photo-add" @tap="addPhoto" v-if="photos.length < 9">
							<text class="photo-add-icon">+</text>
							<text class="photo-add-text">拍照</text>
						</view>
					</view>
				</view>

				<!-- 备注 -->
				<view class="section-card" v-if="editable">
					<text class="section-title">备注</text>
					<textarea class="remark-input" v-model="remark" placeholder="填写备注信息（可选）"
						placeholder-style="color:#b0b8c8" :maxlength="500" />
				</view>

				<!-- 审核信息 -->
				<view class="section-card" v-if="task.reviewer">
					<text class="section-title">审核信息</text>
					<view class="review-info">
						<view class="info-cell">
							<text class="cell-label">审核人</text>
							<text class="cell-value">{{ task.reviewer }}</text>
						</view>
						<view class="info-cell" v-if="task.reviewTime">
							<text class="cell-label">审核时间</text>
							<text class="cell-value">{{ task.reviewTime }}</text>
						</view>
						<view class="info-cell" v-if="task.reviewResult">
							<text class="cell-label">审核结果</text>
							<text class="cell-value" :style="{ color: task.reviewResult === 'pass' ? '#10b981' : '#e84d4d' }">
								{{ task.reviewResult === 'pass' ? '通过' : '驳回' }}
							</text>
						</view>
					</view>
				</view>

				<view style="height: 40rpx;"></view>
			</view>
		</scroll-view>

		<!-- 底部操作栏 -->
		<view class="bottom-bar" v-if="task && editable">
			<view class="bar-btn save" @tap="onSave">
				<text class="bar-btn-text save-text">暂存</text>
			</view>
			<view class="bar-btn submit" @tap="onSubmit">
				<text class="bar-btn-text submit-text">{{ task.status === 'pending' ? '开始执行' : '提交完成' }}</text>
			</view>
		</view>

		<!-- ============ 异常记录弹窗 ============ -->
		<view class="popup-mask" v-if="anomalyPopup" @tap="closeAnomalyPopup"></view>
		<view class="popup-panel" :class="{ show: anomalyPopup }">
			<view class="popup-header">
				<text class="popup-title">异常记录</text>
				<view class="popup-close" @tap="closeAnomalyPopup">
					<text class="popup-close-icon">×</text>
				</view>
			</view>

			<!-- 异常项目 -->
			<view class="popup-field">
				<text class="popup-label">异常项目</text>
				<view class="popup-readonly">
					<text class="popup-readonly-text">{{ anomalyItemName }}</text>
				</view>
			</view>

			<!-- 异常描述 -->
			<view class="popup-field">
				<text class="popup-label">异常描述</text>
				<textarea class="popup-textarea" v-model="anomalyDesc"
					placeholder="请详细描述异常情况..."
					placeholder-style="color:#b0b8c8" :maxlength="500" />
			</view>

			<!-- 上传图片 -->
			<view class="popup-field">
				<text class="popup-label">上传图片</text>
				<view class="popup-media-list">
					<view class="popup-media-item" v-for="(img, i) in anomalyImages" :key="'ai-'+i" @tap="previewAnomalyImg(i)">
						<image class="popup-media-thumb" :src="img" mode="aspectFill" />
						<view class="popup-media-del" @tap.stop="anomalyImages.splice(i, 1)">
							<text class="popup-media-del-text">×</text>
						</view>
					</view>
					<view class="popup-media-add" @tap="pickAnomalyImage" v-if="anomalyImages.length < 6">
						<text class="popup-media-add-icon">+</text>
						<text class="popup-media-add-text">图片</text>
					</view>
				</view>
			</view>

			<!-- 上传视频 -->
			<view class="popup-field">
				<text class="popup-label">上传视频</text>
				<view class="popup-media-list">
					<view class="popup-media-item video" v-for="(vid, i) in anomalyVideos" :key="'av-'+i">
						<text class="popup-video-name">视频{{ i + 1 }}</text>
						<view class="popup-media-del" @tap.stop="anomalyVideos.splice(i, 1)">
							<text class="popup-media-del-text">×</text>
						</view>
					</view>
					<view class="popup-media-add" @tap="pickAnomalyVideo" v-if="anomalyVideos.length < 3">
						<text class="popup-media-add-icon">▶</text>
						<text class="popup-media-add-text">视频</text>
					</view>
				</view>
			</view>

			<!-- 温馨提示 -->
			<view class="popup-tip">
				<text class="popup-tip-icon">💡</text>
				<text class="popup-tip-text">温馨提示：请准确描述异常情况，上传现场照片和视频有助于后续分析处理。异常记录将同步至 Web 端，由主管审核确认。</text>
			</view>

			<!-- 底部按钮 -->
			<view class="popup-btns">
				<view class="popup-btn cancel" @tap="closeAnomalyPopup">
					<text class="popup-btn-text cancel-text">取消</text>
				</view>
				<view class="popup-btn confirm" @tap="confirmAnomaly">
					<text class="popup-btn-text confirm-text">确认记录</text>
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
import { TASK_LIST, STATUS_MAP } from '@/data/maintenance.js'
import { requestCameraAndAlbum } from '@/utils/permission.js'
import { themeMixin } from '@/utils/theme.js'

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			scrollHeight: 600,
			taskId: '',
			task: null,
			photos: [],
			remark: '',
			toastShow: false,
			toastMsg: '',
			toastTimer: null,
			// 异常弹窗
			anomalyPopup: false,
			anomalyItemId: '',
			anomalyItemName: '',
			anomalyDesc: '',
			anomalyImages: [],
			anomalyVideos: [],
			anomalyMap: {},  // { itemId: { desc, images, videos } }
			// icons
			backIcon: '<polyline points="15 18 9 12 15 6"/>',
			descIcon: '<path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/><line x1="16" y1="13" x2="8" y2="13"/><line x1="16" y1="17" x2="8" y2="17"/><polyline points="10 9 9 9 8 9"/>',
			docIcon: '<path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/>',
			videoIcon: '<polygon points="23 7 16 12 23 17 23 7"/><rect x="1" y="5" width="15" height="14" rx="2"/>',
			spareIcon: '<path d="M21 16V8a2 2 0 00-1-1.73l-7-4a2 2 0 00-2 0l-7 4A2 2 0 003 8v8a2 2 0 001 1.73l7 4a2 2 0 002 0l7-4A2 2 0 0021 16z"/>',
		}
	},
	computed: {
		confirmItems() {
			return this.task ? this.task.items.filter(i => i.type === 'confirm') : []
		},
		numericItems() {
			return this.task ? this.task.items.filter(i => i.type === 'numeric') : []
		},
		editable() {
			return this.task && (this.task.status === 'pending' || this.task.status === 'processing')
		},
		statusLabel() { return STATUS_MAP[this.task.status] ? STATUS_MAP[this.task.status].label : '' },
		statusColor() { return STATUS_MAP[this.task.status] ? STATUS_MAP[this.task.status].color : '#7a8599' },
		statusBg() { return STATUS_MAP[this.task.status] ? STATUS_MAP[this.task.status].bg : '' },
	},
	onLoad(options) {
		this.taskId = options.id || ''
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		const topH = this.statusBarHeight + 44
		this.scrollHeight = sys.windowHeight - topH - 60

		const found = TASK_LIST.find(t => t.id === this.taskId)
		if (found) {
			this.task = JSON.parse(JSON.stringify(found))
		}
	},
	methods: {
		// ===== 确认型 =====
		setConfirm(item, val) {
			item.value = val
		},

		// ===== 数值型 =====
		onNumInput(item, e) {
			const v = e.detail.value
			item.value = v === '' ? null : parseFloat(v)
		},
		isOutOfRange(item) {
			if (item.value === null || item.value === undefined) return false
			return item.value < item.lower || item.value > item.upper
		},
		isInRange(item) {
			if (item.value === null || item.value === undefined) return false
			return item.value >= item.lower && item.value <= item.upper
		},

		// ===== 文档/视频 =====
		getFileExt(name) {
			const ext = name.split('.').pop().toUpperCase()
			return ext.length > 4 ? ext.substring(0, 4) : ext
		},
		onDocTap(doc) {
			this.showToast('打开文档: ' + doc.name)
		},
		onVideoTap(v) {
			this.showToast('播放视频: ' + v.name)
		},

		// ===== 拍照 =====
		async addPhoto() {
			const ok = await requestCameraAndAlbum()
			if (!ok) return
			uni.chooseImage({
				count: 9 - this.photos.length,
				sizeType: ['compressed'],
				sourceType: ['camera', 'album'],
				success: (res) => {
					this.photos = this.photos.concat(res.tempFilePaths)
				}
			})
		},
		previewPhoto(idx) {
			uni.previewImage({ urls: this.photos, current: this.photos[idx] })
		},
		removePhoto(idx) {
			this.photos.splice(idx, 1)
		},

		// ===== 异常记录弹窗 =====
		openAnomalyPopup(item) {
			this.anomalyItemId = item.id
			this.anomalyItemName = item.name
			// 如果已有记录，回填
			const existing = this.anomalyMap[item.id]
			if (existing) {
				this.anomalyDesc = existing.desc || ''
				this.anomalyImages = existing.images ? [...existing.images] : []
				this.anomalyVideos = existing.videos ? [...existing.videos] : []
			} else {
				this.anomalyDesc = ''
				this.anomalyImages = []
				this.anomalyVideos = []
			}
			this.anomalyPopup = true
		},
		closeAnomalyPopup() {
			this.anomalyPopup = false
		},
		async pickAnomalyImage() {
			const ok = await requestCameraAndAlbum()
			if (!ok) return
			uni.chooseImage({
				count: 6 - this.anomalyImages.length,
				sizeType: ['compressed'],
				sourceType: ['camera', 'album'],
				success: (res) => {
					this.anomalyImages = this.anomalyImages.concat(res.tempFilePaths)
				}
			})
		},
		previewAnomalyImg(idx) {
			uni.previewImage({ urls: this.anomalyImages, current: this.anomalyImages[idx] })
		},
		async pickAnomalyVideo() {
			const ok = await requestCameraAndAlbum()
			if (!ok) return
			uni.chooseVideo({
				sourceType: ['camera', 'album'],
				maxDuration: 60,
				success: (res) => {
					this.anomalyVideos.push(res.tempFilePath)
				}
			})
		},
		confirmAnomaly() {
			if (!this.anomalyDesc.trim()) {
				this.showToast('请填写异常描述')
				return
			}
			// 保存到 anomalyMap
			this.$set(this.anomalyMap, this.anomalyItemId, {
				desc: this.anomalyDesc,
				images: [...this.anomalyImages],
				videos: [...this.anomalyVideos],
				time: this.formatNow(),
			})
			this.anomalyPopup = false
			this.showToast('异常已记录')
		},

		// ===== 底部操作 =====
		onSave() {
			this.showToast('已暂存')
		},
		onSubmit() {
			if (this.task.status === 'pending') {
				this.task.status = 'processing'
				this.task.startTime = this.formatNow()
				this.showToast('已开始执行')
				const sys = uni.getSystemInfoSync()
				this.scrollHeight = sys.windowHeight - this.statusBarHeight - 44 - 60
			} else {
				const unfilled = this.task.items.filter(i => i.value === null)
				if (unfilled.length > 0) {
					this.showToast('还有 ' + unfilled.length + ' 项未填写')
					return
				}
				// 检查不合格项是否都记录了异常
				const failItems = this.task.items.filter(i => {
					if (i.type === 'confirm' && i.value === false) return true
					if (i.type === 'numeric' && this.isOutOfRange(i)) return true
					return false
				})
				const unrecorded = failItems.filter(i => !this.anomalyMap[i.id])
				if (unrecorded.length > 0) {
					this.showToast('还有 ' + unrecorded.length + ' 项异常未记录')
					return
				}
				this.task.status = 'completed'
				this.task.endTime = this.formatNow()
				this.showToast('提交成功，等待审核')
				setTimeout(() => { this.goBack() }, 1000)
			}
		},
		formatNow() {
			const d = new Date()
			const pad = n => (n < 10 ? '0' + n : n)
			return d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate()) + ' ' + pad(d.getHours()) + ':' + pad(d.getMinutes())
		},
		goBack() {
			uni.navigateBack({ delta: 1 })
		},
		showToast(msg) {
			this.toastMsg = msg
			this.toastShow = true
			clearTimeout(this.toastTimer)
			this.toastTimer = setTimeout(() => { this.toastShow = false }, 1500)
		},
	}
}
</script>

<style scoped>
.page {
	min-height: 100vh;
	background: #f0f4f8;
}

/* ===== 导航栏 ===== */
.top-bar {
	background: linear-gradient(135deg, #3b7dff 0%, #2b6eff 40%, #5a93ff 100%);
	z-index: 10;
}
.top-bar-inner {
	height: 88rpx;
	display: flex;
	align-items: center;
	justify-content: space-between;
	padding: 0 24rpx;
}
.back-btn {
	width: 72rpx;
	height: 72rpx;
	display: flex;
	align-items: center;
	justify-content: center;
}
.top-title {
	font-size: 32rpx;
	font-weight: 700;
	color: #ffffff;
	max-width: 480rpx;
	overflow: hidden;
	text-overflow: ellipsis;
	white-space: nowrap;
}

/* ===== 内容 ===== */
.scroll-area { position: relative; }
.content { padding: 24rpx 24rpx 0; }

/* ===== 卡片通用 ===== */
.info-card, .section-card {
	background: #ffffff;
	border-radius: 28rpx;
	padding: 28rpx 32rpx;
	margin-bottom: 20rpx;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	box-shadow: 0 4rpx 24rpx rgba(0, 0, 0, 0.04);
}

.info-header {
	display: flex;
	flex-direction: row;
	justify-content: space-between;
	align-items: center;
	margin-bottom: 24rpx;
}
.info-card-title {
	font-size: 30rpx;
	font-weight: 700;
	color: #1a2233;
}
.status-tag {
	padding: 6rpx 20rpx;
	border-radius: 40rpx;
}
.status-tag-text {
	font-size: 22rpx;
	font-weight: 600;
}

.info-grid, .review-info {
	display: flex;
	flex-direction: row;
	flex-wrap: wrap;
}
.info-cell {
	width: 50%;
	margin-bottom: 20rpx;
}
.cell-label {
	font-size: 22rpx;
	color: #7a8599;
	display: block;
	margin-bottom: 4rpx;
}
.cell-value {
	font-size: 26rpx;
	color: #1a2233;
	font-weight: 500;
	display: block;
}

/* ===== 章节头 (带图标) ===== */
.section-header {
	display: flex;
	flex-direction: row;
	align-items: center;
	margin-bottom: 24rpx;
}
.section-icon-wrap {
	width: 56rpx;
	height: 56rpx;
	border-radius: 16rpx;
	display: flex;
	align-items: center;
	justify-content: center;
	margin-right: 16rpx;
	flex-shrink: 0;
}
.desc-bg { background: rgba(43, 110, 255, 0.08); }
.doc-bg { background: rgba(245, 158, 11, 0.08); }
.video-bg { background: rgba(232, 77, 77, 0.08); }
.spare-bg { background: rgba(139, 92, 246, 0.08); }

.section-title-inline {
	font-size: 30rpx;
	font-weight: 700;
	color: #1a2233;
	flex: 1;
}
.section-count {
	font-size: 22rpx;
	color: #7a8599;
	flex-shrink: 0;
}

.section-title {
	font-size: 30rpx;
	font-weight: 700;
	color: #1a2233;
	display: block;
	margin-bottom: 8rpx;
}
.section-desc {
	font-size: 22rpx;
	color: #7a8599;
	display: block;
	margin-bottom: 28rpx;
}

/* ===== 任务描述 ===== */
.desc-text {
	font-size: 26rpx;
	color: #4a5568;
	line-height: 1.7;
}

/* ===== 文档列表 ===== */
.doc-item {
	display: flex;
	flex-direction: row;
	align-items: center;
	padding: 20rpx 0;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.04);
}
.doc-item:last-child { border-bottom: none; }
.doc-file-icon {
	width: 72rpx;
	height: 72rpx;
	border-radius: 16rpx;
	background: linear-gradient(135deg, #f59e0b, #d97706);
	display: flex;
	align-items: center;
	justify-content: center;
	margin-right: 20rpx;
	flex-shrink: 0;
}
.doc-file-ext {
	font-size: 20rpx;
	font-weight: 700;
	color: #ffffff;
}
.doc-info { flex: 1; }
.doc-name {
	font-size: 26rpx;
	color: #1a2233;
	font-weight: 500;
	display: block;
}
.doc-size {
	font-size: 22rpx;
	color: #7a8599;
	margin-top: 4rpx;
	display: block;
}
.doc-open {
	font-size: 24rpx;
	color: #2b6eff;
	font-weight: 600;
	flex-shrink: 0;
}

/* ===== 视频列表 ===== */
.video-item {
	display: flex;
	flex-direction: row;
	align-items: center;
	padding: 20rpx 0;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.04);
}
.video-item:last-child { border-bottom: none; }
.video-thumb {
	width: 120rpx;
	height: 80rpx;
	border-radius: 12rpx;
	background: linear-gradient(135deg, #1a2233, #2d3748);
	display: flex;
	align-items: center;
	justify-content: center;
	margin-right: 20rpx;
	flex-shrink: 0;
}
.video-play-icon {
	font-size: 28rpx;
	color: #ffffff;
}
.video-info { flex: 1; }
.video-name {
	font-size: 26rpx;
	color: #1a2233;
	font-weight: 500;
	display: block;
}
.video-dur {
	font-size: 22rpx;
	color: #7a8599;
	margin-top: 4rpx;
	display: block;
}

/* ===== 备品备件 ===== */
.spare-table { margin-top: 8rpx; }
.spare-head {
	display: flex;
	flex-direction: row;
	padding: 12rpx 0;
	border-bottom: 2rpx solid rgba(0, 0, 0, 0.06);
}
.spare-th {
	font-size: 22rpx;
	color: #7a8599;
	font-weight: 600;
}
.spare-row {
	display: flex;
	flex-direction: row;
	padding: 18rpx 0;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.04);
}
.spare-row:last-child { border-bottom: none; }
.spare-td {
	font-size: 26rpx;
	color: #1a2233;
}
.spare-td.spec {
	color: #7a8599;
	font-size: 24rpx;
}

/* ===== 确认型检查项 ===== */
.check-item-wrap, .num-item-wrap {
	margin-bottom: 0;
}
.check-item {
	display: flex;
	flex-direction: row;
	align-items: center;
	justify-content: space-between;
	padding: 20rpx 0;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.04);
}
.check-left {
	display: flex;
	flex-direction: row;
	align-items: center;
	flex: 1;
}
.check-seq {
	width: 44rpx;
	height: 44rpx;
	border-radius: 50%;
	background: #f0f4f8;
	font-size: 22rpx;
	color: #7a8599;
	font-weight: 600;
	margin-right: 16rpx;
	flex-shrink: 0;
	text-align: center;
	line-height: 44rpx;
}
.check-name {
	font-size: 26rpx;
	color: #1a2233;
	flex: 1;
}
.check-right {
	display: flex;
	flex-direction: row;
	flex-shrink: 0;
	margin-left: 16rpx;
}
.check-btn {
	padding: 10rpx 20rpx;
	border-radius: 24rpx;
	border: 1rpx solid rgba(0, 0, 0, 0.08);
	margin-left: 12rpx;
}
.check-btn.pass.on {
	background: rgba(16, 185, 129, 0.1);
	border-color: rgba(16, 185, 129, 0.3);
}
.check-btn.fail.on {
	background: rgba(232, 77, 77, 0.1);
	border-color: rgba(232, 77, 77, 0.3);
}
.check-btn-text {
	font-size: 22rpx;
	color: #7a8599;
	font-weight: 500;
}
.check-btn-text.on { color: #10b981; }
.check-btn-text.fail-text.on { color: #e84d4d; }

.result-pass { font-size: 24rpx; color: #10b981; font-weight: 600; }
.result-fail { font-size: 24rpx; color: #e84d4d; font-weight: 600; }
.result-none { font-size: 24rpx; color: #b0b8c8; }

/* ===== 异常提示条 ===== */
.anomaly-bar {
	display: flex;
	flex-direction: row;
	align-items: center;
	background: rgba(232, 77, 77, 0.06);
	border: 1rpx solid rgba(232, 77, 77, 0.15);
	border-radius: 16rpx;
	padding: 16rpx 24rpx;
	margin-top: 8rpx;
	margin-bottom: 12rpx;
}
.anomaly-icon {
	font-size: 28rpx;
	margin-right: 12rpx;
}
.anomaly-text {
	font-size: 24rpx;
	color: #e84d4d;
	font-weight: 600;
	flex: 1;
}
.anomaly-arrow {
	font-size: 32rpx;
	color: #e84d4d;
	margin-left: 12rpx;
}
.anomaly-recorded {
	padding: 4rpx 16rpx;
	border-radius: 20rpx;
	background: rgba(16, 185, 129, 0.1);
	margin-left: 12rpx;
}
.anomaly-recorded-text {
	font-size: 20rpx;
	color: #10b981;
	font-weight: 600;
}

/* ===== 数值型检查项 ===== */
.num-item {
	padding: 24rpx 0;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.04);
}
.num-header {
	display: flex;
	flex-direction: row;
	align-items: center;
	margin-bottom: 12rpx;
}
.num-seq {
	width: 44rpx;
	height: 44rpx;
	border-radius: 50%;
	background: #f0f4f8;
	font-size: 22rpx;
	color: #7a8599;
	font-weight: 600;
	margin-right: 16rpx;
	flex-shrink: 0;
	text-align: center;
	line-height: 44rpx;
}
.num-name {
	font-size: 26rpx;
	color: #1a2233;
	font-weight: 500;
}
.num-range {
	display: flex;
	flex-direction: row;
	justify-content: space-between;
	background: #f5f7fa;
	border-radius: 16rpx;
	padding: 12rpx 24rpx;
	margin-bottom: 16rpx;
}
.range-text { font-size: 22rpx; color: #7a8599; }
.range-std { font-size: 22rpx; color: #2b6eff; font-weight: 600; }

.num-input-row {
	display: flex;
	flex-direction: row;
	align-items: center;
}
.num-input {
	flex: 1;
	height: 76rpx;
	background: #f5f7fa;
	border: 2rpx solid rgba(0, 0, 0, 0.06);
	border-radius: 20rpx;
	padding: 0 24rpx;
	font-size: 30rpx;
	font-weight: 600;
	color: #1a2233;
}
.num-input.danger {
	border-color: #e84d4d;
	background: rgba(232, 77, 77, 0.04);
	color: #e84d4d;
}
.num-input.ok {
	border-color: rgba(16, 185, 129, 0.3);
	background: rgba(16, 185, 129, 0.04);
}
.num-unit { font-size: 24rpx; color: #7a8599; margin-left: 16rpx; flex-shrink: 0; }
.num-status-icon { font-size: 32rpx; margin-left: 12rpx; flex-shrink: 0; }
.num-result-row { display: flex; flex-direction: row; align-items: center; }
.num-result { font-size: 30rpx; font-weight: 600; color: #1a2233; }
.num-result.danger { color: #e84d4d; }

/* ===== 拍照 ===== */
.photo-list {
	display: flex;
	flex-direction: row;
	flex-wrap: wrap;
	margin-top: 16rpx;
}
.photo-item {
	width: 180rpx;
	height: 180rpx;
	border-radius: 20rpx;
	overflow: hidden;
	margin-right: 16rpx;
	margin-bottom: 16rpx;
	position: relative;
}
.photo-img { width: 180rpx; height: 180rpx; }
.photo-del {
	position: absolute;
	top: 6rpx;
	right: 6rpx;
	width: 40rpx;
	height: 40rpx;
	border-radius: 50%;
	background: rgba(0, 0, 0, 0.5);
	display: flex;
	align-items: center;
	justify-content: center;
}
.photo-del-text { color: #ffffff; font-size: 28rpx; font-weight: 700; }
.photo-add {
	width: 180rpx;
	height: 180rpx;
	border-radius: 20rpx;
	border: 2rpx dashed rgba(0, 0, 0, 0.12);
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
	margin-right: 16rpx;
	margin-bottom: 16rpx;
}
.photo-add-icon { font-size: 48rpx; color: #b0b8c8; line-height: 1; }
.photo-add-text { font-size: 22rpx; color: #b0b8c8; margin-top: 4rpx; }

/* ===== 备注 ===== */
.remark-input {
	width: 100%;
	min-height: 160rpx;
	background: #f5f7fa;
	border-radius: 20rpx;
	padding: 20rpx 24rpx;
	font-size: 26rpx;
	color: #1a2233;
	margin-top: 16rpx;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
}

/* ===== 底部操作栏 ===== */
.bottom-bar {
	position: fixed;
	bottom: 0;
	left: 0;
	right: 0;
	height: 120rpx;
	background: #ffffff;
	border-top: 1rpx solid rgba(0, 0, 0, 0.06);
	display: flex;
	flex-direction: row;
	align-items: center;
	justify-content: flex-end;
	padding: 0 32rpx;
	padding-bottom: constant(safe-area-inset-bottom);
	padding-bottom: env(safe-area-inset-bottom);
	z-index: 50;
}
.bar-btn {
	height: 80rpx;
	border-radius: 40rpx;
	display: flex;
	align-items: center;
	justify-content: center;
	padding: 0 48rpx;
	margin-left: 20rpx;
}
.bar-btn.save {
	background: #f0f4f8;
	border: 1rpx solid rgba(0, 0, 0, 0.08);
}
.bar-btn.submit {
	background: linear-gradient(135deg, #2b6eff, #3b7dff);
	box-shadow: 0 4rpx 20rpx rgba(43, 110, 255, 0.25);
}
.bar-btn-text { font-size: 28rpx; font-weight: 600; }
.save-text { color: #7a8599; }
.submit-text { color: #ffffff; }

/* ==============================
   异常记录弹窗
   ============================== */
.popup-mask {
	position: fixed;
	top: 0;
	left: 0;
	right: 0;
	bottom: 0;
	background: rgba(0, 0, 0, 0.5);
	z-index: 200;
}
.popup-panel {
	position: fixed;
	bottom: 0;
	left: 0;
	right: 0;
	background: #ffffff;
	border-radius: 36rpx 36rpx 0 0;
	z-index: 201;
	max-height: 85vh;
	overflow-y: auto;
	padding: 0 36rpx 36rpx;
	transform: translateY(100%);
	transition: transform 0.35s ease;
	padding-bottom: constant(safe-area-inset-bottom);
	padding-bottom: env(safe-area-inset-bottom);
}
.popup-panel.show {
	transform: translateY(0);
}

.popup-header {
	display: flex;
	flex-direction: row;
	align-items: center;
	justify-content: space-between;
	padding: 32rpx 0 24rpx;
	border-bottom: 1rpx solid rgba(0, 0, 0, 0.06);
}
.popup-title {
	font-size: 34rpx;
	font-weight: 700;
	color: #1a2233;
}
.popup-close {
	width: 56rpx;
	height: 56rpx;
	border-radius: 50%;
	background: #f0f4f8;
	display: flex;
	align-items: center;
	justify-content: center;
}
.popup-close-icon {
	font-size: 32rpx;
	color: #7a8599;
	font-weight: 700;
}

.popup-field {
	margin-top: 28rpx;
}
.popup-label {
	font-size: 26rpx;
	font-weight: 600;
	color: #1a2233;
	display: block;
	margin-bottom: 12rpx;
}
.popup-readonly {
	background: #f5f7fa;
	border-radius: 16rpx;
	padding: 16rpx 24rpx;
}
.popup-readonly-text {
	font-size: 26rpx;
	color: #4a5568;
}
.popup-textarea {
	width: 100%;
	min-height: 160rpx;
	background: #f5f7fa;
	border-radius: 16rpx;
	padding: 20rpx 24rpx;
	font-size: 26rpx;
	color: #1a2233;
	border: 2rpx solid rgba(0, 0, 0, 0.06);
}

/* 弹窗媒体上传 */
.popup-media-list {
	display: flex;
	flex-direction: row;
	flex-wrap: wrap;
}
.popup-media-item {
	width: 140rpx;
	height: 140rpx;
	border-radius: 16rpx;
	overflow: hidden;
	margin-right: 16rpx;
	margin-bottom: 16rpx;
	position: relative;
}
.popup-media-item.video {
	background: linear-gradient(135deg, #1a2233, #2d3748);
	display: flex;
	align-items: center;
	justify-content: center;
}
.popup-video-name {
	font-size: 22rpx;
	color: #ffffff;
}
.popup-media-thumb { width: 140rpx; height: 140rpx; }
.popup-media-del {
	position: absolute;
	top: 4rpx;
	right: 4rpx;
	width: 36rpx;
	height: 36rpx;
	border-radius: 50%;
	background: rgba(0, 0, 0, 0.5);
	display: flex;
	align-items: center;
	justify-content: center;
}
.popup-media-del-text { color: #ffffff; font-size: 24rpx; font-weight: 700; }
.popup-media-add {
	width: 140rpx;
	height: 140rpx;
	border-radius: 16rpx;
	border: 2rpx dashed rgba(0, 0, 0, 0.12);
	display: flex;
	flex-direction: column;
	align-items: center;
	justify-content: center;
	margin-right: 16rpx;
	margin-bottom: 16rpx;
}
.popup-media-add-icon { font-size: 40rpx; color: #b0b8c8; line-height: 1; }
.popup-media-add-text { font-size: 20rpx; color: #b0b8c8; margin-top: 4rpx; }

/* 温馨提示 */
.popup-tip {
	display: flex;
	flex-direction: row;
	background: rgba(43, 110, 255, 0.06);
	border-radius: 16rpx;
	padding: 20rpx 24rpx;
	margin-top: 28rpx;
}
.popup-tip-icon {
	font-size: 28rpx;
	margin-right: 12rpx;
	flex-shrink: 0;
}
.popup-tip-text {
	font-size: 22rpx;
	color: #4a5568;
	line-height: 1.6;
}

/* 弹窗按钮 */
.popup-btns {
	display: flex;
	flex-direction: row;
	margin-top: 32rpx;
}
.popup-btn {
	flex: 1;
	height: 84rpx;
	border-radius: 42rpx;
	display: flex;
	align-items: center;
	justify-content: center;
	margin-right: 20rpx;
}
.popup-btn:last-child { margin-right: 0; }
.popup-btn.cancel {
	background: #f0f4f8;
	border: 1rpx solid rgba(0, 0, 0, 0.08);
}
.popup-btn.confirm {
	background: linear-gradient(135deg, #e84d4d, #d43a3a);
	box-shadow: 0 4rpx 20rpx rgba(232, 77, 77, 0.25);
}
.popup-btn-text { font-size: 28rpx; font-weight: 600; }
.cancel-text { color: #7a8599; }
.confirm-text { color: #ffffff; }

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
</style>
