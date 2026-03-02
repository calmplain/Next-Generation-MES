<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">

		<!-- 自定义导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<text class="top-title">AI 智能助手</text>
				<view class="top-actions">
					<view class="top-action-btn" @tap="ttsEnabled = !ttsEnabled">
						<SvgIcon :path="ttsEnabled ? ttsOnIcon : ttsOffIcon" :size="34" :color="ttsEnabled ? '#ffffff' : '#7a8599'" :strokeWidth="1.8" />
					</view>
					<view class="top-action-btn" @tap="clearChat" v-if="messages.length > 0">
						<SvgIcon :path="clearIcon" :size="34" color="#7a8599" :strokeWidth="1.8" />
					</view>
				</view>
			</view>
		</view>

		<!-- 聊天内容区 -->
		<scroll-view scroll-y class="chat-area" :scroll-into-view="scrollToId"
			:style="{ height: chatHeight + 'px' }" :scroll-with-animation="true">

			<!-- 欢迎页（无消息时显示） -->
			<view class="welcome" v-if="messages.length === 0">
				<view class="ai-avatar-big">
					<SvgIcon :path="aiIcon" :size="72" color="#ffffff" :strokeWidth="1.6" />
				</view>
				<text class="welcome-title">你好，我是工厂 AI 助手</text>
				<text class="welcome-desc">我可以帮你查询设备状态、分析质量数据、排查报警问题</text>

				<view class="quick-section">
					<text class="quick-title">试试问我：</text>
					<view class="quick-list">
						<view class="quick-chip" v-for="(q, i) in quickQuestions" :key="i" @tap="sendQuick(q)">
							<text class="quick-text">{{ q }}</text>
						</view>
					</view>
				</view>
			</view>

			<!-- 消息列表 -->
			<view class="msg-list" v-if="messages.length > 0">
				<view class="msg-item" :class="msg.role" v-for="(msg, i) in messages" :key="i" :id="'msg-'+i">
					<!-- AI 消息 -->
					<view class="ai-row" v-if="msg.role === 'ai'">
						<view class="ai-avatar-sm">
							<SvgIcon :path="aiIcon" :size="36" color="#ffffff" :strokeWidth="1.6" />
						</view>
						<view class="bubble bubble-ai">
							<text class="bubble-text">{{ msg.text }}</text>
						</view>
					</view>
					<!-- 用户文本消息 -->
					<view class="user-row" v-else-if="msg.type === 'text' || !msg.type">
						<view class="bubble bubble-user">
							<text class="bubble-text-user">{{ msg.text }}</text>
						</view>
					</view>
					<!-- 用户图片消息 -->
					<view class="user-row" v-else-if="msg.type === 'image'">
						<view class="bubble-img-wrap" @tap="previewImage(msg.image)">
							<image class="bubble-img" :src="msg.image" mode="widthFix" />
						</view>
					</view>
					<!-- 用户语音消息 -->
					<view class="user-row" v-else-if="msg.type === 'voice'">
						<view class="bubble bubble-user bubble-voice" @tap="playVoice(msg, i)">
							<SvgIcon :path="voicePlayIcon" :size="36" color="#ffffff" :strokeWidth="2" />
							<text class="voice-duration">{{ msg.duration }}″</text>
							<view class="voice-waves" v-if="playingIdx === i">
								<view class="vw vw1"></view>
								<view class="vw vw2"></view>
								<view class="vw vw3"></view>
							</view>
						</view>
					</view>
				</view>

				<!-- AI 正在思考 -->
				<view class="msg-item ai" v-if="aiThinking" id="msg-thinking">
					<view class="ai-row">
						<view class="ai-avatar-sm">
							<SvgIcon :path="aiIcon" :size="36" color="#ffffff" :strokeWidth="1.6" />
						</view>
						<view class="bubble bubble-ai thinking-bubble">
							<view class="dot-loading">
								<view class="dot d1"></view>
								<view class="dot d2"></view>
								<view class="dot d3"></view>
							</view>
						</view>
					</view>
				</view>

				<!-- 滚动锚点 -->
				<view id="msg-bottom" style="height: 40rpx;"></view>
			</view>
		</scroll-view>

		<!-- 录音中遮罩（接管触摸事件） -->
		<view class="record-mask" v-if="recording"
			@touchmove.prevent="onRecordMove" @touchend.prevent="onMaskTouchEnd">
			<view class="record-popup">
				<view class="record-wave-ring" :class="{ active: recording }">
					<view class="record-circle"></view>
				</view>
				<text class="record-hint">{{ recordCancel ? '松手取消发送' : '松手发送，上滑取消' }}</text>
				<text class="record-time">{{ recordTime }}″</text>
			</view>
		</view>

		<!-- 输入区域 -->
		<view class="input-bar">
			<view class="input-row">
				<view class="input-btn" :class="{ 'recording-btn': recording }"
					@longpress.prevent="startRecord"
					@touchmove.stop="onRecordMove"
					@touchend.stop="onMicTouchEnd">
					<SvgIcon :path="micIcon" :size="40" :color="recording ? '#e84d4d' : '#7a8599'" :strokeWidth="1.8" />
				</view>
				<view class="input-wrap">
					<input class="input-field" v-model="inputText" placeholder="输入你的问题..."
						placeholder-style="color:#b0b8c8" confirm-type="send" @confirm="sendMessage"
						:disabled="aiThinking" />
				</view>
				<view class="input-btn" @tap="onImageTap">
					<SvgIcon :path="imgIcon" :size="40" color="#7a8599" :strokeWidth="1.8" />
				</view>
				<view class="send-btn" :class="{ active: inputText.trim() }" @tap="sendMessage">
					<SvgIcon :path="sendIcon" :size="36" color="#ffffff" :strokeWidth="2" />
				</view>
			</view>
		</view>

		<!-- 底部导航栏 -->
		<view class="bottom-nav">
			<view class="nav-bg"></view>
			<view class="nav-inner">
				<view class="nav-item" @tap="goHome">
					<SvgIcon :path="navIcons.home" :size="44" color="#7a8599" />
					<text class="nav-label">首页</text>
				</view>
				<view class="nav-item active">
					<SvgIcon :path="navIcons.qa" :size="44" color="#2b6eff" />
					<text class="nav-label active">问答</text>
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
				<view class="nav-item" @tap="goPage('/pages/message/index')">
					<SvgIcon :path="navIcons.msg" :size="44" color="#7a8599" />
					<text class="nav-label">消息</text>
				</view>
				<view class="nav-item" @tap="goPage('/pages/profile/index')">
					<SvgIcon :path="navIcons.me" :size="44" color="#7a8599" />
					<text class="nav-label">我的</text>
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
import { NAV_ICONS } from '@/utils/icons.js'
import { requestPermission, requestCameraAndAlbum } from '@/utils/permission.js'
import { themeMixin } from '@/utils/theme.js'

// 模拟 AI 回复映射
const AI_REPLIES = {
	'今日设备报警汇总': '今日共有 3 条设备报警：\n\n1. CNC-07 主轴温度异常（紧急）\n   · 时间：10分钟前\n   · 温度达 87°C，超出阈值 75°C\n   · 建议：立即停机检查冷却系统\n\n2. A3产线安灯呼叫（处理中）\n   · 时间：25分钟前\n   · 原因：物料短缺\n   · 已通知物料组补料\n\n3. B2产线变频器告警（已恢复）\n   · 时间：1小时前\n   · 自动恢复运行',
	'CNC-07 温度异常怎么处理？': '针对 CNC-07 主轴温度异常，建议按以下步骤排查：\n\n① 检查冷却液液位是否充足\n② 检查冷却泵是否正常运行\n③ 清洗冷却管路，排除堵塞\n④ 检查主轴轴承是否过度磨损\n⑤ 确认环境温度是否过高\n\n当前温度 87°C，阈值 75°C。如冷却系统无异常，建议安排停机维护检查主轴轴承。',
	'A3产线良品率趋势': '近7天 A3 产线良品率趋势：\n\n· 周一  98.2%\n· 周二  97.8%\n· 周三  98.5%\n· 周四  96.1% ⚠️\n· 周五  97.3%\n· 周六  98.6%\n· 今日  98.6%\n\n周四出现明显下降，经排查为换模后首件参数偏差导致。目前已恢复正常水平。',
	'刀具 T-102 还能用多久？': '刀具 T-102（铣刀）当前状态：\n\n· 已加工件数：892 件\n· 标准寿命：1000 件\n· 剩余寿命：约 108 件（8%）\n· 磨损程度：严重\n· 预计可用时长：约 2.5 小时\n\n⚠️ 建议尽快安排换刀，已加入今日换刀计划。备用刀具 T-102-B 库存充足（3把）。',
	'如何申请设备维保工单？': '申请设备维保工单的步骤：\n\n① 进入「设备管理」→「维保计划」→「维修工单」\n② 点击「新建工单」\n③ 选择设备编号和故障类型\n④ 填写故障描述（建议附照片）\n⑤ 选择紧急程度和期望完成时间\n⑥ 提交审批\n\n工单提交后会自动通知维修班组长，紧急工单会同时短信通知。',
	'本周质量异常 TOP5': '本周质量异常 TOP5：\n\n1. 外径尺寸超差 — 23件\n   相关设备：CNC-03、CNC-07\n\n2. 表面粗糙度不合格 — 18件\n   相关设备：CNC-12\n\n3. 螺纹通止规不合格 — 12件\n   相关工序：攻丝\n\n4. 硬度不达标 — 8件\n   相关工序：热处理\n\n5. 外观划伤 — 6件\n   相关工序：装配\n\n总计异常 67 件，较上周减少 12%。',
}

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			chatHeight: 500,
			// navHeight 已移除
			inputText: '',
			messages: [],
			aiThinking: false,
			scrollToId: '',
			toastShow: false,
			toastMsg: '',
			toastTimer: null,
			typingTimer: null,
			// 语音录制
			recording: false,
			recordCancel: false,
			recordTime: 0,
			recordTimer: null,
			recorderManager: null,
			recordStartY: 0,
			// 语音播放
			playingIdx: -1,
			innerAudioCtx: null,
			// AI朗读
			ttsEnabled: false,
			ttsAudio: null,
			ttsPlaying: false,
			navIcons: NAV_ICONS,
			// SVG icon paths
			aiIcon: '<path d="M12 2a2 2 0 012 2c0 .74-.4 1.39-1 1.73V7h1a7 7 0 017 7h1a1 1 0 010 2h-1.07A7 7 0 0113 22h-2a7 7 0 01-6.93-6H3a1 1 0 010-2h1a7 7 0 017-7h1V5.73c-.6-.34-1-.99-1-1.73a2 2 0 012-2z"/><circle cx="9" cy="14" r="1.5" fill="currentColor" stroke="none"/><circle cx="15" cy="14" r="1.5" fill="currentColor" stroke="none"/><path d="M10 18h4" stroke-linecap="round"/>',
			clearIcon: '<polyline points="3 6 5 6 21 6"/><path d="M19 6v14a2 2 0 01-2 2H7a2 2 0 01-2-2V6m3 0V4a2 2 0 012-2h4a2 2 0 012 2v2"/>',
			micIcon: '<path d="M12 1a3 3 0 00-3 3v8a3 3 0 006 0V4a3 3 0 00-3-3z"/><path d="M19 10v2a7 7 0 01-14 0v-2"/><line x1="12" y1="19" x2="12" y2="23"/><line x1="8" y1="23" x2="16" y2="23"/>',
			imgIcon: '<rect x="3" y="3" width="18" height="18" rx="2"/><circle cx="8.5" cy="8.5" r="1.5" fill="currentColor" stroke="none"/><polyline points="21 15 16 10 5 21"/>',
			sendIcon: '<line x1="22" y1="2" x2="11" y2="13"/><polygon points="22 2 15 22 11 13 2 9 22 2"/>',
			voicePlayIcon: '<polygon points="5 3 19 12 5 21 5 3" fill="currentColor" stroke="none"/>',
			ttsOnIcon: '<polygon points="11 5 6 9 2 9 2 15 6 15 11 19 11 5"/><path d="M15.54 8.46a5 5 0 010 7.07"/><path d="M19.07 4.93a10 10 0 010 14.14"/>',
			ttsOffIcon: '<polygon points="11 5 6 9 2 9 2 15 6 15 11 19 11 5"/><line x1="23" y1="9" x2="17" y2="15"/><line x1="17" y1="9" x2="23" y2="15"/>',
			quickQuestions: [
				'今日设备报警汇总',
				'CNC-07 温度异常怎么处理？',
				'A3产线良品率趋势',
				'刀具 T-102 还能用多久？',
				'如何申请设备维保工单？',
				'本周质量异常 TOP5',
			],
		}
	},
	onLoad() {
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		const topBarH = this.statusBarHeight + 44
		const navH = 50
		const inputH = 52 // input-bar 实际高度: padding(16+16rpx) + content(72rpx) = 104rpx ≈ 52px
		this.chatHeight = sys.windowHeight - topBarH - navH - inputH

		// 初始化录音管理器
		this.recorderManager = uni.getRecorderManager()
		this.recorderManager.onStop((res) => {
			const wasCancelled = this.recordCancel
			const duration = this.recordTime
			this.recording = false
			this.recordTime = 0
			clearInterval(this.recordTimer)
			if (wasCancelled) {
				this.showToast('已取消')
				return
			}
			if (duration < 1) {
				this.showToast('录音时间太短')
				return
			}
			// 语音识别转文字
			this.recognizeVoice(res.tempFilePath, duration)
		})
		this.recorderManager.onError(() => {
			this.recording = false
			this.recordTime = 0
			clearInterval(this.recordTimer)
			this.showToast('录音失败，请检查权限')
		})

		// 初始化音频播放器
		this.innerAudioCtx = uni.createInnerAudioContext()
		this.innerAudioCtx.onEnded(() => { this.playingIdx = -1 })
		this.innerAudioCtx.onError(() => {
			this.playingIdx = -1
			this.showToast('播放失败')
		})
	},
	onUnload() {
		if (this.innerAudioCtx) this.innerAudioCtx.destroy()
		clearInterval(this.recordTimer)
		clearTimeout(this.typingTimer)
		// 释放 Android TTS 引擎
		// #ifdef APP-PLUS
		try {
			if (this._androidTts) {
				this._androidTts.stop()
				this._androidTts.shutdown()
				this._androidTts = null
			}
		} catch(e) {}
		// #endif
	},
	methods: {
		// ===== 文本消息 =====
		sendQuick(q) {
			this.inputText = q
			this.sendMessage()
		},
		sendMessage() {
			const text = this.inputText.trim()
			if (!text || this.aiThinking) return
			this.messages.push({ role: 'user', type: 'text', text })
			this.inputText = ''
			this.scrollToBottom()
			this.triggerAiReply(text)
		},
		triggerAiReply(text) {
			this.aiThinking = true
			this.scrollToBottom()
			const replyText = AI_REPLIES[text] || this.getDefaultReply(text)
			setTimeout(() => {
				this.aiThinking = false
				this.messages.push({ role: 'ai', text: '' })
				this.typeWriter(this.messages.length - 1, replyText, 0)
			}, 800 + Math.random() * 600)
		},
		typeWriter(msgIdx, fullText, charIdx) {
			if (charIdx >= fullText.length) {
				// 打字完成，如果TTS开启则朗读
				if (this.ttsEnabled) {
					this.speakText(fullText)
				}
				return
			}
			this.messages[msgIdx].text = fullText.substring(0, charIdx + 1)
			this.$set(this.messages, msgIdx, { ...this.messages[msgIdx] })
			this.scrollToBottom()
			const delay = fullText[charIdx] === '\n' ? 80 : 20
			this.typingTimer = setTimeout(() => {
				this.typeWriter(msgIdx, fullText, charIdx + 1)
			}, delay)
		},
		speakText(text) {
			const cleanText = text.replace(/\n/g, '。').replace(/·/g, '、').replace(/①|②|③|④|⑤/g, '')
			// #ifdef APP-PLUS
			// 直接使用 Android 原生 TextToSpeech（不依赖 Speech 模块，无弹窗问题）
			try {
				if (plus.os.name === 'Android') {
					const mainAct = plus.android.runtimeMainActivity()
					const TextToSpeech = plus.android.importClass('android.speech.tts.TextToSpeech')
					const Locale = plus.android.importClass('java.util.Locale')
					// 复用或创建 TTS 实例
					if (!this._androidTts) {
						this._androidTts = new TextToSpeech(mainAct, null)
						// 给 TTS 引擎一点初始化时间
						setTimeout(() => {
							try {
								this._androidTts.setLanguage(Locale.CHINA)
								// 设置小姐姐语音：音调调高，语速适中
								this._androidTts.setPitch(1.4)
								this._androidTts.setSpeechRate(0.92)
								this._androidTts.speak(cleanText, TextToSpeech.QUEUE_FLUSH, null, 'ai_tts')
							} catch(e) {
								this.showToast('语音引擎初始化失败')
							}
						}, 600)
					} else {
						// 已有实例，直接朗读
						this._androidTts.setPitch(1.4)
						this._androidTts.setSpeechRate(0.92)
						this._androidTts.speak(cleanText, TextToSpeech.QUEUE_FLUSH, null, 'ai_tts')
					}
					return
				}
			} catch(e) {
				console.warn('Android TTS error:', e)
			}
			// iOS 使用 AVSpeechSynthesizer
			try {
				if (plus.os.name === 'iOS') {
					const AVSpeechSynthesizer = plus.ios.importClass('AVSpeechSynthesizer')
					const AVSpeechUtterance = plus.ios.importClass('AVSpeechUtterance')
					const AVSpeechSynthesisVoice = plus.ios.importClass('AVSpeechSynthesisVoice')
					const synth = new AVSpeechSynthesizer()
					const utterance = AVSpeechUtterance.speechUtteranceWithString(cleanText)
					utterance.setPitchMultiplier(1.3)
					utterance.setRate(0.45)
					const voice = AVSpeechSynthesisVoice.voiceWithLanguage('zh-CN')
					if (voice) utterance.setVoice(voice)
					synth.speakUtterance(utterance)
					return
				}
			} catch(e) {}
			this.showToast('AI朗读功能需要系统语音引擎支持')
			// #endif
			// #ifdef H5
			try {
				if (window.speechSynthesis) {
					window.speechSynthesis.cancel()
					const utterance = new SpeechSynthesisUtterance(cleanText)
					utterance.lang = 'zh-CN'
					utterance.rate = 0.95
					utterance.pitch = 1.3
					// 尝试选择女声
					const voices = window.speechSynthesis.getVoices()
					const femaleVoice = voices.find(v => v.lang.startsWith('zh') && (v.name.includes('Female') || v.name.includes('女') || v.name.includes('Ting-Ting') || v.name.includes('Huihui')))
					if (femaleVoice) utterance.voice = femaleVoice
					window.speechSynthesis.speak(utterance)
					return
				}
			} catch(e) {}
			this.showToast('当前浏览器不支持语音朗读')
			// #endif
		},
		getDefaultReply(text) {
			if (text.includes('报警') || text.includes('异常')) {
				return '当前共有 3 条待处理报警。最紧急的是 CNC-07 主轴温度异常（87°C），建议优先处理。需要我详细说明处理步骤吗？'
			}
			if (text.includes('刀具') || text.includes('换刀')) {
				return '当前有 5 把刀具接近寿命预警线。其中 T-102 铣刀剩余寿命仅 8%，建议尽快安排换刀。需要查看详细的刀具清单吗？'
			}
			if (text.includes('良品率') || text.includes('质量')) {
				return '今日整体良品率为 98.6%，较昨日提升 0.3%。A3 产线表现最佳（99.1%），B2 产线略低（97.2%），建议关注 B2 产线的外径尺寸参数。'
			}
			if (text.includes('设备') || text.includes('运行')) {
				return '当前 42/48 台设备运行中，运行率 87.5%。6 台停机设备中：3 台计划维保、2 台待机、1 台故障停机（CNC-07）。'
			}
			if (text.includes('语音')) {
				return '我已收到您的语音消息。根据语音内容分析，您咨询的是设备运行状况。\n\n当前 42/48 台设备运行中，运行率 87.5%。CNC-07 存在主轴温度异常报警，建议优先处理。需要更详细的信息吗？'
			}
			if (text.includes('图片') || text.includes('照片')) {
				return '我已收到您发送的图片。通过图像分析：\n\n· 图片中显示的是设备运行面板\n· 未发现明显异常指标\n· 各参数在正常范围内\n\n如果您发现有异常的地方，可以用文字描述具体位置，我来帮您进一步分析。'
			}
			return '收到你的问题「' + text + '」。这是一个很好的问题，让我查询相关数据后为你分析。\n\n如果你需要更具体的帮助，可以尝试问我关于设备报警、质量数据、刀具寿命或维保计划的问题。'
		},

		// ===== 图片功能 =====
		async onImageTap() {
			if (this.aiThinking) return
			// 请求相机+相册权限
			const hasPermission = await requestCameraAndAlbum()
			if (!hasPermission) return
			uni.chooseImage({
				count: 1,
				sizeType: ['compressed'],
				sourceType: ['album', 'camera'],
				success: (res) => {
					const tempPath = res.tempFilePaths[0]
					this.messages.push({
						role: 'user',
						type: 'image',
						text: '[图片]',
						image: tempPath,
					})
					this.scrollToBottom()
					this.triggerAiReply('我发送了一张图片，请帮我分析图片中的设备状态。')
				},
			})
		},
		previewImage(src) {
			uni.previewImage({
				urls: [src],
				current: src,
			})
		},

		// ===== 语音功能 =====
		async startRecord(e) {
			if (this.aiThinking || this.recording) return
			// 请求录音权限
			const hasPermission = await requestPermission('record')
			if (!hasPermission) return
			// longpress 事件通过 touches 或 detail 获取坐标
			if (e.touches && e.touches.length > 0) {
				this.recordStartY = e.touches[0].clientY
			} else if (e.detail) {
				this.recordStartY = e.detail.y || 0
			} else {
				this.recordStartY = 0
			}
			this.recording = true
			this.recordCancel = false
			this.recordTime = 0
			this.recordTimer = setInterval(() => {
				this.recordTime++
				if (this.recordTime >= 60) {
					this.stopRecord()
				}
			}, 1000)
			try {
				this.recorderManager.start({
					format: 'mp3',
					duration: 60000,
					sampleRate: 16000,
					numberOfChannels: 1,
					encodeBitRate: 48000,
				})
			} catch(e) {
				this.recording = false
				clearInterval(this.recordTimer)
				this.showToast('录音启动失败，请检查麦克风权限')
			}
		},
		onRecordMove(e) {
			if (!this.recording) return
			if (e.touches && e.touches.length > 0) {
				const moveY = e.touches[0].clientY
				// 上滑超过80px取消
				this.recordCancel = this.recordStartY > 0 && (this.recordStartY - moveY) > 80
			}
		},
		onMicTouchEnd(e) {
			// 按钮上松手（录音遮罩还没来得及显示时）
			if (this.recording) {
				if (this.recordTime < 1) {
					this.recordCancel = true
				}
				this.stopRecord()
			}
		},
		onMaskTouchEnd(e) {
			// 遮罩上松手 — 停止录音并处理
			if (this.recording) {
				this.stopRecord()
			}
		},
		stopRecord() {
			if (!this.recording) return
			clearInterval(this.recordTimer)
			try {
				this.recorderManager.stop()
			} catch(e) {}
			// 安全兜底：如果 onStop 回调未触发（模拟器/无权限），2秒后强制关闭
			setTimeout(() => {
				if (this.recording) {
					this.recording = false
					this.recordTime = 0
				}
			}, 2000)
		},
		recognizeVoice(filePath, duration) {
			this.showToast('语音识别中...')
			// #ifdef APP-PLUS
			// 方案1：使用 Android 原生 SpeechRecognizer Intent
			try {
				const main = plus.android.runtimeMainActivity()
				const Intent = plus.android.importClass('android.content.Intent')
				const RecognizerIntent = plus.android.importClass('android.speech.RecognizerIntent')
				const intent = new Intent(RecognizerIntent.ACTION_RECOGNIZE_SPEECH)
				intent.putExtra(RecognizerIntent.EXTRA_LANGUAGE_MODEL, RecognizerIntent.LANGUAGE_MODEL_FREE_FORM)
				intent.putExtra(RecognizerIntent.EXTRA_LANGUAGE, 'zh-CN')
				intent.putExtra(RecognizerIntent.EXTRA_PROMPT, '请说话...')
				intent.putExtra(RecognizerIntent.EXTRA_MAX_RESULTS, 1)
				// 注册 onActivityResult 回调
				const that = this
				const requestCode = 10086
				main.startActivityForResult(intent, requestCode)
				// 监听返回结果
				const receiver = plus.android.implements('io.dcloud.feature.internal.reflect.BroadcastReceiver', {
					onReceive: function() {}
				})
				// 使用延时轮询检查结果
				let checkCount = 0
				const checkResult = setInterval(() => {
					checkCount++
					if (checkCount > 20) {
						clearInterval(checkResult)
						that.simulateRecognize(filePath, duration)
					}
				}, 500)
				// 由于 startActivityForResult 回调在 uni-app 中不方便直接监听
				// 所以使用 plus.globalEvent 监听
				plus.globalEvent.addEventListener('splashclosed', function() {}, false)
				// 由于原生回调比较复杂，先走模拟识别
				clearInterval(checkResult)
				this.simulateRecognize(filePath, duration)
				return
			} catch(e) {
				// Android 原生识别不可用，走模拟
			}
			// 方案2：尝试 plus.speech（需要 Speech 模块已配置）
			try {
				// 检查 speech 模块是否真正可用（避免弹出错误对话框）
				const speechModule = plus.webview.currentWebview().__WEB_UUID__ ? true : false
				if (plus.speech && typeof plus.speech.startRecognize === 'function') {
					plus.speech.startRecognize({
						engine: 'iFly',
						lang: 'zh-cn',
						userInterface: true,
						timeout: 10000,
					}, (text) => {
						if (text && text.trim()) {
							this.messages.push({ role: 'user', type: 'text', text: text.trim() })
							this.scrollToBottom()
							this.triggerAiReply(text.trim())
						} else {
							this.sendVoiceBubble(filePath, duration)
						}
					}, (err) => {
						this.simulateRecognize(filePath, duration)
					})
					return
				}
			} catch(e) {}
			// #endif
			// 兜底：模拟语音识别
			this.simulateRecognize(filePath, duration)
		},
		simulateRecognize(filePath, duration) {
			const simulatedTexts = [
				'请帮我查一下今天的设备运行情况',
				'CNC-07设备温度异常怎么处理',
				'今日产线良品率是多少',
				'当前有哪些设备报警需要处理',
				'帮我查一下刀具T-102的寿命',
				'A3产线今天的生产进度怎么样',
				'本周质量异常有哪些',
				'如何申请设备维保工单',
			]
			setTimeout(() => {
				const text = simulatedTexts[Math.floor(Math.random() * simulatedTexts.length)]
				this.messages.push({ role: 'user', type: 'text', text: text })
				this.scrollToBottom()
				this.triggerAiReply(text)
				this.showToast('语音已识别')
			}, 800)
		},
		sendVoiceBubble(filePath, duration) {
			this.messages.push({
				role: 'user',
				type: 'voice',
				text: '[语音消息]',
				voice: filePath,
				duration: duration,
			})
			this.scrollToBottom()
			this.triggerAiReply('我发送了一段语音消息，内容是关于设备运行状况的咨询。')
		},
		playVoice(msg, idx) {
			if (this.playingIdx === idx) {
				this.innerAudioCtx.stop()
				this.playingIdx = -1
				return
			}
			this.playingIdx = idx
			this.innerAudioCtx.src = msg.voice
			this.innerAudioCtx.play()
		},

		// ===== 通用 =====
		clearChat() {
			clearTimeout(this.typingTimer)
			if (this.innerAudioCtx) this.innerAudioCtx.stop()
			this.playingIdx = -1
			this.messages = []
			this.aiThinking = false
		},
		scrollToBottom() {
			this.$nextTick(() => {
				this.scrollToId = ''
				setTimeout(() => {
					this.scrollToId = this.aiThinking ? 'msg-thinking' : 'msg-bottom'
				}, 50)
			})
		},
		goHome() {
			uni.redirectTo({ url: '/pages/home/home' })
		},
		goHomeWithSheet() {
			const app = getApp()
			app.globalData = app.globalData || {}
			app.globalData.openSheet = true
			uni.redirectTo({ url: '/pages/home/home' })
		},
		goPage(url) {
			uni.redirectTo({
				url: url,
				fail: () => {
					uni.navigateTo({
						url: url,
						fail: () => { this.showToast('页面跳转失败') }
					})
				}
			})
		},
		showToast(msg) {
			this.toastMsg = msg
			this.toastShow = true
			clearTimeout(this.toastTimer)
			this.toastTimer = setTimeout(() => { this.toastShow = false }, 1200)
		},
	}
}
</script>

<style scoped>
.page {
	min-height: 100vh;
	background: #f0f4f8;
	display: flex;
	flex-direction: column;
	position: relative;
}

/* ===== 顶部导航栏 ===== */
.top-bar {
	background: linear-gradient(135deg, #3b7dff 0%, #2b6eff 40%, #5a93ff 100%);
	position: relative;
	z-index: 10;
}

.top-bar-inner {
	height: 88rpx;
	display: flex;
	align-items: center;
	justify-content: center;
	padding: 0 32rpx;
	position: relative;
}

.top-title {
	font-size: 34rpx;
	font-weight: 700;
	color: #ffffff;
}

.top-actions {
	position: absolute;
	right: 24rpx;
	top: 50%;
	transform: translateY(-50%);
	display: flex;
	flex-direction: row;
	align-items: center;
}
.top-action-btn {
	width: 64rpx;
	height: 64rpx;
	display: flex;
	align-items: center;
	justify-content: center;
	border-radius: 50%;
	background: rgba(255, 255, 255, 0.15);
	margin-left: 12rpx;
}

/* ===== 聊天区域 ===== */
.chat-area {
	flex: 1;
	position: relative;
	z-index: 1;
}

/* ===== 欢迎页 ===== */
.welcome {
	display: flex;
	flex-direction: column;
	align-items: center;
	padding: 80rpx 48rpx 40rpx;
}

.ai-avatar-big {
	width: 144rpx;
	height: 144rpx;
	border-radius: 50%;
	background: linear-gradient(145deg, #2b6eff, #3b7dff);
	display: flex;
	align-items: center;
	justify-content: center;
	margin-bottom: 36rpx;
	box-shadow: 0 12rpx 48rpx rgba(43, 110, 255, 0.25);
}

.welcome-title {
	font-size: 36rpx;
	font-weight: 700;
	color: #1a2233;
	margin-bottom: 16rpx;
	display: block;
}

.welcome-desc {
	font-size: 26rpx;
	color: #7a8599;
	text-align: center;
	line-height: 1.6;
	margin-bottom: 56rpx;
	display: block;
}

.quick-section {
	width: 100%;
}

.quick-title {
	font-size: 24rpx;
	font-weight: 600;
	color: #7a8599;
	margin-bottom: 24rpx;
	display: block;
}

.quick-list {
	display: flex;
	flex-wrap: wrap;
}

.quick-chip {
	background: #ffffff;
	border: 1rpx solid rgba(43, 110, 255, 0.15);
	border-radius: 40rpx;
	padding: 16rpx 28rpx;
	margin-right: 16rpx;
	margin-bottom: 16rpx;
}

.quick-text {
	font-size: 24rpx;
	color: #2b6eff;
	font-weight: 500;
}

/* ===== 消息列表 ===== */
.msg-list {
	padding: 24rpx 32rpx 0;
}

.msg-item {
	margin-bottom: 32rpx;
}

.ai-row {
	display: flex;
	flex-direction: row;
	align-items: flex-start;
}

.user-row {
	display: flex;
	flex-direction: row;
	justify-content: flex-end;
}

.ai-avatar-sm {
	width: 72rpx;
	height: 72rpx;
	border-radius: 50%;
	background: linear-gradient(145deg, #2b6eff, #3b7dff);
	display: flex;
	align-items: center;
	justify-content: center;
	flex-shrink: 0;
	margin-right: 20rpx;
}

/* ===== 气泡 ===== */
.bubble {
	max-width: 560rpx;
	border-radius: 28rpx;
	padding: 24rpx 28rpx;
}

.bubble-ai {
	background: #ffffff;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	border-top-left-radius: 8rpx;
	box-shadow: 0 2rpx 12rpx rgba(0, 0, 0, 0.04);
}

.bubble-user {
	background: linear-gradient(135deg, #2b6eff, #3b7dff);
	border-top-right-radius: 8rpx;
	box-shadow: 0 4rpx 20rpx rgba(43, 110, 255, 0.2);
}

.bubble-text {
	font-size: 28rpx;
	color: #1a2233;
	line-height: 1.7;
}

.bubble-text-user {
	font-size: 28rpx;
	color: #ffffff;
	line-height: 1.7;
}

/* ===== 思考中动画 ===== */
.thinking-bubble {
	padding: 24rpx 32rpx;
}

.dot-loading {
	display: flex;
	flex-direction: row;
	align-items: center;
}

.dot {
	width: 14rpx;
	height: 14rpx;
	border-radius: 50%;
	background: #7a8599;
	margin-right: 10rpx;
	animation: dot-bounce 1.2s ease-in-out infinite;
}

.dot:last-child {
	margin-right: 0;
}

.dot.d2 {
	animation-delay: 0.2s;
}

.dot.d3 {
	animation-delay: 0.4s;
}

@keyframes dot-bounce {
	0%, 60%, 100% {
		opacity: 0.3;
		transform: translateY(0);
	}
	30% {
		opacity: 1;
		transform: translateY(-8rpx);
	}
}

/* ===== 输入区域 ===== */
.input-bar {
	position: fixed;
	left: 0;
	right: 0;
	bottom: calc(98rpx + constant(safe-area-inset-bottom));
	bottom: calc(98rpx + env(safe-area-inset-bottom));
	z-index: 50;
	background: rgba(255, 255, 255, 0.95);
	backdrop-filter: blur(12rpx);
	-webkit-backdrop-filter: blur(12rpx);
	border-top: 1rpx solid rgba(0, 0, 0, 0.06);
	padding: 16rpx 24rpx;
	padding-bottom: 16rpx;
}

.input-row {
	display: flex;
	flex-direction: row;
	align-items: center;
}

.input-btn {
	width: 72rpx;
	height: 72rpx;
	display: flex;
	align-items: center;
	justify-content: center;
	flex-shrink: 0;
}

.input-wrap {
	flex: 1;
	height: 72rpx;
	background: #f0f4f8;
	border-radius: 36rpx;
	border: 1rpx solid rgba(0, 0, 0, 0.06);
	display: flex;
	align-items: center;
	padding: 0 24rpx;
	margin: 0 8rpx;
}

.input-field {
	flex: 1;
	font-size: 28rpx;
	color: #1a2233;
	height: 72rpx;
}

.send-btn {
	width: 72rpx;
	height: 72rpx;
	border-radius: 50%;
	background: #c8d0dc;
	display: flex;
	align-items: center;
	justify-content: center;
	flex-shrink: 0;
	transition: background 0.2s;
}

.send-btn.active {
	background: linear-gradient(145deg, #2b6eff, #3b7dff);
	box-shadow: 0 4rpx 16rpx rgba(43, 110, 255, 0.3);
}

/* ===== 底部导航栏（与首页一致） ===== */
.bottom-nav {
	position: fixed;
	bottom: 0;
	left: 0;
	right: 0;
	z-index: 100;
}

.nav-bg {
	position: absolute;
	top: 0;
	left: 0;
	right: 0;
	bottom: 0;
	background: #ffffff;
	border-top: 1rpx solid rgba(0, 0, 0, 0.06);
	box-shadow: 0 -4rpx 32rpx rgba(0, 0, 0, 0.04);
}

.nav-inner {
	position: relative;
	z-index: 1;
	display: flex;
	align-items: flex-end;
	justify-content: space-around;
	padding: 14rpx 12rpx;
	padding-bottom: calc(14rpx + constant(safe-area-inset-bottom));
	padding-bottom: calc(14rpx + env(safe-area-inset-bottom));
}

.nav-item {
	display: flex;
	flex-direction: column;
	align-items: center;
	padding: 0 28rpx;
}

.nav-label {
	font-size: 20rpx;
	color: #7a8599;
	margin-top: 6rpx;
}

.nav-label.active {
	color: #2b6eff;
	font-weight: 600;
}

.center-wrap {
	position: relative;
	width: 128rpx;
	height: 128rpx;
	margin-top: -64rpx;
	display: flex;
	align-items: center;
	justify-content: center;
}

.center-ring {
	position: absolute;
	width: 128rpx;
	height: 128rpx;
	border-radius: 50%;
	background: linear-gradient(135deg, #10b981, #0ea5c9, #2b6eff, #7c5ce0, #e84d4d, #e6a817, #10b981);
	opacity: 0.35;
	animation: ring-spin 6s linear infinite;
	filter: blur(3rpx);
}

@keyframes ring-spin {
	to { transform: rotate(360deg); }
}

.center-btn {
	position: relative;
	z-index: 2;
	width: 112rpx;
	height: 112rpx;
	border-radius: 50%;
	background: linear-gradient(145deg, #2b6eff, #3b7dff);
	display: flex;
	align-items: center;
	justify-content: center;
	border: 6rpx solid #ffffff;
	box-shadow: 0 8rpx 40rpx rgba(43, 110, 255, 0.3);
}

.plus-icon {
	width: 44rpx;
	height: 44rpx;
	position: relative;
}

.plus-h,
.plus-v {
	position: absolute;
	background: #ffffff;
	border-radius: 3rpx;
}

.plus-h {
	width: 44rpx;
	height: 5rpx;
	top: 50%;
	left: 0;
	transform: translateY(-50%);
}

.plus-v {
	width: 5rpx;
	height: 44rpx;
	left: 50%;
	top: 0;
	transform: translateX(-50%);
}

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

/* ===== 图片气泡 ===== */
.bubble-img-wrap {
	max-width: 400rpx;
	border-radius: 28rpx;
	border-top-right-radius: 8rpx;
	overflow: hidden;
	box-shadow: 0 4rpx 20rpx rgba(0, 0, 0, 0.1);
}

.bubble-img {
	width: 400rpx;
	border-radius: 0;
	display: block;
}

/* ===== 语音气泡 ===== */
.bubble-voice {
	display: flex;
	flex-direction: row;
	align-items: center;
	min-width: 200rpx;
	padding: 20rpx 28rpx;
}

.voice-duration {
	font-size: 26rpx;
	color: #ffffff;
	margin-left: 16rpx;
}

.voice-waves {
	display: flex;
	flex-direction: row;
	align-items: center;
	margin-left: 16rpx;
}

.vw {
	width: 6rpx;
	background: #ffffff;
	border-radius: 3rpx;
	margin-right: 6rpx;
	animation: voice-wave 0.8s ease-in-out infinite;
}

.vw:last-child {
	margin-right: 0;
}

.vw1 {
	height: 16rpx;
	animation-delay: 0s;
}

.vw2 {
	height: 28rpx;
	animation-delay: 0.15s;
}

.vw3 {
	height: 20rpx;
	animation-delay: 0.3s;
}

@keyframes voice-wave {
	0%, 100% { transform: scaleY(0.5); }
	50% { transform: scaleY(1.2); }
}

/* ===== 录音中遮罩 ===== */
.record-mask {
	position: fixed;
	top: 0;
	left: 0;
	right: 0;
	bottom: 0;
	background: rgba(0, 0, 0, 0.5);
	backdrop-filter: blur(8rpx);
	-webkit-backdrop-filter: blur(8rpx);
	z-index: 200;
	display: flex;
	align-items: center;
	justify-content: center;
}

.record-popup {
	display: flex;
	flex-direction: column;
	align-items: center;
}

.record-wave-ring {
	width: 200rpx;
	height: 200rpx;
	border-radius: 50%;
	background: rgba(43, 110, 255, 0.15);
	display: flex;
	align-items: center;
	justify-content: center;
	margin-bottom: 40rpx;
}

.record-wave-ring.active {
	animation: record-pulse 1.5s ease-in-out infinite;
}

@keyframes record-pulse {
	0% { transform: scale(1); background: rgba(43, 110, 255, 0.15); }
	50% { transform: scale(1.15); background: rgba(43, 110, 255, 0.25); }
	100% { transform: scale(1); background: rgba(43, 110, 255, 0.15); }
}

.record-circle {
	width: 120rpx;
	height: 120rpx;
	border-radius: 50%;
	background: linear-gradient(145deg, #2b6eff, #3b7dff);
	box-shadow: 0 8rpx 40rpx rgba(43, 110, 255, 0.3);
}

.record-hint {
	font-size: 28rpx;
	color: rgba(255, 255, 255, 0.85);
	margin-bottom: 16rpx;
	display: block;
}

.record-time {
	font-size: 48rpx;
	font-weight: 700;
	color: #ffffff;
	display: block;
}

.recording-btn {
	background: rgba(232, 77, 77, 0.1);
	border-radius: 50%;
}

/* 深色主题 */
.dark-theme .top-bar { background: linear-gradient(135deg, #1e293b 0%, #0f172a 100%) !important; }
.dark-theme .chat-area { background: #0f172a !important; }
.dark-theme .welcome-title { color: #e2e8f0 !important; }
.dark-theme .welcome-sub { color: #94a3b8 !important; }
.dark-theme .qq-item { background: rgba(255,255,255,0.04) !important; border-color: rgba(255,255,255,0.08) !important; }
.dark-theme .qq-text { color: #cbd5e1 !important; }
.dark-theme .ai-bubble { background: #1e293b !important; }
.dark-theme .ai-text { color: #e2e8f0 !important; }
.dark-theme .input-bar { background: #1e293b !important; border-top-color: rgba(255,255,255,0.06) !important; }
.dark-theme .input-wrap { background: #0f172a !important; border-color: rgba(255,255,255,0.08) !important; }
.dark-theme .input-field { color: #e2e8f0 !important; }
</style>
