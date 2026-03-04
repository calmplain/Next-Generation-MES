<template>
<div class="org-page">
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
          <span class="fi-label">组织ID</span>
          <input v-model="query.orgId" class="fi-input" placeholder="输入组织ID" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">组织名称</span>
          <input v-model="query.orgName" class="fi-input" placeholder="输入组织名称" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">组织类型</span>
          <select v-model="query.orgType" class="fi-input fi-select">
            <option value="">全部</option>
            <option v-for="t in orgTypes" :key="t.value" :value="t.value">{{ t.label }}</option>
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
      <span class="card-t">组织列表</span>
      <div class="hd-actions">
        <span class="pill-c">{{ total }} 条记录</span>
        <button class="btn btn-primary btn-sm" @click="handleCreate">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/></svg>
          新建组织
        </button>
        <button class="btn btn-ghost btn-sm" @click="handleImport" title="从Excel导入数据">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="17 8 12 3 7 8"/><line x1="12" y1="3" x2="12" y2="15"/></svg>
          导入
        </button>
        <button class="btn btn-ghost btn-sm" @click="handleExportData" title="导出当前数据为Excel">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>
          导出
        </button>
        <button class="btn btn-ghost btn-sm" @click="handleExportTemplate" title="下载导入模板">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/><line x1="12" y1="18" x2="12" y2="12"/><line x1="9" y1="15" x2="15" y2="15"/></svg>
          模板
        </button>
        <input ref="importInputRef" type="file" accept=".xlsx,.xls" style="display:none" @change="onFileChange" />
        <button class="btn btn-ghost btn-sm" :disabled="!selectedIds.length" @click="handleBatchDelete">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14a2 2 0 01-2 2H8a2 2 0 01-2-2L5 6"/><path d="M10 11v6"/><path d="M14 11v6"/></svg>
          删除
        </button>
        <button class="btn btn-ghost btn-sm" @click="showColumnSetting = true">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="4" y1="21" x2="4" y2="14"/><line x1="4" y1="10" x2="4" y2="3"/><line x1="12" y1="21" x2="12" y2="12"/><line x1="12" y1="8" x2="12" y2="3"/><line x1="20" y1="21" x2="20" y2="16"/><line x1="20" y1="12" x2="20" y2="3"/><line x1="1" y1="14" x2="7" y2="14"/><line x1="9" y1="8" x2="15" y2="8"/><line x1="17" y1="16" x2="23" y2="16"/></svg>
          字段
        </button>
      </div>
    </div>
    <div class="tw" v-loading="loading">
      <table>
        <thead>
          <tr>
            <th style="width:40px"><input type="checkbox" class="ck" :checked="isAllChecked" @change="toggleAllCheck" /></th>
            <th style="width:50px">序号</th>
            <th v-if="vc.orgId">组织ID</th>
            <th v-if="vc.orgFullName">组织全称</th>
            <th v-if="vc.orgShortName">组织简称</th>
            <th v-if="vc.orgType">组织类型</th>
            <th v-if="vc.parentName">上级组织</th>
            <th v-if="vc.isEnabled">状态</th>
            <th v-if="vc.contactPerson">联系人</th>
            <th v-if="vc.phone">手机</th>
            <th v-if="vc.email">邮箱</th>
            <th v-if="vc.tags">标签</th>
            <th v-if="vc.description">描述</th>
            <th v-if="vc.createdBy">创建人</th>
            <th v-if="vc.createdAt">创建时间</th>
            <th v-if="vc.updatedAt">更新时间</th>
            <th style="width:160px">操作</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="!tableData.length">
            <td :colspan="visibleCount + 3" class="empty-td">
              <div class="empty-state">
                <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M13 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V9z"/><polyline points="13 2 13 9 20 9"/>
                </svg>
                <span>暂无数据</span>
              </div>
            </td>
          </tr>
          <tr v-for="(row, idx) in tableData" :key="row.id" :class="{ 'row-checked': selectedIds.includes(row.id) }">
            <td><input type="checkbox" class="ck" :checked="selectedIds.includes(row.id)" @change="toggleCheck(row.id)" /></td>
            <td class="td-idx">{{ (query.page - 1) * query.pageSize + idx + 1 }}</td>
            <td v-if="vc.orgId" class="td-code">{{ row.orgId }}</td>
            <td v-if="vc.orgFullName" class="td-name">{{ row.orgFullName }}</td>
            <td v-if="vc.orgShortName">{{ row.orgShortName || '—' }}</td>
            <td v-if="vc.orgType"><span class="spill" :class="'ot-' + row.orgType">{{ orgTypeLabel(row.orgType) }}</span></td>
            <td v-if="vc.parentName">{{ row.parentName || '—' }}</td>
            <td v-if="vc.isEnabled"><span class="spill" :class="row.isEnabled ? 's-on' : 's-off'"><span class="sd"></span>{{ row.isEnabled ? '启用' : '停用' }}</span></td>
            <td v-if="vc.contactPerson">{{ row.contactPerson || '—' }}</td>
            <td v-if="vc.phone" class="td-mono">{{ row.phone || '—' }}</td>
            <td v-if="vc.email">{{ row.email || '—' }}</td>
            <td v-if="vc.tags">
              <template v-if="row.tags">
                <span v-for="tag in row.tags.split(',')" :key="tag" class="tag-pill">{{ tag }}</span>
              </template>
              <span v-else class="muted">—</span>
            </td>
            <td v-if="vc.description" class="td-desc">{{ row.description || '—' }}</td>
            <td v-if="vc.createdBy">{{ row.createdBy || '—' }}</td>
            <td v-if="vc.createdAt" class="td-time">{{ fmtDate(row.createdAt) }}</td>
            <td v-if="vc.updatedAt" class="td-time">{{ fmtDate(row.updatedAt) }}</td>
            <td class="td-actions">
              <span class="act-link" @click="handleEdit(row)">编辑</span>
              <span class="act-link" @click="handleDetail(row)">详情</span>
              <span class="act-link act-danger" @click="handleDelete(row)">删除</span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
    <!-- 分页 -->
    <div class="pager-bar">
      <div class="pager-info">
        共 <b>{{ total }}</b> 条，第 {{ query.page }} / {{ totalPages || 1 }} 页
      </div>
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
            <span class="modal-title">{{ dialogMode === 'create' ? '新建组织' : '编辑组织' }}</span>
            <span class="modal-close" @click="dialogVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="form-grid">
              <div class="form-group">
                <label class="fg-label req">组织ID</label>
                <input v-model="form.orgId" class="fg-input" placeholder="如 ORG-009" />
              </div>
              <div class="form-group">
                <label class="fg-label req">组织类型</label>
                <select v-model="form.orgType" class="fg-input fg-select">
                  <option v-for="t in orgTypes" :key="t.value" :value="t.value">{{ t.label }}</option>
                </select>
              </div>
              <div class="form-group span-2">
                <label class="fg-label req">组织全称</label>
                <input v-model="form.orgFullName" class="fg-input" placeholder="请输入组织全称" />
              </div>
              <div class="form-group">
                <label class="fg-label">组织简称</label>
                <input v-model="form.orgShortName" class="fg-input" placeholder="请输入组织简称" />
              </div>
              <div class="form-group">
                <label class="fg-label">上级组织</label>
                <select v-model="form.parentId" class="fg-input fg-select">
                  <option :value="null">无</option>
                  <option v-for="o in parentOptions" :key="o.id" :value="o.id">{{ o.orgShortName || o.orgFullName }}</option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label">联系人</label>
                <input v-model="form.contactPerson" class="fg-input" placeholder="联系人姓名" />
              </div>
              <div class="form-group">
                <label class="fg-label">手机号码</label>
                <input v-model="form.phone" class="fg-input" placeholder="手机号码" />
              </div>
              <div class="form-group span-2">
                <label class="fg-label">邮箱</label>
                <input v-model="form.email" class="fg-input" placeholder="邮箱地址" />
              </div>
              <div class="form-group">
                <label class="fg-label">组织标签</label>
                <input v-model="form.tags" class="fg-input" placeholder="多个用逗号分隔" />
              </div>
              <div class="form-group">
                <label class="fg-label">是否启用</label>
                <div class="fg-switch" @click="form.isEnabled = !form.isEnabled">
                  <div class="switch-track" :class="{ on: form.isEnabled }">
                    <div class="switch-thumb"></div>
                  </div>
                  <span class="switch-text">{{ form.isEnabled ? '启用' : '停用' }}</span>
                </div>
              </div>
              <div class="form-group span-2">
                <label class="fg-label">描述</label>
                <textarea v-model="form.description" class="fg-input fg-textarea" rows="3" placeholder="组织描述信息"></textarea>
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

  <!-- 详情弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="detailVisible" class="modal-mask" @click.self="detailVisible = false">
        <div class="modal-box" style="max-width:560px">
          <div class="modal-hd">
            <span class="modal-title">组织详情</span>
            <span class="modal-close" @click="detailVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="detail-grid">
              <div class="dg-item"><span class="dg-label">组织ID</span><span class="dg-value td-code">{{ detail.orgId }}</span></div>
              <div class="dg-item"><span class="dg-label">组织类型</span><span class="dg-value"><span class="spill" :class="'ot-' + detail.orgType">{{ orgTypeLabel(detail.orgType) }}</span></span></div>
              <div class="dg-item span-2"><span class="dg-label">组织全称</span><span class="dg-value">{{ detail.orgFullName }}</span></div>
              <div class="dg-item"><span class="dg-label">组织简称</span><span class="dg-value">{{ detail.orgShortName || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">上级组织</span><span class="dg-value">{{ detail.parentName || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">状态</span><span class="dg-value"><span class="spill" :class="detail.isEnabled ? 's-on' : 's-off'"><span class="sd"></span>{{ detail.isEnabled ? '启用' : '停用' }}</span></span></div>
              <div class="dg-item"><span class="dg-label">联系人</span><span class="dg-value">{{ detail.contactPerson || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">手机</span><span class="dg-value td-mono">{{ detail.phone || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">邮箱</span><span class="dg-value">{{ detail.email || '—' }}</span></div>
              <div class="dg-item span-2"><span class="dg-label">标签</span><span class="dg-value">
                <template v-if="detail.tags"><span v-for="tag in detail.tags.split(',')" :key="tag" class="tag-pill">{{ tag }}</span></template>
                <span v-else>—</span>
              </span></div>
              <div class="dg-item span-2"><span class="dg-label">描述</span><span class="dg-value">{{ detail.description || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">创建人</span><span class="dg-value">{{ detail.createdBy || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">创建时间</span><span class="dg-value td-time">{{ fmtDate(detail.createdAt) }}</span></div>
              <div class="dg-item span-2"><span class="dg-label">更新时间</span><span class="dg-value td-time">{{ fmtDate(detail.updatedAt) }}</span></div>
            </div>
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
import { orgApi } from '@/api/organization'
import * as XLSX from 'xlsx'
import { useConfirm } from '@/composables/useConfirm.js'

const { confirm } = useConfirm()

const orgTypes = [
  { value: 'group', label: '集团' },
  { value: 'company', label: '公司' },
  { value: 'factory', label: '工厂' },
  { value: 'workshop', label: '车间' },
  { value: 'line', label: '产线' }
]

const allColumns = [
  { key: 'orgId', label: '组织ID' }, { key: 'orgFullName', label: '组织全称' },
  { key: 'orgShortName', label: '组织简称' }, { key: 'orgType', label: '组织类型' },
  { key: 'parentName', label: '上级组织' }, { key: 'isEnabled', label: '是否启用' },
  { key: 'contactPerson', label: '联系人' }, { key: 'phone', label: '手机' },
  { key: 'email', label: '邮箱' }, { key: 'tags', label: '组织标签' },
  { key: 'description', label: '描述' }, { key: 'createdBy', label: '创建人' },
  { key: 'createdAt', label: '创建时间' }, { key: 'updatedAt', label: '更新时间' }
]
const defaultKeys = ['orgId','orgFullName','orgShortName','orgType','parentName','isEnabled','contactPerson','phone','createdBy','createdAt']
const checkedColumns = ref([...defaultKeys])
const showColumnSetting = ref(false)
const vc = reactive({})
function initCols() { allColumns.forEach(c => { vc[c.key] = defaultKeys.includes(c.key) }) }
function applyColumns() { allColumns.forEach(c => { vc[c.key] = checkedColumns.value.includes(c.key) }); showColumnSetting.value = false }
const visibleCount = computed(() => allColumns.filter(c => vc[c.key]).length)

const query = reactive({ orgId: '', orgName: '', orgType: '', page: 1, pageSize: 20 })
const tableData = ref([])
const total = ref(0)
const loading = ref(false)
const selectedIds = ref([])
const totalPages = computed(() => query.pageSize > 0 ? Math.ceil(total.value / query.pageSize) : 0)

const pageNumbers = computed(() => {
  const tp = totalPages.value, cur = query.page, max = 5
  if (tp <= max) return Array.from({ length: tp }, (_, i) => i + 1)
  let start = Math.max(1, cur - Math.floor(max / 2))
  let end = start + max - 1
  if (end > tp) { end = tp; start = end - max + 1 }
  return Array.from({ length: end - start + 1 }, (_, i) => start + i)
})

const isAllChecked = computed(() => tableData.value.length > 0 && tableData.value.every(r => selectedIds.value.includes(r.id)))
function toggleAllCheck() {
  if (isAllChecked.value) { selectedIds.value = [] }
  else { selectedIds.value = tableData.value.map(r => r.id) }
}
function toggleCheck(id) {
  const idx = selectedIds.value.indexOf(id)
  if (idx > -1) selectedIds.value.splice(idx, 1)
  else selectedIds.value.push(id)
}

const dialogVisible = ref(false)
const dialogMode = ref('create')
const submitting = ref(false)
const form = reactive({ id: null, orgId: '', orgFullName: '', orgShortName: '', orgType: 'company', parentId: null, isEnabled: true, contactPerson: '', phone: '', email: '', tags: '', description: '', sortOrder: 0 })
const parentOptions = ref([])

const detailVisible = ref(false)
const detail = ref({})

function orgTypeLabel(t) { return orgTypes.find(x => x.value === t)?.label || t }
function fmtDate(d) {
  if (!d) return '—'
  const dt = new Date(d), p = n => String(n).padStart(2, '0')
  return `${dt.getFullYear()}-${p(dt.getMonth()+1)}-${p(dt.getDate())} ${p(dt.getHours())}:${p(dt.getMinutes())}`
}

async function fetchData() {
  loading.value = true
  try {
    const { data } = await orgApi.list({ orgId: query.orgId || undefined, orgName: query.orgName || undefined, orgType: query.orgType || undefined, page: query.page, pageSize: query.pageSize })
    tableData.value = data.data?.items || []
    total.value = data.data?.total || 0
    selectedIds.value = []
  } catch (e) { ElMessage.error(e.message) }
  finally { loading.value = false }
}
async function fetchParents() {
  try { const { data } = await orgApi.all(); parentOptions.value = data.data || [] } catch {}
}

function handleSearch() { query.page = 1; fetchData() }
function handleReset() { query.orgId = ''; query.orgName = ''; query.orgType = ''; query.page = 1; fetchData() }

function resetForm() { Object.assign(form, { id: null, orgId: '', orgFullName: '', orgShortName: '', orgType: 'company', parentId: null, isEnabled: true, contactPerson: '', phone: '', email: '', tags: '', description: '', sortOrder: 0 }) }
function handleCreate() { dialogMode.value = 'create'; resetForm(); fetchParents(); dialogVisible.value = true }
function handleEdit(row) {
  dialogMode.value = 'edit'
  Object.assign(form, { id: row.id, orgId: row.orgId, orgFullName: row.orgFullName, orgShortName: row.orgShortName || '', orgType: row.orgType, parentId: row.parentId || null, isEnabled: row.isEnabled, contactPerson: row.contactPerson || '', phone: row.phone || '', email: row.email || '', tags: row.tags || '', description: row.description || '', sortOrder: row.sortOrder || 0 })
  fetchParents(); dialogVisible.value = true
}
function handleDetail(row) { detail.value = row; detailVisible.value = true }

async function handleSubmit() {
  if (!form.orgId.trim()) return ElMessage.warning('请输入组织ID')
  if (!form.orgFullName.trim()) return ElMessage.warning('请输入组织全称')
  submitting.value = true
  try {
    if (dialogMode.value === 'create') { await orgApi.create(form); ElMessage.success('创建成功') }
    else { await orgApi.update(form.id, form); ElMessage.success('更新成功') }
    dialogVisible.value = false; fetchData()
  } catch (e) { ElMessage.error(e.message) }
  finally { submitting.value = false }
}

async function handleDelete(row) {
  try {
    await confirm({ title:'删除确认', message:`确定删除「${row.orgFullName}」？此操作不可撤销。`, type:'danger', confirmText:'删除' })
    await orgApi.deleteBatch([row.id])
    ElMessage.success('删除成功')
    fetchData()
  } catch (e) { if (e) ElMessage.error(e.message) }
}
async function handleBatchDelete() {
  try {
    await confirm({ title:'批量删除', message:`确定删除选中的 ${selectedIds.value.length} 个组织？此操作不可撤销。`, type:'danger', confirmText:'删除' })
    await orgApi.deleteBatch(selectedIds.value)
    ElMessage.success('删除成功')
    fetchData()
  } catch (e) { if (e) ElMessage.error(e.message) }
}

// ── 导出数据 ─────────────────────────────────────────────────
const COL_MAP = [
  { key: 'orgId',         header: '组织ID*' },
  { key: 'orgFullName',   header: '组织全称*' },
  { key: 'orgShortName',  header: '组织简称' },
  { key: 'orgType',       header: '组织类型(group/company/factory/workshop/line)*' },
  { key: 'parentName',    header: '上级组织名称' },
  { key: 'contactPerson', header: '联系人' },
  { key: 'phone',         header: '手机' },
  { key: 'email',         header: '邮箱' },
  { key: 'tags',          header: '标签(逗号分隔)' },
  { key: 'isEnabled',     header: '是否启用(true/false)' },
  { key: 'description',   header: '描述' },
]

function handleExportData() {
  if (!tableData.value.length) return ElMessage.warning('当前无数据可导出')
  const rows = tableData.value.map(row =>
    COL_MAP.reduce((obj, col) => {
      obj[col.header] = row[col.key] ?? ''
      return obj
    }, {})
  )
  const ws = XLSX.utils.json_to_sheet(rows)
  ws['!cols'] = COL_MAP.map(() => ({ wch: 22 }))
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, '组织管理')
  XLSX.writeFile(wb, `组织管理_${fmtFileName()}.xlsx`)
  ElMessage.success('导出成功')
}

function handleExportTemplate() {
  const rows = [
    COL_MAP.reduce((obj, col) => { obj[col.header] = ''; return obj }, {}),
    {
      '组织ID*': 'ORG-001', '组织全称*': '示例公司', '组织简称': '示例',
      '组织类型(group/company/factory/workshop/line)*': 'company',
      '上级组织名称': '', '联系人': '张三', '手机': '13800138000',
      '邮箱': 'test@example.com', '标签(逗号分隔)': '重要,总部',
      '是否启用(true/false)': 'true', '描述': '示例数据行，导入时请删除'
    }
  ]
  const ws = XLSX.utils.json_to_sheet(rows)
  ws['!cols'] = COL_MAP.map(() => ({ wch: 22 }))
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, '组织管理导入模板')
  XLSX.writeFile(wb, '组织管理_导入模板.xlsx')
  ElMessage.success('模板已下载，请按表头格式填写后导入')
}

// ── 导入数据 ─────────────────────────────────────────────────
const importInputRef = ref(null)

function handleImport() { importInputRef.value?.click() }

async function onFileChange(e) {
  const file = e.target.files?.[0]
  if (!file) return
  e.target.value = ''

  const buf = await file.arrayBuffer()
  const wb  = XLSX.read(buf, { type: 'array' })
  const ws  = wb.Sheets[wb.SheetNames[0]]
  const rows = XLSX.utils.sheet_to_json(ws, { defval: '' })

  if (!rows.length) return ElMessage.warning('文件中无数据行')

  // 字段映射（支持中文表头）
  const HEADER_TO_KEY = Object.fromEntries(COL_MAP.map(c => [c.header, c.key]))
  const importData = rows.map(row => {
    const obj = {}
    for (const [h, k] of Object.entries(HEADER_TO_KEY)) {
      const v = row[h]
      if (k === 'isEnabled') obj[k] = String(v).toLowerCase() !== 'false'
      else obj[k] = v ?? ''
    }
    return obj
  }).filter(r => r.orgId && r.orgFullName)

  if (!importData.length) return ElMessage.warning('未找到有效数据（orgId 和 orgFullName 为必填）')

  try {
    let ok = 0, fail = 0
    for (const item of importData) {
      try { await orgApi.create({ ...item, orgType: item.orgType || 'company', sortOrder: 0 }); ok++ }
      catch { fail++ }
    }
    ElMessage.success(`导入完成：成功 ${ok} 条${fail ? `，跳过 ${fail} 条（已存在或数据有误）` : ''}`)
    fetchData()
  } catch (e) { ElMessage.error('导入失败：' + e.message) }
}

function fmtFileName() {
  const d = new Date(), p = n => String(n).padStart(2, '0')
  return `${d.getFullYear()}${p(d.getMonth()+1)}${p(d.getDate())}_${p(d.getHours())}${p(d.getMinutes())}`
}

onMounted(() => { initCols(); fetchData() })
</script>

<style scoped>
.org-page { display: flex; flex-direction: column; gap: 14px; }

/* === 卡片 === */
.card { background: var(--card-bg); border-radius: var(--rlg); box-shadow: var(--shadow); overflow: hidden; }
.card-hd { padding: 13px 16px; border-bottom: 1px solid var(--border); display: flex; align-items: center; justify-content: space-between; }
.card-t { font-size: 14px; font-weight: 700; display: flex; align-items: center; }
.card-bd { padding: 14px 16px; }
.hd-actions { display: flex; align-items: center; gap: 8px; }
.pill-c { background: var(--primary-light); color: var(--primary); padding: 3px 10px; border-radius: 20px; font-size: 11px; font-weight: 600; }
.lnk { font-size: 12px; color: var(--primary); cursor: pointer; display: flex; align-items: center; gap: 3px; }
.lnk:hover { text-decoration: underline; }

/* === 按钮 === */
.btn { display: inline-flex; align-items: center; gap: 4px; padding: 7px 14px; border-radius: var(--rsm); font-size: 13px; font-weight: 600; cursor: pointer; border: 1.5px solid transparent; transition: all .15s; font-family: inherit; }
.btn-primary { background: var(--primary); color: #fff; border-color: var(--primary); }
.btn-primary:hover { opacity: .9; box-shadow: 0 2px 8px rgba(59,91,252,0.3); }
.btn-ghost { background: var(--card-bg); color: var(--text-secondary); border-color: var(--border); }
.btn-ghost:hover { color: var(--primary); border-color: var(--primary); background: var(--primary-light); }
.btn-ghost:disabled { opacity: .4; cursor: not-allowed; }
.btn-sm { padding: 5px 10px; font-size: 12px; }

/* === 筛选 === */
.filter-row { display: flex; align-items: flex-end; gap: 12px; flex-wrap: wrap; }
.filter-item { display: flex; flex-direction: column; gap: 4px; min-width: 160px; flex: 1; max-width: 220px; }
.fi-label { font-size: 11px; font-weight: 600; color: var(--text-muted); text-transform: uppercase; letter-spacing: .05em; }
.fi-input { height: 34px; padding: 0 10px; border: 1.5px solid var(--border); border-radius: var(--rsm); font-size: 13px; font-family: inherit; background: var(--card-bg); color: var(--text-primary); outline: none; transition: border .15s; width: 100%; }
.fi-input:focus { border-color: var(--primary); box-shadow: 0 0 0 3px rgba(59,91,252,0.1); }
.fi-select { appearance: none; background-image: url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat: no-repeat; background-position: right 10px center; padding-right: 28px; }

/* === 表格 === */
.tw { overflow-x: auto; }
table { width: 100%; border-collapse: collapse; font-size: 13px; }
th { text-align: left; padding: 9px 14px; font-size: 10.5px; font-weight: 700; color: var(--text-muted); background: var(--bg); border-bottom: 1px solid var(--border); text-transform: uppercase; letter-spacing: .05em; white-space: nowrap; }
td { padding: 10px 14px; border-bottom: 1px solid var(--border); color: var(--text-secondary); white-space: nowrap; max-width: 200px; overflow: hidden; text-overflow: ellipsis; vertical-align: middle; }
tr:last-child td { border-bottom: none; }
tr:hover td { background: rgba(59,91,252,0.02); }
tr.row-checked td { background: var(--primary-light); }
.td-idx { color: var(--text-muted); font-size: 12px; text-align: center; }
.td-code { font-weight: 600; color: var(--primary); font-family: 'SF Mono', 'Cascadia Code', monospace; font-size: 12.5px; }
.td-name { font-weight: 600; color: var(--text-primary); }
.td-mono { font-family: 'SF Mono', 'Cascadia Code', monospace; font-size: 12.5px; }
.td-time { font-size: 12px; color: var(--text-muted); }
.td-desc { max-width: 160px; }
.muted { color: var(--text-muted); }

.ck { width: 15px; height: 15px; accent-color: var(--primary); cursor: pointer; }
.empty-td { text-align: center; padding: 40px !important; }
.empty-state { display: flex; flex-direction: column; align-items: center; gap: 8px; color: var(--text-muted); font-size: 13px; }

/* 胶囊标签 */
.spill { display: inline-flex; align-items: center; gap: 5px; padding: 2px 9px; border-radius: 20px; font-size: 11.5px; font-weight: 600; }
.sd { width: 6px; height: 6px; border-radius: 50%; }
.s-on { background: var(--success-light); color: var(--success); } .s-on .sd { background: var(--success); }
.s-off { background: var(--bg); color: var(--text-muted); } .s-off .sd { background: var(--text-muted); }
.ot-group { background: #FEE2E2; color: var(--danger); }
.ot-company { background: var(--primary-light); color: var(--primary); }
.ot-factory { background: var(--success-light); color: var(--success); }
.ot-workshop { background: var(--warning-light); color: var(--warning); }
.ot-line { background: var(--teal-light); color: var(--teal); }
.tag-pill { display: inline-block; padding: 1px 7px; border-radius: 4px; font-size: 11px; font-weight: 500; background: var(--bg); color: var(--text-secondary); margin-right: 4px; border: 1px solid var(--border); }

/* 操作链接 */
.td-actions { display: flex; gap: 6px; flex-wrap: nowrap; align-items: center; white-space: nowrap; }
.act-link { font-size: 12.5px; font-weight: 500; color: var(--primary); cursor: pointer; padding: 2px 6px; border-radius: 4px; transition: background .15s; }
.act-link:hover { background: var(--primary-light); }
.act-danger { color: var(--danger); }
.act-danger:hover { background: #FEE2E2; }

/* === 分页 === */
.pager-bar { display: flex; align-items: center; justify-content: space-between; padding: 10px 16px; border-top: 1px solid var(--border); }
.pager-info { font-size: 12px; color: var(--text-muted); }
.pager-info b { color: var(--text-primary); font-weight: 700; }
.pager-ctrl { display: flex; align-items: center; gap: 4px; }
.pager-size { height: 30px; padding: 0 24px 0 8px; border: 1.5px solid var(--border); border-radius: 6px; font-size: 12px; font-family: inherit; background: var(--card-bg); color: var(--text-secondary); outline: none; appearance: none; background-image: url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat: no-repeat; background-position: right 6px center; cursor: pointer; margin-right: 4px; }
.pager-btn { width: 30px; height: 30px; display: flex; align-items: center; justify-content: center; border-radius: 6px; border: 1.5px solid var(--border); background: var(--card-bg); color: var(--text-secondary); font-size: 12px; font-weight: 600; cursor: pointer; transition: all .15s; font-family: inherit; }
.pager-btn:hover:not(:disabled) { border-color: var(--primary); color: var(--primary); background: var(--primary-light); }
.pager-btn.active { background: var(--primary); color: #fff; border-color: var(--primary); }
.pager-btn:disabled { opacity: .35; cursor: not-allowed; }

/* === 弹窗 === */
.modal-mask { position: fixed; inset: 0; background: rgba(0,0,0,0.35); z-index: 2000; display: flex; align-items: center; justify-content: center; backdrop-filter: blur(2px); }
.modal-box { background: var(--card-bg); border-radius: var(--rlg); width: 100%; max-width: 620px; box-shadow: 0 20px 60px rgba(0,0,0,0.2); overflow: hidden; }
.modal-hd { padding: 16px 20px; border-bottom: 1px solid var(--border); display: flex; align-items: center; justify-content: space-between; }
.modal-title { font-size: 15px; font-weight: 700; }
.modal-close { cursor: pointer; color: var(--text-muted); display: flex; padding: 4px; border-radius: 6px; transition: all .15s; }
.modal-close:hover { background: #FEE2E2; color: var(--danger); }
.modal-bd { padding: 20px; }
.modal-ft { padding: 14px 20px; border-top: 1px solid var(--border); display: flex; justify-content: flex-end; gap: 8px; }

/* 表单 */
.form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 14px; }
.form-group { display: flex; flex-direction: column; gap: 4px; }
.form-group.span-2 { grid-column: span 2; }
.fg-label { font-size: 12px; font-weight: 600; color: var(--text-secondary); }
.fg-label.req::after { content: ' *'; color: var(--danger); }
.fg-input { height: 36px; padding: 0 10px; border: 1.5px solid var(--border); border-radius: var(--rsm); font-size: 13px; font-family: inherit; background: var(--card-bg); color: var(--text-primary); outline: none; transition: border .15s; width: 100%; }
.fg-input:focus { border-color: var(--primary); box-shadow: 0 0 0 3px rgba(59,91,252,0.1); }
.fg-textarea { height: auto; padding: 8px 10px; resize: vertical; }
.fg-select { appearance: none; background-image: url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat: no-repeat; background-position: right 10px center; padding-right: 28px; cursor: pointer; }
.fg-switch { display: flex; align-items: center; gap: 8px; cursor: pointer; height: 36px; }
.switch-track { width: 40px; height: 22px; border-radius: 11px; background: var(--border); position: relative; transition: background .2s; }
.switch-track.on { background: var(--primary); }
.switch-thumb { width: 18px; height: 18px; border-radius: 50%; background: #fff; position: absolute; top: 2px; left: 2px; transition: transform .2s; box-shadow: 0 1px 3px rgba(0,0,0,0.15); }
.switch-track.on .switch-thumb { transform: translateX(18px); }
.switch-text { font-size: 13px; color: var(--text-secondary); }

/* 详情 */
.detail-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 0; }
.dg-item { padding: 10px 14px; border-bottom: 1px solid var(--border); display: flex; flex-direction: column; gap: 3px; }
.dg-item.span-2 { grid-column: span 2; }
.dg-item:nth-last-child(-n+2) { border-bottom: none; }
.dg-label { font-size: 11px; font-weight: 600; color: var(--text-muted); text-transform: uppercase; letter-spacing: .04em; }
.dg-value { font-size: 13px; color: var(--text-primary); }

/* 字段设置 */
.col-hint { font-size: 12px; color: var(--text-muted); margin-bottom: 10px; }
.col-list { display: grid; grid-template-columns: 1fr 1fr; gap: 6px; }
.col-item { display: flex; align-items: center; gap: 6px; padding: 6px 8px; border-radius: 6px; cursor: pointer; font-size: 13px; color: var(--text-secondary); transition: background .1s; }
.col-item:hover { background: var(--bg); }

/* 动画 */
.modal-enter-active { transition: opacity .2s ease; }
.modal-enter-active .modal-box { animation: modal-in .25s ease; }
.modal-leave-active { transition: opacity .15s ease; }
.modal-enter-from, .modal-leave-to { opacity: 0; }
@keyframes modal-in { from { transform: translateY(20px) scale(0.97); opacity: 0; } to { transform: translateY(0) scale(1); opacity: 1; } }
</style>
