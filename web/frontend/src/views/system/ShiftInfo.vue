<template>
<div class="page">
  <!-- 搜索卡片 -->
  <div class="card">
    <div class="card-hd">
      <span class="card-t">
        <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:6px;vertical-align:-2px">
          <circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/>
        </svg>
        筛选查询
      </span>
      <span class="lnk" @click="handleReset">
        <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="1 4 1 10 7 10"/><path d="M3.51 15a9 9 0 102.13-9.36L1 10"/></svg>
        重置
      </span>
    </div>
    <div class="card-bd">
      <div class="filter-row">
        <div class="filter-item">
          <span class="fi-label">班次名称</span>
          <input v-model="query.shiftName" class="fi-input" placeholder="输入班次名称" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">状态</span>
          <select v-model="query.isEnabled" class="fi-input fi-select">
            <option value="">全部</option>
            <option value="true">启用</option>
            <option value="false">停用</option>
          </select>
        </div>
        <button class="btn btn-primary" @click="handleSearch">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
          查询
        </button>
      </div>
    </div>
  </div>

  <!-- 数据表格卡片 -->
  <div class="card">
    <div class="card-hd">
      <span class="card-t">班次列表</span>
      <div class="hd-actions">
        <span class="pill-c">{{ total }} 条记录</span>
        <button class="btn btn-primary btn-sm" @click="handleCreate">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/></svg>
          新建班次
        </button>
        <button class="btn btn-ghost btn-sm" @click="handleImport" title="从Excel导入">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="17 8 12 3 7 8"/><line x1="12" y1="3" x2="12" y2="15"/></svg>
          导入
        </button>
        <button class="btn btn-ghost btn-sm" @click="handleExportData" title="导出当前数据">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>
          导出
        </button>
        <button class="btn btn-ghost btn-sm" :disabled="!selectedIds.length" @click="handleBatchDelete">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14a2 2 0 01-2 2H8a2 2 0 01-2-2L5 6"/><path d="M10 11v6"/><path d="M14 11v6"/></svg>
          删除
        </button>
        <button class="btn btn-ghost btn-sm" @click="showColumnSetting = true">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="4" y1="21" x2="4" y2="14"/><line x1="4" y1="10" x2="4" y2="3"/><line x1="12" y1="21" x2="12" y2="12"/><line x1="12" y1="8" x2="12" y2="3"/><line x1="20" y1="21" x2="20" y2="16"/><line x1="20" y1="12" x2="20" y2="3"/><line x1="1" y1="14" x2="7" y2="14"/><line x1="9" y1="8" x2="15" y2="8"/><line x1="17" y1="16" x2="23" y2="16"/></svg>
          字段设置
        </button>
        <input ref="importInputRef" type="file" accept=".xlsx,.xls" style="display:none" @change="onFileChange" />
      </div>
    </div>
    <div class="tw" v-loading="loading">
      <table>
        <thead>
          <tr>
            <th style="width:40px"><input type="checkbox" class="ck" :checked="isAllChecked" @change="toggleAllCheck" /></th>
            <th v-if="vc.shiftCode">班次编号</th>
            <th v-if="vc.shiftName">班次名称</th>
            <th v-if="vc.color">班次颜色</th>
            <th v-if="vc.isEnabled">状态</th>
            <th v-if="vc.description">班次说明</th>
            <th v-if="vc.timeRange">时间范围</th>
            <th v-if="vc.restMinutes">休息时长(分钟)</th>
            <th v-if="vc.workMinutes">工作时长(分钟)</th>
            <th v-if="vc.remark">备注</th>
            <th style="width:80px">操作</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="!tableData.length">
            <td :colspan="visibleCount + 2" class="empty-td">
              <div class="empty-state">
                <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg>
                <span>暂无班次数据</span>
              </div>
            </td>
          </tr>
          <tr v-for="row in tableData" :key="row.id" :class="{ 'row-checked': selectedIds.includes(row.id) }">
            <td><input type="checkbox" class="ck" :checked="selectedIds.includes(row.id)" @change="toggleCheck(row.id)" /></td>
            <td v-if="vc.shiftCode" class="td-code">{{ row.shiftCode }}</td>
            <td v-if="vc.shiftName" class="td-name">{{ row.shiftName }}</td>
            <td v-if="vc.color">
              <div class="color-cell">
                <span class="color-dot" :style="{ background: row.color }"></span>
                <span class="color-code">{{ row.color }}</span>
              </div>
            </td>
            <td v-if="vc.isEnabled"><span class="spill" :class="row.isEnabled ? 's-on' : 's-off'"><span class="sd"></span>{{ row.isEnabled ? '启用' : '停用' }}</span></td>
            <td v-if="vc.description" class="td-desc">{{ row.description || '—' }}</td>
            <td v-if="vc.timeRange">
              <div class="time-range-cell">
                <span class="time-badge">{{ fmtTime(row.startTime) }}</span>
                <svg width="10" height="10" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="2.5" stroke-linecap="round"><line x1="5" y1="12" x2="19" y2="12"/><polyline points="12 5 19 12 12 19"/></svg>
                <span class="time-badge">{{ fmtTime(row.endTime) }}</span>
                <span v-if="row.crossDay" class="cross-day-tag">跨天</span>
              </div>
            </td>
            <td v-if="vc.restMinutes" class="td-min">{{ row.restMinutes }}</td>
            <td v-if="vc.workMinutes" class="td-min">{{ row.workMinutes }}</td>
            <td v-if="vc.remark" class="td-desc">{{ row.remark || '—' }}</td>
            <td class="td-actions">
              <span class="act-link" @click="handleEdit(row)">编辑</span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
    <!-- 分页 -->
    <div class="pager-bar">
      <div class="pager-info">共 <b>{{ total }}</b> 条，第 {{ query.page }} / {{ totalPages || 1 }} 页</div>
      <div class="pager-ctrl">
        <select v-model.number="query.pageSize" class="pager-size" @change="query.page = 1; fetchData()">
          <option :value="10">10条/页</option>
          <option :value="20">20条/页</option>
          <option :value="50">50条/页</option>
          <option :value="100">100条/页</option>
        </select>
        <button class="pager-btn" :disabled="query.page <= 1" @click="query.page--; fetchData()">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="15 18 9 12 15 6"/></svg>
        </button>
        <button v-for="p in pageNumbers" :key="p" class="pager-btn" :class="{ active: p === query.page }" @click="query.page = p; fetchData()">{{ p }}</button>
        <button class="pager-btn" :disabled="query.page >= totalPages" @click="query.page++; fetchData()">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
        </button>
      </div>
    </div>
  </div>

  <!-- 新建/编辑弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="dialogVisible" class="modal-mask" @click.self="dialogVisible = false">
        <div class="modal-box">
          <div class="modal-hd">
            <span class="modal-title">{{ dialogMode === 'create' ? '新建班次' : '编辑班次' }}</span>
            <span class="modal-close" @click="dialogVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="form-grid">
              <div class="form-group">
                <label class="fg-label req">班次编号</label>
                <input v-model="form.shiftCode" class="fg-input" placeholder="如 SHIFT-001" :disabled="dialogMode === 'edit'" />
              </div>
              <div class="form-group">
                <label class="fg-label req">班次名称</label>
                <input v-model="form.shiftName" class="fg-input" placeholder="如 早班、夜班" />
              </div>
              <!-- 颜色选择 -->
              <div class="form-group">
                <label class="fg-label">班次颜色</label>
                <div class="color-picker-row">
                  <input type="color" v-model="form.color" class="color-input" />
                  <div class="color-presets">
                    <span v-for="c in colorPresets" :key="c"
                          class="color-preset" :style="{ background: c }"
                          :class="{ 'preset-active': form.color === c }"
                          @click="form.color = c">
                    </span>
                  </div>
                  <span class="color-hex">{{ form.color }}</span>
                </div>
              </div>
              <!-- 状态 -->
              <div class="form-group">
                <label class="fg-label">状态</label>
                <div class="fg-switch" @click="form.isEnabled = !form.isEnabled">
                  <div class="switch-track" :class="{ on: form.isEnabled }"><div class="switch-thumb"></div></div>
                  <span class="switch-text">{{ form.isEnabled ? '启用' : '停用' }}</span>
                </div>
              </div>
              <!-- 时间范围 -->
              <div class="form-group">
                <label class="fg-label req">开始时间</label>
                <input v-model="form.startTime" type="time" class="fg-input" />
              </div>
              <div class="form-group">
                <label class="fg-label req">结束时间</label>
                <div class="time-end-row">
                  <input v-model="form.endTime" type="time" class="fg-input" style="flex:1" />
                  <label class="cross-day-label">
                    <input type="checkbox" v-model="form.crossDay" class="ck" />
                    <span>跨天</span>
                  </label>
                </div>
              </div>
              <!-- 休息/工作时长 -->
              <div class="form-group">
                <label class="fg-label">休息时长（分钟）</label>
                <input v-model.number="form.restMinutes" type="number" min="0" class="fg-input" placeholder="0" />
              </div>
              <div class="form-group">
                <label class="fg-label">工作时长（分钟）</label>
                <div class="work-min-row">
                  <input v-model.number="form.workMinutes" type="number" min="0" class="fg-input" placeholder="自动计算" />
                  <button class="btn-auto" type="button" @click="autoCalcWork">自动</button>
                </div>
              </div>
              <!-- 班次说明 -->
              <div class="form-group span-2">
                <label class="fg-label">班次说明</label>
                <textarea v-model="form.description" class="fg-input fg-textarea" rows="2" placeholder="班次描述信息"></textarea>
              </div>
              <!-- 备注 -->
              <div class="form-group span-2">
                <label class="fg-label">备注</label>
                <textarea v-model="form.remark" class="fg-input fg-textarea" rows="2" placeholder="备注信息"></textarea>
              </div>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="dialogVisible = false">取消</button>
            <button class="btn btn-primary" :disabled="submitting" @click="handleSubmit">
              {{ submitting ? '提交中...' : '确定' }}
            </button>
          </div>
        </div>
      </div>
    </transition>
  </teleport>

  <!-- 字段设置弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="showColumnSetting" class="modal-mask" @click.self="showColumnSetting = false">
        <div class="modal-box" style="max-width:380px">
          <div class="modal-hd">
            <span class="modal-title">字段设置</span>
            <span class="modal-close" @click="showColumnSetting = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <p class="col-hint">勾选要在列表中显示的字段</p>
            <div class="col-list">
              <label v-for="col in allColumns" :key="col.key" class="col-item">
                <input type="checkbox" class="ck" :value="col.key" v-model="checkedColumns" />
                <span>{{ col.label }}</span>
              </label>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="checkedColumns = allColumns.map(c => c.key)">全选</button>
            <button class="btn btn-primary" @click="applyColumns">确定</button>
          </div>
        </div>
      </div>
    </transition>
  </teleport>
</div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { shiftApi } from '@/api/shift.js'
import { useConfirm } from '@/composables/useConfirm.js'
import * as XLSX from 'xlsx'

const { confirm } = useConfirm()

// ── 颜色预设 ─────────────────────────────────────────────────────
const colorPresets = ['#3B5BFC','#10B981','#F59E0B','#EF4444','#8B5CF6','#06B6D4','#EC4899','#F97316']

// ── 字段设置 ────────────────────────────────────────────────────
const allColumns = [
  { key: 'shiftCode',   label: '班次编号'      },
  { key: 'shiftName',   label: '班次名称'      },
  { key: 'color',       label: '班次颜色'      },
  { key: 'isEnabled',   label: '状态'          },
  { key: 'description', label: '班次说明'      },
  { key: 'timeRange',   label: '时间范围'      },
  { key: 'restMinutes', label: '休息时长(分钟)' },
  { key: 'workMinutes', label: '工作时长(分钟)' },
  { key: 'remark',      label: '备注'          },
]
const defaultKeys = ['shiftCode','shiftName','color','isEnabled','description','timeRange','restMinutes','workMinutes']
const checkedColumns    = ref([...defaultKeys])
const showColumnSetting = ref(false)
const vc = reactive({})
function initCols() { allColumns.forEach(c => { vc[c.key] = defaultKeys.includes(c.key) }) }
function applyColumns() { allColumns.forEach(c => { vc[c.key] = checkedColumns.value.includes(c.key) }); showColumnSetting.value = false }
const visibleCount = computed(() => allColumns.filter(c => vc[c.key]).length)

// ── 查询与分页 ───────────────────────────────────────────────────
const query = reactive({ shiftName: '', isEnabled: '', page: 1, pageSize: 20 })
const tableData   = ref([])
const total       = ref(0)
const loading     = ref(false)
const selectedIds = ref([])
const totalPages  = computed(() => query.pageSize > 0 ? Math.ceil(total.value / query.pageSize) : 0)
const pageNumbers = computed(() => {
  const tp = totalPages.value, cur = query.page, max = 5
  if (tp <= max) return Array.from({ length: tp }, (_, i) => i + 1)
  let start = Math.max(1, cur - Math.floor(max / 2))
  let end = start + max - 1
  if (end > tp) { end = tp; start = end - max + 1 }
  return Array.from({ length: end - start + 1 }, (_, i) => start + i)
})
const isAllChecked = computed(() => tableData.value.length > 0 && tableData.value.every(r => selectedIds.value.includes(r.id)))
function toggleAllCheck() { isAllChecked.value ? selectedIds.value = [] : selectedIds.value = tableData.value.map(r => r.id) }
function toggleCheck(id) { const i = selectedIds.value.indexOf(id); i > -1 ? selectedIds.value.splice(i, 1) : selectedIds.value.push(id) }

async function fetchData() {
  loading.value = true
  try {
    const params = { page: query.page, pageSize: query.pageSize }
    if (query.shiftName) params.shiftName = query.shiftName
    if (query.isEnabled !== '') params.isEnabled = query.isEnabled
    const { data } = await shiftApi.list(params)
    tableData.value  = data.data?.items || []
    total.value      = data.data?.total || 0
    selectedIds.value = []
  } catch (e) { ElMessage.error(e.message) }
  finally { loading.value = false }
}
function handleSearch() { query.page = 1; fetchData() }
function handleReset() { query.shiftName = ''; query.isEnabled = ''; query.page = 1; fetchData() }

// ── 新建/编辑 ────────────────────────────────────────────────────
const dialogVisible = ref(false)
const dialogMode    = ref('create')
const submitting    = ref(false)
const form = reactive({
  id: null, shiftCode: '', shiftName: '', startTime: '08:00', endTime: '17:00',
  crossDay: false, color: '#3B5BFC', restMinutes: 60, workMinutes: 480,
  isEnabled: true, description: '', remark: ''
})

function resetForm() {
  Object.assign(form, { id:null, shiftCode:'', shiftName:'', startTime:'08:00', endTime:'17:00', crossDay:false, color:'#3B5BFC', restMinutes:60, workMinutes:480, isEnabled:true, description:'', remark:'' })
}
function handleCreate() { dialogMode.value = 'create'; resetForm(); dialogVisible.value = true }
function handleEdit(row) {
  dialogMode.value = 'edit'
  Object.assign(form, {
    id: row.id, shiftCode: row.shiftCode, shiftName: row.shiftName,
    startTime: fmtTime(row.startTime), endTime: fmtTime(row.endTime),
    crossDay: row.crossDay, color: row.color || '#3B5BFC',
    restMinutes: row.restMinutes || 0, workMinutes: row.workMinutes || 0,
    isEnabled: row.isEnabled, description: row.description || '', remark: row.remark || ''
  })
  dialogVisible.value = true
}

// 自动计算工作时长
function autoCalcWork() {
  if (!form.startTime || !form.endTime) return
  const [sh, sm] = form.startTime.split(':').map(Number)
  const [eh, em] = form.endTime.split(':').map(Number)
  let total = (eh * 60 + em) - (sh * 60 + sm)
  if (total <= 0 || form.crossDay) total += 24 * 60
  form.workMinutes = Math.max(0, total - (form.restMinutes || 0))
}

async function handleSubmit() {
  if (!form.shiftCode.trim()) return ElMessage.warning('请输入班次编号')
  if (!form.shiftName.trim()) return ElMessage.warning('请输入班次名称')
  if (!form.startTime) return ElMessage.warning('请选择开始时间')
  if (!form.endTime)   return ElMessage.warning('请选择结束时间')
  submitting.value = true
  try {
    const payload = {
      shiftCode: form.shiftCode, shiftName: form.shiftName,
      startTime: form.startTime, endTime: form.endTime,
      crossDay: form.crossDay, color: form.color,
      restMinutes: form.restMinutes, workMinutes: form.workMinutes,
      isEnabled: form.isEnabled,
      description: form.description || undefined, remark: form.remark || undefined
    }
    if (dialogMode.value === 'create') { await shiftApi.create(payload); ElMessage.success('创建成功') }
    else { await shiftApi.update(form.id, payload); ElMessage.success('更新成功') }
    dialogVisible.value = false; fetchData()
  } catch (e) { ElMessage.error(e.message) }
  finally { submitting.value = false }
}

// ── 删除 ─────────────────────────────────────────────────────────
async function handleBatchDelete() {
  try {
    await confirm({ title:'批量删除', message:`确定删除选中的 ${selectedIds.value.length} 个班次？此操作不可撤销。`, type:'danger', confirmText:'删除' })
    await shiftApi.deleteBatch(selectedIds.value)
    ElMessage.success('删除成功'); fetchData()
  } catch (e) { if (e) ElMessage.error(e.message) }
}

// ── 导出 ─────────────────────────────────────────────────────────
const COL_MAP = [
  { key: 'shiftCode',   header: '班次编号*'   },
  { key: 'shiftName',   header: '班次名称*'   },
  { key: 'color',       header: '班次颜色'    },
  { key: 'isEnabled',   header: '是否启用'    },
  { key: 'startTime',   header: '开始时间*'   },
  { key: 'endTime',     header: '结束时间*'   },
  { key: 'crossDay',    header: '是否跨天'    },
  { key: 'restMinutes', header: '休息时长(分钟)' },
  { key: 'workMinutes', header: '工作时长(分钟)' },
  { key: 'description', header: '班次说明'    },
  { key: 'remark',      header: '备注'        },
]
function handleExportData() {
  if (!tableData.value.length) return ElMessage.warning('当前无数据可导出')
  const rows = tableData.value.map(row =>
    COL_MAP.reduce((obj, col) => {
      let v = row[col.key] ?? ''
      if (col.key === 'isEnabled') v = v ? '是' : '否'
      if (col.key === 'crossDay')  v = v ? '是' : '否'
      if (col.key === 'startTime' || col.key === 'endTime') v = fmtTime(v)
      obj[col.header] = v; return obj
    }, {})
  )
  const ws = XLSX.utils.json_to_sheet(rows)
  ws['!cols'] = COL_MAP.map(() => ({ wch: 18 }))
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, '班次信息')
  XLSX.writeFile(wb, `班次信息_${fmtFileName()}.xlsx`)
  ElMessage.success('导出成功')
}

// ── 导入 ─────────────────────────────────────────────────────────
const importInputRef = ref(null)
function handleImport() { importInputRef.value?.click() }
async function onFileChange(e) {
  const file = e.target.files?.[0]
  if (!file) return
  e.target.value = ''
  const buf  = await file.arrayBuffer()
  const wb   = XLSX.read(buf, { type: 'array' })
  const ws   = wb.Sheets[wb.SheetNames[0]]
  const rows = XLSX.utils.sheet_to_json(ws, { defval: '' })
  if (!rows.length) return ElMessage.warning('文件中无数据行')
  const importData = rows.map(row => ({
    shiftCode:   String(row['班次编号*']   || '').trim(),
    shiftName:   String(row['班次名称*']   || '').trim(),
    startTime:   String(row['开始时间*']   || '08:00').trim(),
    endTime:     String(row['结束时间*']   || '17:00').trim(),
    crossDay:    row['是否跨天'] === '是',
    color:       String(row['班次颜色']    || '#3B5BFC').trim(),
    restMinutes: Number(row['休息时长(分钟)'] || 0),
    workMinutes: Number(row['工作时长(分钟)'] || 0),
    isEnabled:   row['是否启用'] !== '否',
    description: String(row['班次说明'] || '').trim() || undefined,
    remark:      String(row['备注']     || '').trim() || undefined,
  })).filter(r => r.shiftCode && r.shiftName)
  if (!importData.length) return ElMessage.warning('未找到有效数据（班次编号和名称为必填）')
  let ok = 0, fail = 0
  for (const item of importData) {
    try { await shiftApi.create(item); ok++ } catch { fail++ }
  }
  ElMessage.success(`导入完成：成功 ${ok} 条${fail ? `，跳过 ${fail} 条` : ''}`)
  fetchData()
}

// ── 工具 ─────────────────────────────────────────────────────────
function fmtTime(t) {
  if (!t) return '—'
  if (typeof t === 'string' && t.includes(':')) return t.substring(0, 5)
  return String(t)
}
function fmtFileName() {
  const d = new Date(), p = n => String(n).padStart(2,'0')
  return `${d.getFullYear()}${p(d.getMonth()+1)}${p(d.getDate())}_${p(d.getHours())}${p(d.getMinutes())}`
}

onMounted(() => { initCols(); fetchData() })
</script>

<style scoped>
.page { display:flex; flex-direction:column; gap:14px; }

/* === 卡片 === */
.card { background:var(--card-bg); border-radius:var(--rlg); box-shadow:var(--shadow); overflow:hidden; }
.card-hd { padding:13px 16px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; }
.card-t { font-size:14px; font-weight:700; display:flex; align-items:center; }
.card-bd { padding:14px 16px; }
.hd-actions { display:flex; align-items:center; gap:8px; flex-wrap:wrap; }
.pill-c { background:var(--primary-light); color:var(--primary); padding:3px 10px; border-radius:20px; font-size:11px; font-weight:600; }
.lnk { font-size:12px; color:var(--primary); cursor:pointer; display:flex; align-items:center; gap:3px; }
.lnk:hover { text-decoration:underline; }

/* === 按钮 === */
.btn { display:inline-flex; align-items:center; gap:4px; padding:7px 14px; border-radius:var(--rsm); font-size:13px; font-weight:600; cursor:pointer; border:1.5px solid transparent; transition:all .15s; font-family:inherit; }
.btn-primary { background:var(--primary); color:#fff; border-color:var(--primary); }
.btn-primary:hover { opacity:.9; box-shadow:0 2px 8px rgba(59,91,252,0.3); }
.btn-ghost { background:var(--card-bg); color:var(--text-secondary); border-color:var(--border); }
.btn-ghost:hover { color:var(--primary); border-color:var(--primary); background:var(--primary-light); }
.btn-ghost:disabled { opacity:.4; cursor:not-allowed; }
.btn-sm { padding:5px 10px; font-size:12px; }

/* === 筛选 === */
.filter-row { display:flex; align-items:flex-end; gap:12px; flex-wrap:wrap; }
.filter-item { display:flex; flex-direction:column; gap:4px; min-width:160px; flex:1; max-width:220px; }
.fi-label { font-size:11px; font-weight:600; color:var(--text-muted); text-transform:uppercase; letter-spacing:.05em; }
.fi-input { height:34px; padding:0 10px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; transition:border .15s; width:100%; }
.fi-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,0.1); }
.fi-select { appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 10px center; padding-right:28px; }

/* === 表格 === */
.tw { overflow-x:auto; }
table { width:100%; border-collapse:collapse; font-size:13px; }
th { text-align:left; padding:9px 14px; font-size:10.5px; font-weight:700; color:var(--text-muted); background:var(--bg); border-bottom:1px solid var(--border); text-transform:uppercase; letter-spacing:.05em; white-space:nowrap; }
td { padding:10px 14px; border-bottom:1px solid var(--border); color:var(--text-secondary); white-space:nowrap; max-width:200px; overflow:hidden; text-overflow:ellipsis; vertical-align:middle; }
tr:last-child td { border-bottom:none; }
tr:hover td { background:rgba(59,91,252,0.02); }
tr.row-checked td { background:var(--primary-light); }
.td-code { font-weight:600; color:var(--primary); font-family:'SF Mono','Cascadia Code',monospace; font-size:12.5px; }
.td-name { font-weight:600; color:var(--text-primary); }
.td-desc { max-width:150px; color:var(--text-muted); }
.td-min { text-align:center; font-weight:600; color:var(--text-primary); }
.muted { color:var(--text-muted); }
.ck { width:15px; height:15px; accent-color:var(--primary); cursor:pointer; }
.empty-td { text-align:center; padding:40px !important; }
.empty-state { display:flex; flex-direction:column; align-items:center; gap:8px; color:var(--text-muted); font-size:13px; }

/* 颜色单元格 */
.color-cell { display:flex; align-items:center; gap:7px; }
.color-dot { width:14px; height:14px; border-radius:50%; flex-shrink:0; border:1px solid rgba(0,0,0,0.08); }
.color-code { font-family:'SF Mono','Cascadia Code',monospace; font-size:12px; color:var(--text-muted); }

/* 时间范围单元格 */
.time-range-cell { display:flex; align-items:center; gap:5px; }
.time-badge { background:var(--bg); border:1px solid var(--border); border-radius:4px; padding:1px 7px; font-size:12px; font-weight:600; color:var(--text-primary); font-family:'SF Mono','Cascadia Code',monospace; }
.cross-day-tag { background:#FEF3C7; color:#D97706; border-radius:4px; padding:1px 6px; font-size:11px; font-weight:600; }

/* 胶囊 */
.spill { display:inline-flex; align-items:center; gap:5px; padding:2px 9px; border-radius:20px; font-size:11.5px; font-weight:600; }
.sd { width:6px; height:6px; border-radius:50%; }
.s-on  { background:var(--success-light); color:var(--success); } .s-on .sd  { background:var(--success); }
.s-off { background:var(--bg); color:var(--text-muted); }         .s-off .sd { background:var(--text-muted); }

/* 操作链接 */
.td-actions { display:flex; gap:6px; }
.act-link { font-size:12.5px; font-weight:500; color:var(--primary); cursor:pointer; padding:2px 6px; border-radius:4px; transition:background .15s; }
.act-link:hover { background:var(--primary-light); }

/* === 分页 === */
.pager-bar { display:flex; align-items:center; justify-content:space-between; padding:10px 16px; border-top:1px solid var(--border); }
.pager-info { font-size:12px; color:var(--text-muted); }
.pager-info b { color:var(--text-primary); font-weight:700; }
.pager-ctrl { display:flex; align-items:center; gap:4px; }
.pager-size { height:30px; padding:0 24px 0 8px; border:1.5px solid var(--border); border-radius:6px; font-size:12px; font-family:inherit; background:var(--card-bg); color:var(--text-secondary); outline:none; appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 6px center; cursor:pointer; margin-right:4px; }
.pager-btn { width:30px; height:30px; display:flex; align-items:center; justify-content:center; border-radius:6px; border:1.5px solid var(--border); background:var(--card-bg); color:var(--text-secondary); font-size:12px; font-weight:600; cursor:pointer; transition:all .15s; font-family:inherit; }
.pager-btn:hover:not(:disabled) { border-color:var(--primary); color:var(--primary); background:var(--primary-light); }
.pager-btn.active { background:var(--primary); color:#fff; border-color:var(--primary); }
.pager-btn:disabled { opacity:.35; cursor:not-allowed; }

/* === 弹窗 === */
.modal-mask { position:fixed; inset:0; background:rgba(0,0,0,0.35); z-index:2000; display:flex; align-items:center; justify-content:center; backdrop-filter:blur(2px); }
.modal-box { background:var(--card-bg); border-radius:var(--rlg); width:100%; max-width:580px; box-shadow:0 20px 60px rgba(0,0,0,0.2); overflow:hidden; max-height:90vh; display:flex; flex-direction:column; }
.modal-hd { padding:16px 20px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; flex-shrink:0; }
.modal-title { font-size:15px; font-weight:700; }
.modal-close { cursor:pointer; color:var(--text-muted); display:flex; padding:4px; border-radius:6px; transition:all .15s; }
.modal-close:hover { background:#FEE2E2; color:var(--danger); }
.modal-bd { padding:20px; overflow-y:auto; flex:1; }
.modal-ft { padding:14px 20px; border-top:1px solid var(--border); display:flex; justify-content:flex-end; gap:8px; flex-shrink:0; }

/* 表单 */
.form-grid { display:grid; grid-template-columns:1fr 1fr; gap:14px; }
.form-group { display:flex; flex-direction:column; gap:4px; }
.form-group.span-2 { grid-column:span 2; }
.fg-label { font-size:12px; font-weight:600; color:var(--text-secondary); }
.fg-label.req::after { content:' *'; color:var(--danger); }
.fg-input { height:36px; padding:0 10px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; transition:border .15s; width:100%; box-sizing:border-box; }
.fg-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,0.1); }
.fg-input:disabled { background:var(--bg); cursor:not-allowed; }
.fg-textarea { height:auto; padding:8px 10px; resize:vertical; }
.fg-select { appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 10px center; padding-right:28px; cursor:pointer; }
.fg-switch { display:flex; align-items:center; gap:8px; cursor:pointer; height:36px; }
.switch-track { width:40px; height:22px; border-radius:11px; background:var(--border); position:relative; transition:background .2s; }
.switch-track.on { background:var(--primary); }
.switch-thumb { width:18px; height:18px; border-radius:50%; background:#fff; position:absolute; top:2px; left:2px; transition:transform .2s; box-shadow:0 1px 3px rgba(0,0,0,0.15); }
.switch-track.on .switch-thumb { transform:translateX(18px); }
.switch-text { font-size:13px; color:var(--text-secondary); }

/* 颜色选择器 */
.color-picker-row { display:flex; align-items:center; gap:10px; height:36px; }
.color-input { width:36px; height:30px; border:1.5px solid var(--border); border-radius:6px; padding:2px; cursor:pointer; background:var(--card-bg); }
.color-presets { display:flex; gap:5px; }
.color-preset { width:20px; height:20px; border-radius:50%; cursor:pointer; border:2px solid transparent; transition:transform .15s, border-color .15s; flex-shrink:0; }
.color-preset:hover { transform:scale(1.15); }
.color-preset.preset-active { border-color:var(--text-primary); transform:scale(1.15); }
.color-hex { font-size:12px; color:var(--text-muted); font-family:'SF Mono','Cascadia Code',monospace; }

/* 时间结束行 */
.time-end-row { display:flex; align-items:center; gap:8px; }
.cross-day-label { display:flex; align-items:center; gap:5px; font-size:12.5px; color:var(--text-secondary); cursor:pointer; white-space:nowrap; flex-shrink:0; }

/* 工作时长行 */
.work-min-row { display:flex; align-items:center; gap:6px; }
.btn-auto { height:36px; padding:0 10px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:12px; font-weight:600; background:var(--bg); color:var(--primary); cursor:pointer; white-space:nowrap; flex-shrink:0; font-family:inherit; transition:all .15s; }
.btn-auto:hover { border-color:var(--primary); background:var(--primary-light); }

/* 字段设置 */
.col-hint { font-size:12px; color:var(--text-muted); margin-bottom:10px; }
.col-list { display:grid; grid-template-columns:1fr 1fr; gap:6px; }
.col-item { display:flex; align-items:center; gap:6px; padding:6px 8px; border-radius:6px; cursor:pointer; font-size:13px; color:var(--text-secondary); transition:background .1s; }
.col-item:hover { background:var(--bg); }

/* 动画 */
.modal-enter-active { transition:opacity .2s ease; }
.modal-enter-active .modal-box { animation:modal-in .25s ease; }
.modal-leave-active { transition:opacity .15s ease; }
.modal-enter-from, .modal-leave-to { opacity:0; }
@keyframes modal-in { from { transform:translateY(20px) scale(0.97); opacity:0; } to { transform:translateY(0) scale(1); opacity:1; } }
</style>
