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
          <span class="fi-label">用户名</span>
          <input v-model="query.userName" class="fi-input" placeholder="输入用户名" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">姓名</span>
          <input v-model="query.realName" class="fi-input" placeholder="输入真实姓名" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">角色</span>
          <select v-model="query.role" class="fi-input fi-select">
            <option value="">全部</option>
            <option v-for="r in roles" :key="r.value" :value="r.value">{{ r.label }}</option>
          </select>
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

  <!-- 数据表格 -->
  <div class="card">
    <div class="card-hd">
      <span class="card-t">用户列表</span>
      <div class="hd-actions">
        <span class="pill-c">{{ total }} 条记录</span>
        <button class="btn btn-primary btn-sm" @click="handleCreate">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/></svg>
          新建
        </button>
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
            <th v-if="vc.userName">用户名</th>
            <th v-if="vc.realName">姓名</th>
            <th v-if="vc.role">角色</th>
            <th v-if="vc.phone">手机</th>
            <th v-if="vc.avatar">头像</th>
            <th v-if="vc.clientType">终端类型</th>
            <th v-if="vc.lastLoginAt">最后登录</th>
            <th v-if="vc.createdAt">创建时间</th>
            <th v-if="vc.updatedAt">更新时间</th>
            <th style="width:160px">操作</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="!tableData.length">
            <td :colspan="visibleCount + 3" class="empty-td">
              <div class="empty-state">
                <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="7" r="4"/><path d="M20 21v-2a8 8 0 00-16 0v2"/></svg>
                <span>暂无数据</span>
              </div>
            </td>
          </tr>
          <tr v-for="(row, idx) in tableData" :key="row.id" :class="{ 'row-checked': selectedIds.includes(row.id) }">
            <td><input type="checkbox" class="ck" :checked="selectedIds.includes(row.id)" @change="toggleCheck(row.id)" /></td>
            <td class="td-idx">{{ (query.page - 1) * query.pageSize + idx + 1 }}</td>
            <td v-if="vc.userName">
              <div class="user-cell">
                <div class="user-avatar">{{ (row.realName || row.userName || '?')[0] }}</div>
                <span class="td-code">{{ row.userName }}</span>
              </div>
            </td>
            <td v-if="vc.realName" class="td-name">{{ row.realName || '—' }}</td>
            <td v-if="vc.role"><span class="spill" :class="'role-' + row.role">{{ roleLabel(row.role) }}</span></td>
            <td v-if="vc.phone" class="td-mono">{{ row.phone || '—' }}</td>
            <td v-if="vc.avatar">
              <img v-if="row.avatar" :src="row.avatar" class="avatar-img" />
              <span v-else class="muted">—</span>
            </td>
            <td v-if="vc.clientType"><span class="tag-pill">{{ row.clientType || 'web' }}</span></td>
            <td v-if="vc.lastLoginAt" class="td-time">{{ fmtDate(row.lastLoginAt) }}</td>
            <td v-if="vc.createdAt" class="td-time">{{ fmtDate(row.createdAt) }}</td>
            <td v-if="vc.updatedAt" class="td-time">{{ fmtDate(row.updatedAt) }}</td>
            <td class="td-actions">
              <span class="act-link" @click="handleEdit(row)">编辑</span>
              <span class="act-link" @click="handleResetPwd(row)">重置密码</span>
              <span class="act-link act-danger" @click="handleDelete(row)">删除</span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
    <div class="pager-bar">
      <div class="pager-info">共 <b>{{ total }}</b> 条，第 {{ query.page }} / {{ totalPages || 1 }} 页</div>
      <div class="pager-ctrl">
        <select v-model.number="query.pageSize" class="pager-size" @change="query.page = 1; fetchData()">
          <option :value="10">10条/页</option><option :value="20">20条/页</option>
          <option :value="50">50条/页</option><option :value="100">100条/页</option>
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
            <span class="modal-title">{{ dialogMode === 'create' ? '新建用户' : '编辑用户' }}</span>
            <span class="modal-close" @click="dialogVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="form-grid">
              <div class="form-group">
                <label class="fg-label req">用户名</label>
                <input v-model="form.userName" class="fg-input" placeholder="登录账号" :disabled="dialogMode === 'edit'" />
              </div>
              <div class="form-group">
                <label class="fg-label req">角色</label>
                <select v-model="form.role" class="fg-input fg-select">
                  <option v-for="r in roles" :key="r.value" :value="r.value">{{ r.label }}</option>
                </select>
              </div>
              <div v-if="dialogMode === 'create'" class="form-group">
                <label class="fg-label req">初始密码</label>
                <input v-model="form.password" type="password" class="fg-input" placeholder="至少8位" />
              </div>
              <div class="form-group">
                <label class="fg-label">真实姓名</label>
                <input v-model="form.realName" class="fg-input" placeholder="请输入真实姓名" />
              </div>
              <div class="form-group">
                <label class="fg-label">手机号码</label>
                <input v-model="form.phone" class="fg-input" placeholder="手机号码" />
              </div>
              <div class="form-group">
                <label class="fg-label">终端类型</label>
                <select v-model="form.clientType" class="fg-input fg-select">
                  <option value="web">Web</option><option value="pda">PDA</option><option value="pad">Pad</option>
                </select>
              </div>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="dialogVisible = false">取消</button>
            <button class="btn btn-primary" :disabled="submitting" @click="handleSubmit">{{ submitting ? '提交中...' : '确定' }}</button>
          </div>
        </div>
      </div>
    </transition>
  </teleport>

  <!-- 重置密码弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="resetPwdVisible" class="modal-mask" @click.self="resetPwdVisible = false">
        <div class="modal-box" style="max-width:400px">
          <div class="modal-hd">
            <span class="modal-title">重置密码 - {{ resetTarget?.userName }}</span>
            <span class="modal-close" @click="resetPwdVisible = false"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg></span>
          </div>
          <div class="modal-bd">
            <div class="form-group">
              <label class="fg-label req">新密码</label>
              <input v-model="newPassword" type="password" class="fg-input" placeholder="至少8位" />
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="resetPwdVisible = false">取消</button>
            <button class="btn btn-primary" @click="submitResetPwd">确定</button>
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
          <div class="modal-hd"><span class="modal-title">字段设置</span><span class="modal-close" @click="showColumnSetting = false"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg></span></div>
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
import { userApi } from '@/api/user.js'
import { useConfirm } from '@/composables/useConfirm.js'

const { confirm } = useConfirm()

const roles = [
  { value: 'admin',    label: '管理员' },
  { value: 'manager',  label: '主管' },
  { value: 'operator', label: '操作员' },
  { value: 'viewer',   label: '只读' },
]

const allColumns = [
  { key: 'userName', label: '用户名' }, { key: 'realName', label: '姓名' },
  { key: 'role', label: '角色' }, { key: 'phone', label: '手机' },
  { key: 'avatar', label: '头像' }, { key: 'clientType', label: '终端类型' },
  { key: 'lastLoginAt', label: '最后登录' }, { key: 'createdAt', label: '创建时间' },
  { key: 'updatedAt', label: '更新时间' }
]
const defaultKeys = ['userName','realName','role','phone','clientType','lastLoginAt','createdAt']
const checkedColumns = ref([...defaultKeys])
const showColumnSetting = ref(false)
const vc = reactive({})
function initCols() { allColumns.forEach(c => { vc[c.key] = defaultKeys.includes(c.key) }) }
function applyColumns() { allColumns.forEach(c => { vc[c.key] = checkedColumns.value.includes(c.key) }); showColumnSetting.value = false }
const visibleCount = computed(() => allColumns.filter(c => vc[c.key]).length)

const query = reactive({ userName: '', realName: '', role: '', isEnabled: '', page: 1, pageSize: 20 })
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
function toggleAllCheck() { isAllChecked.value ? selectedIds.value = [] : selectedIds.value = tableData.value.map(r => r.id) }
function toggleCheck(id) { const i = selectedIds.value.indexOf(id); i > -1 ? selectedIds.value.splice(i, 1) : selectedIds.value.push(id) }

const dialogVisible = ref(false)
const dialogMode = ref('create')
const submitting = ref(false)
const form = reactive({ id: null, userName: '', password: '', realName: '', role: 'operator', phone: '', clientType: 'web' })

const resetPwdVisible = ref(false)
const resetTarget = ref(null)
const newPassword = ref('')

function roleLabel(r) { return roles.find(x => x.value === r)?.label || r }
function fmtDate(d) {
  if (!d) return '—'
  const dt = new Date(d), p = n => String(n).padStart(2, '0')
  return `${dt.getFullYear()}-${p(dt.getMonth()+1)}-${p(dt.getDate())} ${p(dt.getHours())}:${p(dt.getMinutes())}`
}

async function fetchData() {
  loading.value = true
  try {
    const params = { page: query.page, pageSize: query.pageSize }
    if (query.userName) params.userName = query.userName
    if (query.realName) params.realName = query.realName
    if (query.role) params.role = query.role
    if (query.isEnabled !== '') params.isEnabled = query.isEnabled
    const { data } = await userApi.list(params)
    tableData.value = data.data?.items || []
    total.value = data.data?.total || 0
    selectedIds.value = []
  } catch (e) { ElMessage.error(e.message) }
  finally { loading.value = false }
}

function handleSearch() { query.page = 1; fetchData() }
function handleReset() { query.userName = ''; query.realName = ''; query.role = ''; query.isEnabled = ''; query.page = 1; fetchData() }

function resetForm() { Object.assign(form, { id: null, userName: '', password: '', realName: '', role: 'operator', phone: '', clientType: 'web' }) }
function handleCreate() { dialogMode.value = 'create'; resetForm(); dialogVisible.value = true }
function handleEdit(row) {
  dialogMode.value = 'edit'
  Object.assign(form, { id: row.id, userName: row.userName, password: '', realName: row.realName || '', role: row.role, phone: row.phone || '', clientType: row.clientType || 'web' })
  dialogVisible.value = true
}
function handleResetPwd(row) { resetTarget.value = row; newPassword.value = ''; resetPwdVisible.value = true }

async function handleSubmit() {
  if (!form.userName.trim()) return ElMessage.warning('请输入用户名')
  if (dialogMode.value === 'create' && !form.password) return ElMessage.warning('请设置初始密码')
  submitting.value = true
  try {
    if (dialogMode.value === 'create') { await userApi.create(form); ElMessage.success('创建成功') }
    else { await userApi.update(form.id, form); ElMessage.success('更新成功') }
    dialogVisible.value = false; fetchData()
  } catch (e) { ElMessage.error(e.message) }
  finally { submitting.value = false }
}

async function submitResetPwd() {
  if (!newPassword.value || newPassword.value.length < 8) return ElMessage.warning('密码至少8位')
  try { await userApi.resetPwd(resetTarget.value.id, newPassword.value); ElMessage.success('密码已重置'); resetPwdVisible.value = false }
  catch (e) { ElMessage.error(e.message) }
}

async function handleDelete(row) {
  try {
    await confirm({ title:'删除确认', message:`确定删除用户「${row.userName}」？此操作不可撤销。`, type:'danger', confirmText:'删除' })
    await userApi.deleteBatch([row.id])
    ElMessage.success('删除成功')
    fetchData()
  } catch (e) { if (e) ElMessage.error(e.message) }
}
async function handleBatchDelete() {
  try {
    await confirm({ title:'批量删除', message:`确定删除选中的 ${selectedIds.value.length} 个用户？此操作不可撤销。`, type:'danger', confirmText:'删除' })
    await userApi.deleteBatch(selectedIds.value)
    ElMessage.success('删除成功')
    fetchData()
  } catch (e) { if (e) ElMessage.error(e.message) }
}

onMounted(() => { initCols(); fetchData() })
</script>

<style scoped>
.page { display:flex; flex-direction:column; gap:14px; }
.card { background:var(--card-bg); border-radius:var(--rlg); box-shadow:var(--shadow); overflow:hidden; }
.card-hd { padding:13px 16px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; }
.card-t { font-size:14px; font-weight:700; display:flex; align-items:center; }
.card-bd { padding:14px 16px; }
.hd-actions { display:flex; align-items:center; gap:8px; }
.pill-c { background:var(--primary-light); color:var(--primary); padding:3px 10px; border-radius:20px; font-size:11px; font-weight:600; }
.lnk { font-size:12px; color:var(--primary); cursor:pointer; display:flex; align-items:center; gap:3px; }
.lnk:hover { text-decoration:underline; }

.btn { display:inline-flex; align-items:center; gap:4px; padding:7px 14px; border-radius:var(--rsm); font-size:13px; font-weight:600; cursor:pointer; border:1.5px solid transparent; transition:all .15s; font-family:inherit; }
.btn-primary { background:var(--primary); color:#fff; border-color:var(--primary); }
.btn-primary:hover { opacity:.9; box-shadow:0 2px 8px rgba(59,91,252,0.3); }
.btn-ghost { background:var(--card-bg); color:var(--text-secondary); border-color:var(--border); }
.btn-ghost:hover { color:var(--primary); border-color:var(--primary); background:var(--primary-light); }
.btn-ghost:disabled { opacity:.4; cursor:not-allowed; }
.btn-sm { padding:5px 10px; font-size:12px; }

.filter-row { display:flex; align-items:flex-end; gap:12px; flex-wrap:wrap; }
.filter-item { display:flex; flex-direction:column; gap:4px; min-width:140px; flex:1; max-width:200px; }
.fi-label { font-size:11px; font-weight:600; color:var(--text-muted); text-transform:uppercase; letter-spacing:.05em; }
.fi-input { height:34px; padding:0 10px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; transition:border .15s; width:100%; }
.fi-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,0.1); }
.fi-select { appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 10px center; padding-right:28px; }

.tw { overflow-x:auto; }
table { width:100%; border-collapse:collapse; font-size:13px; }
th { text-align:left; padding:9px 14px; font-size:10.5px; font-weight:700; color:var(--text-muted); background:var(--bg); border-bottom:1px solid var(--border); text-transform:uppercase; letter-spacing:.05em; white-space:nowrap; }
td { padding:10px 14px; border-bottom:1px solid var(--border); color:var(--text-secondary); white-space:nowrap; max-width:200px; overflow:hidden; text-overflow:ellipsis; }
tr:last-child td { border-bottom:none; }
tr:hover td { background:rgba(59,91,252,0.02); }
tr.row-checked td { background:var(--primary-light); }
.td-idx { color:var(--text-muted); font-size:12px; text-align:center; }
.td-code { font-weight:600; color:var(--primary); font-family:'SF Mono','Cascadia Code',monospace; font-size:12.5px; }
.td-name { font-weight:600; color:var(--text-primary); }
.td-mono { font-family:'SF Mono','Cascadia Code',monospace; font-size:12.5px; }
.td-time { font-size:12px; color:var(--text-muted); }
.muted { color:var(--text-muted); }
.ck { width:15px; height:15px; accent-color:var(--primary); cursor:pointer; }
.empty-td { text-align:center; padding:40px !important; }
.empty-state { display:flex; flex-direction:column; align-items:center; gap:8px; color:var(--text-muted); font-size:13px; }

.user-cell { display:flex; align-items:center; gap:8px; }
.user-avatar { width:28px; height:28px; border-radius:50%; background:var(--primary-light); color:var(--primary); display:flex; align-items:center; justify-content:center; font-size:12px; font-weight:700; flex-shrink:0; }
.avatar-img { width:28px; height:28px; border-radius:50%; object-fit:cover; }

.spill { display:inline-flex; align-items:center; gap:5px; padding:2px 9px; border-radius:20px; font-size:11.5px; font-weight:600; }
.role-admin   { background:#FEE2E2; color:var(--danger); }
.role-manager { background:var(--warning-light); color:var(--warning); }
.role-operator{ background:var(--success-light); color:var(--success); }
.role-viewer  { background:var(--bg); color:var(--text-muted); }
.tag-pill { display:inline-block; padding:1px 7px; border-radius:4px; font-size:11px; font-weight:500; background:var(--bg); color:var(--text-secondary); border:1px solid var(--border); }

.td-actions { display:flex; gap:6px; }
.act-link { font-size:12.5px; font-weight:500; color:var(--primary); cursor:pointer; padding:2px 6px; border-radius:4px; transition:background .15s; }
.act-link:hover { background:var(--primary-light); }
.act-danger { color:var(--danger); }
.act-danger:hover { background:#FEE2E2; }

.pager-bar { display:flex; align-items:center; justify-content:space-between; padding:10px 16px; border-top:1px solid var(--border); }
.pager-info { font-size:12px; color:var(--text-muted); }
.pager-info b { color:var(--text-primary); font-weight:700; }
.pager-ctrl { display:flex; align-items:center; gap:4px; }
.pager-size { height:30px; padding:0 24px 0 8px; border:1.5px solid var(--border); border-radius:6px; font-size:12px; font-family:inherit; background:var(--card-bg); color:var(--text-secondary); outline:none; appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 6px center; cursor:pointer; margin-right:4px; }
.pager-btn { width:30px; height:30px; display:flex; align-items:center; justify-content:center; border-radius:6px; border:1.5px solid var(--border); background:var(--card-bg); color:var(--text-secondary); font-size:12px; font-weight:600; cursor:pointer; transition:all .15s; font-family:inherit; }
.pager-btn:hover:not(:disabled) { border-color:var(--primary); color:var(--primary); background:var(--primary-light); }
.pager-btn.active { background:var(--primary); color:#fff; border-color:var(--primary); }
.pager-btn:disabled { opacity:.35; cursor:not-allowed; }

.modal-mask { position:fixed; inset:0; background:rgba(0,0,0,0.35); z-index:2000; display:flex; align-items:center; justify-content:center; backdrop-filter:blur(2px); }
.modal-box { background:var(--card-bg); border-radius:var(--rlg); width:100%; max-width:580px; box-shadow:0 20px 60px rgba(0,0,0,0.2); overflow:hidden; }
.modal-hd { padding:16px 20px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; }
.modal-title { font-size:15px; font-weight:700; }
.modal-close { cursor:pointer; color:var(--text-muted); display:flex; padding:4px; border-radius:6px; transition:all .15s; }
.modal-close:hover { background:#FEE2E2; color:var(--danger); }
.modal-bd { padding:20px; }
.modal-ft { padding:14px 20px; border-top:1px solid var(--border); display:flex; justify-content:flex-end; gap:8px; }
.form-grid { display:grid; grid-template-columns:1fr 1fr; gap:14px; }
.form-group { display:flex; flex-direction:column; gap:4px; }
.fg-label { font-size:12px; font-weight:600; color:var(--text-secondary); }
.fg-label.req::after { content:' *'; color:var(--danger); }
.fg-input { height:36px; padding:0 10px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; transition:border .15s; width:100%; }
.fg-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,0.1); }
.fg-input:disabled { background:var(--bg); cursor:not-allowed; }
.fg-select { appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 10px center; padding-right:28px; cursor:pointer; }
.col-hint { font-size:12px; color:var(--text-muted); margin-bottom:10px; }
.col-list { display:grid; grid-template-columns:1fr 1fr; gap:6px; }
.col-item { display:flex; align-items:center; gap:6px; padding:6px 8px; border-radius:6px; cursor:pointer; font-size:13px; color:var(--text-secondary); transition:background .1s; }
.col-item:hover { background:var(--bg); }
.modal-enter-active { transition:opacity .2s ease; }
.modal-enter-active .modal-box { animation:modal-in .25s ease; }
.modal-leave-active { transition:opacity .15s ease; }
.modal-enter-from, .modal-leave-to { opacity:0; }
@keyframes modal-in { from { transform:translateY(20px) scale(0.97); opacity:0; } to { transform:translateY(0) scale(1); opacity:1; } }
</style>
