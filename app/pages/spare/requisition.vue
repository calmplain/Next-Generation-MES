<template>
	<view class="page" :class="{ 'dark-theme': isDarkTheme }">
		<!-- 导航栏 -->
		<view class="top-bar" :style="{ paddingTop: statusBarHeight + 'px' }">
			<view class="top-bar-inner">
				<view class="back-btn" @tap="goBack">
					<SvgIcon :path="backIcon" :size="36" color="#ffffff" :strokeWidth="2.2" />
				</view>
				<text class="top-title">备件申领</text>
				<view class="top-right-btn" @tap="showRecords">
					<SvgIcon :path="listIcon" :size="28" color="#ffffff" :strokeWidth="2" />
					<text class="top-right-text">记录</text>
				</view>
			</view>
		</view>

		<scroll-view scroll-y class="scroll-area" :style="{ height: scrollHeight + 'px' }">
			<view class="content">

				<!-- 单号 & 类型 -->
				<view class="card">
					<view class="field-row">
						<text class="field-label">领用单号</text>
						<text class="field-readonly">{{ reqNo }}</text>
					</view>
					<view class="field-row">
						<text class="field-label req">领用类型</text>
						<view class="type-switch">
							<view class="type-btn" :class="{ on: form.type === '维修' }" @tap="switchType('维修')">
								<text class="type-btn-text" :class="{ on: form.type === '维修' }">维修</text>
							</view>
							<view class="type-btn" :class="{ on: form.type === '保养' }" @tap="switchType('保养')">
								<text class="type-btn-text" :class="{ on: form.type === '保养' }">保养</text>
							</view>
						</view>
					</view>
					<!-- 维修/保养子类型 -->
					<view class="field-row" @tap="showPicker('subType')">
						<text class="field-label req">{{ form.type === '维修' ? '维修类型' : '保养类型' }}</text>
						<text class="field-value" :class="{ placeholder: !form.subTypeName }">{{ form.subTypeName || ('请选择' + form.type + '类型') }}</text>
						<text class="field-arrow">›</text>
					</view>
					<!-- 关联维修工单（仅维修类型） -->
					<view class="field-row" v-if="form.type === '维修'" @tap="showPicker('repairOrder')">
						<text class="field-label req">关联工单</text>
						<text class="field-value" :class="{ placeholder: !form.repairOrderNo }">{{ form.repairOrderNo || '请选择维修工单' }}</text>
						<text class="field-arrow">›</text>
					</view>
					<!-- 关联工单信息（选中后显示） -->
					<view class="order-brief" v-if="form.repairOrderNo && form.type === '维修'">
						<view class="order-brief-row">
							<text class="order-brief-label">设备</text>
							<text class="order-brief-val">{{ form.repairEquip }}</text>
						</view>
						<view class="order-brief-row">
							<text class="order-brief-label">故障</text>
							<text class="order-brief-val desc">{{ form.repairFault }}</text>
						</view>
					</view>
					<!-- 领用原因 -->
					<view class="field-row-col">
						<text class="field-label req">领用原因</text>
						<textarea class="reason-input" v-model="form.reason"
							:placeholder="form.type === '维修' ? '请描述故障现象及维修需要...' : '请描述保养计划及备件用途...'"
							placeholder-style="color:#b0b8c8" :maxlength="200" />
					</view>
				</view>

				<!-- 备件分类 -->
				<view class="card">
					<text class="card-title">备件信息</text>
					<view class="field-row" @tap="showPicker('category')">
						<text class="field-label req">备件分类</text>
						<text class="field-value" :class="{ placeholder: !form.catName }">{{ form.catName || '请选择备件分类' }}</text>
						<text class="field-arrow">›</text>
					</view>

					<!-- 备件选择（模糊搜索） -->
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
					<view class="field-row" v-if="form.spareId">
						<text class="field-label">库存数量</text>
						<view class="stock-tag" :class="{ low: form.stockQty <= 5 }">
							<text class="stock-tag-text" :class="{ low: form.stockQty <= 5 }">{{ form.stockQty }} {{ form.spareUnit }}</text>
						</view>
					</view>
				</view>

				<!-- 设备信息 -->
				<view class="card">
					<text class="card-title">设备信息</text>
					<view class="field-row" @tap="showPicker('workshop')">
						<text class="field-label req">车间</text>
						<text class="field-value" :class="{ placeholder: !form.workshopName }">{{ form.workshopName || '请选择车间' }}</text>
						<text class="field-arrow">›</text>
					</view>
					<view class="field-row" @tap="showPicker('line')">
						<text class="field-label req">产线</text>
						<text class="field-value" :class="{ placeholder: !form.lineName }">{{ form.lineName || '请选择产线' }}</text>
						<text class="field-arrow">›</text>
					</view>
					<view class="field-row" @tap="showPicker('equipment')">
						<text class="field-label req">设备</text>
						<text class="field-value" :class="{ placeholder: !form.equipName }">{{ form.equipName || '请选择设备' }}</text>
						<text class="field-arrow">›</text>
					</view>
				</view>

				<!-- 领用详情 -->
				<view class="card">
					<text class="card-title">领用详情</text>
					<view class="field-row">
						<text class="field-label req">是否置换件</text>
						<view class="type-switch small">
							<view class="type-btn small" :class="{ on: form.isReplace }" @tap="form.isReplace = true">
								<text class="type-btn-text" :class="{ on: form.isReplace }">是</text>
							</view>
							<view class="type-btn small" :class="{ on: !form.isReplace }" @tap="form.isReplace = false">
								<text class="type-btn-text" :class="{ on: !form.isReplace }">否</text>
							</view>
						</view>
					</view>
					<view class="field-row">
						<text class="field-label req">领用数量</text>
						<view class="qty-row">
							<view class="qty-btn" @tap="changeQty(-1)"><text class="qty-btn-text">－</text></view>
							<input class="qty-input" type="number" v-model="form.qty" />
							<view class="qty-btn" @tap="changeQty(1)"><text class="qty-btn-text">＋</text></view>
						</view>
					</view>
				</view>

				<!-- 审核人 -->
				<view class="card">
					<text class="card-title">审核人</text>
					<view class="approver-list">
						<view class="approver-chip" :class="{ on: form.approverIds.includes(a.id) }"
							v-for="a in approvers" :key="a.id" @tap="toggleApprover(a.id)">
							<text class="approver-name" :class="{ on: form.approverIds.includes(a.id) }">{{ a.name }}</text>
							<text class="approver-dept" :class="{ on: form.approverIds.includes(a.id) }">{{ a.dept }}</text>
						</view>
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
			<view class="bar-btn submit" @tap="onSubmit"><text class="bar-btn-text submit-text">提交申领</text></view>
		</view>

		<!-- ===== 通用选择弹窗 ===== -->
		<view class="picker-mask" v-if="pickerVisible" @tap="pickerVisible = false"></view>
		<view class="picker-panel" :class="{ show: pickerVisible }">
			<view class="picker-header">
				<text class="picker-title">{{ pickerTitle }}</text>
				<view class="picker-close" @tap="pickerVisible = false">
					<text class="picker-close-icon">×</text>
				</view>
			</view>
			<view class="picker-option" v-for="opt in pickerOptions" :key="opt.id" @tap="onPickerSelect(opt)">
				<text class="picker-opt-text">{{ opt.name }}</text>
				<text class="picker-opt-check" v-if="opt.id === pickerSelectedId">✓</text>
			</view>
			<view class="picker-empty" v-if="pickerOptions.length === 0">
				<text class="picker-empty-text">暂无选项</text>
			</view>
		</view>

		<!-- ===== 备件搜索弹窗 ===== -->
		<view class="picker-mask" v-if="spareSearchVisible" @tap="spareSearchVisible = false"></view>
		<view class="spare-search-panel" :class="{ show: spareSearchVisible }">
			<view class="picker-header">
				<text class="picker-title">选择备件</text>
				<view class="picker-close" @tap="spareSearchVisible = false">
					<text class="picker-close-icon">×</text>
				</view>
			</view>
			<view class="search-bar">
				<input class="search-input" v-model="spareKeyword" placeholder="输入备件编号或名称搜索" placeholder-style="color:#b0b8c8" @input="onSpareSearch" />
			</view>
			<scroll-view scroll-y class="spare-list">
				<view class="spare-opt" v-for="sp in filteredSpares" :key="sp.id" @tap="onSpareSelect(sp)">
					<view class="spare-opt-top">
						<text class="spare-opt-code">{{ sp.code }}</text>
						<view class="spare-opt-stock" :class="{ low: sp.stock <= 5 }">
							<text class="spare-opt-stock-text" :class="{ low: sp.stock <= 5 }">库存 {{ sp.stock }}</text>
						</view>
					</view>
					<text class="spare-opt-name">{{ sp.name }}</text>
					<text class="spare-opt-spec">{{ sp.spec }} · {{ sp.unit }}</text>
				</view>
				<view class="picker-empty" v-if="filteredSpares.length === 0">
					<text class="picker-empty-text">未找到匹配备件</text>
				</view>
			</scroll-view>
		</view>

		<!-- ===== 申领记录弹窗 ===== -->
		<view class="picker-mask" v-if="recordsVisible" @tap="recordsVisible = false"></view>
		<view class="records-panel" :class="{ show: recordsVisible }">
			<view class="picker-header">
				<text class="picker-title">申领记录</text>
				<view class="picker-close" @tap="recordsVisible = false">
					<text class="picker-close-icon">×</text>
				</view>
			</view>
			<scroll-view scroll-y class="records-list">
				<view class="record-card" v-for="r in records" :key="r.id">
					<view class="record-top">
						<text class="record-no">{{ r.id }}</text>
						<view class="record-status-tag" :class="r.statusClass">
							<text class="record-status-text" :class="r.statusClass">{{ r.statusLabel }}</text>
						</view>
					</view>
					<text class="record-spare">{{ r.name }}（{{ r.code }}）</text>
					<view class="record-info">
						<text class="record-meta">{{ r.type }} · {{ r.equipment }} · {{ r.qty }}件</text>
					</view>
					<view class="record-bottom">
						<text class="record-time">{{ r.time }}</text>
						<text class="record-applicant">{{ r.applicant }}</text>
					</view>
				</view>
				<view class="picker-empty" v-if="records.length === 0">
					<text class="picker-empty-text">暂无申领记录</text>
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
import { CATEGORIES, SPARE_PARTS, WORKSHOPS, APPROVERS, USED_STOCK_CODES, genReqNo } from '@/data/spare-parts.js'
import { REPAIR_ORDERS } from '@/data/repair.js'
import { themeMixin } from '@/utils/theme.js'

export default {
	mixins: [themeMixin],
	components: { SvgIcon },
	data() {
		return {
			statusBarHeight: 44,
			scrollHeight: 600,
			reqNo: '',
			form: {
				type: '维修',
				subTypeId: '', subTypeName: '',
				repairOrderId: '', repairOrderNo: '', repairEquip: '', repairFault: '',
				reason: '',
				catId: '', catName: '',
				spareId: '', spareCode: '', spareName: '', spareSpec: '', spareUnit: '', stockQty: 0,
				workshopId: '', workshopName: '',
				lineId: '', lineName: '',
				equipId: '', equipName: '',
				isReplace: false,
				qty: 1,
				approverIds: [],
				remark: '',
			},
			approvers: APPROVERS,
			// 维修子类型
			repairTypes: [
				{ id: 'r-1', name: '故障维修' },
				{ id: 'r-2', name: '预防性维修' },
				{ id: 'r-3', name: '改善性维修' },
				{ id: 'r-4', name: '紧急抢修' },
				{ id: 'r-5', name: '计划检修' },
			],
			// 保养子类型
			maintTypes: [
				{ id: 'm-1', name: '日常保养' },
				{ id: 'm-2', name: '一级保养' },
				{ id: 'm-3', name: '二级保养' },
				{ id: 'm-4', name: '换季保养' },
				{ id: 'm-5', name: '定期润滑' },
			],
			// picker
			pickerVisible: false,
			pickerTitle: '',
			pickerOptions: [],
			pickerSelectedId: '',
			pickerType: '',
			// spare search
			spareSearchVisible: false,
			spareKeyword: '',
			allSpares: SPARE_PARTS,
			// 申领记录
			recordsVisible: false,
			records: [
				{ id: 'LY-2026-001', type: '维修', code: 'BJ-DQ-001', name: '交流接触器 CJX2-1810', qty: 2, equipment: 'CNC-12 加工中心', status: 'approved', statusLabel: '已通过', statusClass: 'pass', time: '2026-02-13 10:00', applicant: '张工' },
				{ id: 'LY-2026-002', type: '保养', code: 'BJ-RH-001', name: '主轴润滑油 46#', qty: 1, equipment: 'CNC-07 数控车床', status: 'pending', statusLabel: '审核中', statusClass: 'reviewing', time: '2026-02-14 08:30', applicant: '张工' },
			],
			// toast
			toastShow: false,
			toastMsg: '',
			toastTimer: null,
			backIcon: '<polyline points="15 18 9 12 15 6"/>',
			listIcon: '<line x1="8" y1="6" x2="21" y2="6"/><line x1="8" y1="12" x2="21" y2="12"/><line x1="8" y1="18" x2="21" y2="18"/><line x1="3" y1="6" x2="3.01" y2="6"/><line x1="3" y1="12" x2="3.01" y2="12"/><line x1="3" y1="18" x2="3.01" y2="18"/>',
		}
	},
	computed: {
		filteredSpares() {
			let list = this.allSpares
			if (this.form.catId) {
				list = list.filter(s => s.catId === this.form.catId)
			}
			const kw = this.spareKeyword.trim().toLowerCase()
			if (!kw) return list
			return list.filter(s => s.code.toLowerCase().includes(kw) || s.name.toLowerCase().includes(kw))
		},
	},
	onLoad() {
		this.reqNo = genReqNo()
		const sys = uni.getSystemInfoSync()
		this.statusBarHeight = sys.statusBarHeight || 44
		this.scrollHeight = sys.windowHeight - this.statusBarHeight - 44 - 60
	},
	methods: {
		// ===== Picker =====
		// ===== 类型切换 =====
		switchType(t) {
			if (this.form.type !== t) {
				this.form.type = t
				this.form.subTypeId = ''
				this.form.subTypeName = ''
				// 切换时清空关联工单
				this.form.repairOrderId = ''
				this.form.repairOrderNo = ''
				this.form.repairEquip = ''
				this.form.repairFault = ''
			}
		},

		showPicker(type) {
			this.pickerType = type
			if (type === 'subType') {
				const isMaint = this.form.type === '保养'
				this.pickerTitle = isMaint ? '选择保养类型' : '选择维修类型'
				this.pickerOptions = isMaint ? this.maintTypes : this.repairTypes
				this.pickerSelectedId = this.form.subTypeId
			} else if (type === 'repairOrder') {
				this.pickerTitle = '选择维修工单'
				// 只列出进行中和已指派的维修工单
				this.pickerOptions = REPAIR_ORDERS
					.filter(o => ['assigned', 'accepted', 'completed'].includes(o.status))
					.map(o => ({ id: o.id, name: o.id + ' · ' + o.equipment + '（' + o.faultType + '）' }))
				this.pickerSelectedId = this.form.repairOrderId
			} else if (type === 'category') {
				this.pickerTitle = '选择备件分类'
				this.pickerOptions = CATEGORIES
				this.pickerSelectedId = this.form.catId
			} else if (type === 'workshop') {
				this.pickerTitle = '选择车间'
				this.pickerOptions = WORKSHOPS.map(w => ({ id: w.id, name: w.name }))
				this.pickerSelectedId = this.form.workshopId
			} else if (type === 'line') {
				if (!this.form.workshopId) { this.showToast('请先选择车间'); return }
				const ws = WORKSHOPS.find(w => w.id === this.form.workshopId)
				this.pickerTitle = '选择产线'
				this.pickerOptions = ws ? ws.lines.map(l => ({ id: l.id, name: l.name })) : []
				this.pickerSelectedId = this.form.lineId
			} else if (type === 'equipment') {
				if (!this.form.lineId) { this.showToast('请先选择产线'); return }
				const ws = WORKSHOPS.find(w => w.id === this.form.workshopId)
				const ln = ws ? ws.lines.find(l => l.id === this.form.lineId) : null
				this.pickerTitle = '选择设备'
				this.pickerOptions = ln ? ln.equipments.map(e => ({ id: e.id, name: e.name })) : []
				this.pickerSelectedId = this.form.equipId
			}
			this.pickerVisible = true
		},
		onPickerSelect(opt) {
			const t = this.pickerType
			if (t === 'subType') {
				this.form.subTypeId = opt.id
				this.form.subTypeName = opt.name
			} else if (t === 'repairOrder') {
				const order = REPAIR_ORDERS.find(o => o.id === opt.id)
				this.form.repairOrderId = opt.id
				this.form.repairOrderNo = opt.id
				this.form.repairEquip = order ? order.equipment : ''
				this.form.repairFault = order ? order.faultDesc : ''
				// 自动填充设备信息（车间、产线 — 尝试匹配）
				if (order) {
					const ws = WORKSHOPS.find(w => w.name === order.workshop)
					if (ws) {
						this.form.workshopId = ws.id
						this.form.workshopName = ws.name
						const ln = ws.lines.find(l => l.name === order.line)
						if (ln) {
							this.form.lineId = ln.id
							this.form.lineName = ln.name
							const eq = ln.equipments.find(e => e.name === order.equipment)
							if (eq) {
								this.form.equipId = eq.id
								this.form.equipName = eq.name
							}
						}
					}
				}
			} else if (t === 'category') {
				this.form.catId = opt.id
				this.form.catName = opt.name
				// 切分类时清空已选备件
				this.form.spareId = ''; this.form.spareCode = ''; this.form.spareName = ''; this.form.spareSpec = ''; this.form.spareUnit = ''; this.form.stockQty = 0
			} else if (t === 'workshop') {
				this.form.workshopId = opt.id; this.form.workshopName = opt.name
				this.form.lineId = ''; this.form.lineName = ''
				this.form.equipId = ''; this.form.equipName = ''
			} else if (t === 'line') {
				this.form.lineId = opt.id; this.form.lineName = opt.name
				this.form.equipId = ''; this.form.equipName = ''
			} else if (t === 'equipment') {
				this.form.equipId = opt.id; this.form.equipName = opt.name
			}
			this.pickerVisible = false
		},

		// ===== 备件搜索 =====
		showSpareSearch() {
			this.spareKeyword = ''
			this.spareSearchVisible = true
		},
		onSpareSearch() { /* 仅触发 computed 更新 */ },
		onSpareSelect(sp) {
			// 校验编号唯一性（模拟：检查是否与已有领用中的冲突）
			this.form.spareId = sp.id
			this.form.spareCode = sp.code
			this.form.spareName = sp.name
			this.form.spareSpec = sp.spec
			this.form.spareUnit = sp.unit
			this.form.stockQty = sp.stock
			// 自动填充分类
			if (!this.form.catId) {
				const cat = CATEGORIES.find(c => c.id === sp.catId)
				if (cat) { this.form.catId = cat.id; this.form.catName = cat.name }
			}
			this.spareSearchVisible = false
		},

		// ===== 数量 =====
		changeQty(delta) {
			let q = parseInt(this.form.qty) || 1
			q += delta
			if (q < 1) q = 1
			if (this.form.stockQty > 0 && q > this.form.stockQty) {
				this.showToast('不能超过库存数量')
				q = this.form.stockQty
			}
			this.form.qty = q
		},

		// ===== 审核人 =====
		toggleApprover(id) {
			const idx = this.form.approverIds.indexOf(id)
			if (idx >= 0) {
				this.form.approverIds.splice(idx, 1)
			} else {
				this.form.approverIds.push(id)
			}
		},

		// ===== 记录 =====
		showRecords() { this.recordsVisible = true },

		// ===== 提交 =====
		onSave() { this.showToast('已暂存') },
		onSubmit() {
			if (!this.form.subTypeId) { this.showToast('请选择' + this.form.type + '类型'); return }
			if (this.form.type === '维修' && !this.form.repairOrderId) { this.showToast('请选择关联维修工单'); return }
			if (!this.form.reason.trim()) { this.showToast('请填写领用原因'); return }
			if (!this.form.spareId) { this.showToast('请选择备件'); return }
			if (!this.form.workshopId) { this.showToast('请选择车间'); return }
			if (!this.form.lineId) { this.showToast('请选择产线'); return }
			if (!this.form.equipId) { this.showToast('请选择设备'); return }
			const qty = parseInt(this.form.qty) || 0
			if (qty < 1) { this.showToast('领用数量至少为1'); return }
			if (this.form.stockQty > 0 && qty > this.form.stockQty) { this.showToast('领用数量不能超过库存'); return }
			if (this.form.approverIds.length === 0) { this.showToast('请选择至少一个审核人'); return }
			// 加入记录列表
			const now = new Date()
			const pad = n => (n < 10 ? '0' + n : n)
			const timeStr = now.getFullYear() + '-' + pad(now.getMonth() + 1) + '-' + pad(now.getDate()) + ' ' + pad(now.getHours()) + ':' + pad(now.getMinutes())
			this.records.unshift({
				id: this.reqNo,
				type: this.form.type + '-' + this.form.subTypeName,
				repairOrderNo: this.form.repairOrderNo || '',
				code: this.form.spareCode,
				name: this.form.spareName,
				qty: qty,
				equipment: this.form.equipName,
				status: 'pending',
				statusLabel: '审核中',
				statusClass: 'reviewing',
				time: timeStr,
				applicant: '张工',
			})
			this.showToast('提交成功，单号 ' + this.reqNo)
			// 提交后打开记录弹窗
			setTimeout(() => { this.recordsVisible = true }, 800)
			// 重新生成单号、重置表单
			this.reqNo = genReqNo()
			this.resetForm()
		},
		resetForm() {
			this.form = {
				type: '维修',
				subTypeId: '', subTypeName: '',
				repairOrderId: '', repairOrderNo: '', repairEquip: '', repairFault: '',
				reason: '',
				catId: '', catName: '',
				spareId: '', spareCode: '', spareName: '', spareSpec: '', spareUnit: '', stockQty: 0,
				workshopId: '', workshopName: '',
				lineId: '', lineName: '',
				equipId: '', equipName: '',
				isReplace: false,
				qty: 1,
				approverIds: [],
				remark: '',
			}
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

/* 字段行 */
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

/* 关联工单信息 */
.order-brief {
	background: rgba(43, 110, 255, 0.04);
	border-radius: 14rpx;
	padding: 16rpx 20rpx;
	margin: 8rpx 0 4rpx;
	border: 1rpx solid rgba(43, 110, 255, 0.1);
}
.order-brief-row {
	display: flex;
	flex-direction: row;
	align-items: flex-start;
	margin-bottom: 6rpx;
}
.order-brief-row:last-child { margin-bottom: 0; }
.order-brief-label {
	font-size: 22rpx;
	color: #7a8599;
	width: 60rpx;
	flex-shrink: 0;
}
.order-brief-val {
	font-size: 24rpx;
	color: #1a2233;
	font-weight: 500;
	flex: 1;
}
.order-brief-val.desc {
	display: -webkit-box;
	-webkit-line-clamp: 2;
	-webkit-box-orient: vertical;
	overflow: hidden;
	font-weight: 400;
	color: #3d4a5c;
}

/* 纵向字段行 */
.field-row-col {
	padding: 20rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.field-row-col:last-child { border-bottom: none; }
.reason-input {
	width: 100%; min-height: 120rpx; background: #f5f7fa; border-radius: 16rpx;
	padding: 16rpx 20rpx; font-size: 26rpx; color: #1a2233; margin-top: 12rpx;
	border: 1rpx solid rgba(0,0,0,0.06);
}

/* 类型切换 */
.type-switch { display: flex; flex-direction: row; margin-left: auto; }
.type-btn {
	padding: 12rpx 32rpx; border-radius: 24rpx; border: 2rpx solid rgba(0,0,0,0.08);
	margin-left: 16rpx; background: #f5f7fa;
}
.type-btn.on { background: rgba(43,110,255,0.08); border-color: rgba(43,110,255,0.3); }
.type-btn.small { padding: 8rpx 24rpx; }
.type-btn-text { font-size: 24rpx; color: #7a8599; font-weight: 500; }
.type-btn-text.on { color: #2b6eff; font-weight: 600; }

/* 库存标签 */
.stock-tag {
	margin-left: auto; padding: 6rpx 20rpx; border-radius: 20rpx;
	background: rgba(16,185,129,0.08);
}
.stock-tag.low { background: rgba(232,77,77,0.08); }
.stock-tag-text { font-size: 24rpx; color: #10b981; font-weight: 600; }
.stock-tag-text.low { color: #e84d4d; }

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

/* 审核人 */
.approver-list { display: flex; flex-direction: row; flex-wrap: wrap; }
.approver-chip {
	display: flex; flex-direction: column; align-items: center;
	padding: 16rpx 28rpx; border-radius: 20rpx; background: #f5f7fa;
	border: 2rpx solid rgba(0,0,0,0.06); margin-right: 16rpx; margin-bottom: 16rpx;
}
.approver-chip.on { background: rgba(43,110,255,0.08); border-color: rgba(43,110,255,0.3); }
.approver-name { font-size: 26rpx; color: #1a2233; font-weight: 600; }
.approver-name.on { color: #2b6eff; }
.approver-dept { font-size: 20rpx; color: #7a8599; margin-top: 2rpx; }
.approver-dept.on { color: #5a93ff; }

/* 备注 */
.remark-input {
	width: 100%; min-height: 140rpx; background: #f5f7fa; border-radius: 20rpx;
	padding: 20rpx 24rpx; font-size: 26rpx; color: #1a2233; border: 1rpx solid rgba(0,0,0,0.06);
}

/* 底部栏 */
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
.bar-btn.submit { background: linear-gradient(135deg, #2b6eff, #3b7dff); box-shadow: 0 4rpx 20rpx rgba(43,110,255,0.25); }
.bar-btn-text { font-size: 28rpx; font-weight: 600; }
.save-text { color: #7a8599; }
.submit-text { color: #ffffff; }

/* ===== 选择弹窗 ===== */
.picker-mask {
	position: fixed; top: 0; left: 0; right: 0; bottom: 0;
	background: rgba(0,0,0,0.45); z-index: 200;
}
.picker-panel {
	position: fixed; bottom: 0; left: 0; right: 0; background: #ffffff;
	border-radius: 36rpx 36rpx 0 0; z-index: 201; max-height: 60vh;
	padding: 0 36rpx 36rpx; transform: translateY(100%); transition: transform 0.3s ease;
	padding-bottom: constant(safe-area-inset-bottom); padding-bottom: env(safe-area-inset-bottom);
}
.picker-panel.show { transform: translateY(0); }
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
.picker-option {
	display: flex; flex-direction: row; align-items: center; justify-content: space-between;
	padding: 28rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.picker-opt-text { font-size: 28rpx; color: #1a2233; }
.picker-opt-check { font-size: 28rpx; color: #2b6eff; font-weight: 700; }
.picker-empty { padding: 60rpx 0; display: flex; align-items: center; justify-content: center; }
.picker-empty-text { font-size: 26rpx; color: #b0b8c8; }

/* ===== 备件搜索弹窗 ===== */
.spare-search-panel {
	position: fixed; bottom: 0; left: 0; right: 0; background: #ffffff;
	border-radius: 36rpx 36rpx 0 0; z-index: 201; max-height: 80vh;
	padding: 0 36rpx; transform: translateY(100%); transition: transform 0.3s ease;
	display: flex; flex-direction: column;
	padding-bottom: constant(safe-area-inset-bottom); padding-bottom: env(safe-area-inset-bottom);
}
.spare-search-panel.show { transform: translateY(0); }
.search-bar { padding: 20rpx 0; }
.search-input {
	height: 76rpx; background: #f5f7fa; border-radius: 20rpx; padding: 0 24rpx;
	font-size: 26rpx; color: #1a2233; border: 2rpx solid rgba(0,0,0,0.06);
}
.spare-list { flex: 1; max-height: 55vh; padding-bottom: 36rpx; }
.spare-opt {
	padding: 24rpx 0; border-bottom: 1rpx solid rgba(0,0,0,0.04);
}
.spare-opt-top { display: flex; flex-direction: row; align-items: center; justify-content: space-between; margin-bottom: 8rpx; }
.spare-opt-code { font-size: 24rpx; color: #2b6eff; font-weight: 600; }
.spare-opt-stock {
	padding: 4rpx 16rpx; border-radius: 16rpx; background: rgba(16,185,129,0.08);
}
.spare-opt-stock.low { background: rgba(232,77,77,0.08); }
.spare-opt-stock-text { font-size: 20rpx; color: #10b981; font-weight: 600; }
.spare-opt-stock-text.low { color: #e84d4d; }
.spare-opt-name { font-size: 28rpx; color: #1a2233; font-weight: 500; display: block; }
.spare-opt-spec { font-size: 22rpx; color: #7a8599; margin-top: 4rpx; display: block; }

/* ===== 申领记录弹窗 ===== */
.records-panel {
	position: fixed; bottom: 0; left: 0; right: 0; background: #ffffff;
	border-radius: 36rpx 36rpx 0 0; z-index: 201; max-height: 85vh;
	padding: 0 36rpx; transform: translateY(100%); transition: transform 0.3s ease;
	display: flex; flex-direction: column;
	padding-bottom: constant(safe-area-inset-bottom); padding-bottom: env(safe-area-inset-bottom);
}
.records-panel.show { transform: translateY(0); }
.records-list { flex: 1; max-height: 65vh; padding: 16rpx 0 36rpx; }
.record-card {
	background: #f8fafc; border-radius: 20rpx; padding: 24rpx 28rpx; margin-bottom: 16rpx;
	border: 1rpx solid rgba(0,0,0,0.04);
}
.record-top {
	display: flex; flex-direction: row; align-items: center; justify-content: space-between; margin-bottom: 12rpx;
}
.record-no { font-size: 24rpx; color: #2b6eff; font-weight: 600; }
.record-status-tag {
	padding: 4rpx 16rpx; border-radius: 16rpx;
}
.record-status-tag.pass { background: rgba(16,185,129,0.08); }
.record-status-tag.reviewing { background: rgba(230,168,23,0.08); }
.record-status-tag.rejected { background: rgba(232,77,77,0.08); }
.record-status-text { font-size: 20rpx; font-weight: 600; }
.record-status-text.pass { color: #10b981; }
.record-status-text.reviewing { color: #e6a817; }
.record-status-text.rejected { color: #e84d4d; }
.record-spare { font-size: 28rpx; color: #1a2233; font-weight: 500; display: block; margin-bottom: 8rpx; }
.record-info { margin-bottom: 8rpx; }
.record-meta { font-size: 22rpx; color: #7a8599; }
.record-bottom {
	display: flex; flex-direction: row; align-items: center; justify-content: space-between;
	padding-top: 12rpx; border-top: 1rpx solid rgba(0,0,0,0.04);
}
.record-time { font-size: 22rpx; color: #b0b8c8; }
.record-applicant { font-size: 22rpx; color: #7a8599; }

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
