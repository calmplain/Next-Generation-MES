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
          <span class="fi-label">工号</span>
          <input v-model="query.jobNumber" class="fi-input" placeholder="输入工号" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">姓名</span>
          <input v-model="query.realName" class="fi-input" placeholder="输入姓名" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">部门</span>
          <input v-model="query.deptName" class="fi-input" placeholder="输入部门名称" @keyup.enter="handleSearch" />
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

  <!-- 数据表格卡片 -->
  <div class="card">
    <div class="card-hd">
      <span class="card-t">用户列表</span>
      <div class="hd-actions">
        <span class="pill-c">{{ total }} 条记录</span>
        <button class="btn btn-primary btn-sm" @click="handleCreate">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/></svg>
          新建用户
        </button>
        <button class="btn btn-ghost btn-sm" @click="handleImport" title="从Excel导入">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="17 8 12 3 7 8"/><line x1="12" y1="3" x2="12" y2="15"/></svg>
          导入
        </button>
        <button class="btn btn-ghost btn-sm" @click="handleExportData" title="导出当前数据">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>
          导出
        </button>
        <button class="btn btn-ghost btn-sm" :disabled="!selectedIds.length" @click="handleBatchCertify" title="岗位认证">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 11.08V12a10 10 0 11-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/></svg>
          岗位认证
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
            <th style="width:50px">序号</th>
            <th style="width:56px">头像</th>
            <th v-if="vc.jobNumber">工号</th>
            <th v-if="vc.realName">姓名</th>
            <th v-if="vc.role">角色</th>
            <th v-if="vc.gender">性别</th>
            <th v-if="vc.isEnabled">状态</th>
            <th v-if="vc.deptName">部门名称</th>
            <th v-if="vc.productionLine">所属产线</th>
            <th v-if="vc.emergencyContact">紧急联系人</th>
            <th v-if="vc.certStatus">岗位认证</th>
            <th v-if="vc.hireDate">入职日期</th>
            <th v-if="vc.scheduleType">排班类型</th>
            <th v-if="vc.createdBy">创建人</th>
            <th v-if="vc.createdAt">创建时间</th>
            <th v-if="vc.updatedAt">更新时间</th>
            <th v-if="vc.remark">备注</th>
            <th style="width:160px">操作</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="!tableData.length">
            <td :colspan="visibleCount + 4" class="empty-td">
              <div class="empty-state">
                <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="7" r="4"/><path d="M20 21v-2a8 8 0 00-16 0v2"/></svg>
                <span>暂无用户数据</span>
              </div>
            </td>
          </tr>
          <tr v-for="(row, idx) in tableData" :key="row.id" :class="{ 'row-checked': selectedIds.includes(row.id) }">
            <td><input type="checkbox" class="ck" :checked="selectedIds.includes(row.id)" @change="toggleCheck(row.id)" /></td>
            <td class="td-idx">{{ (query.page - 1) * query.pageSize + idx + 1 }}</td>
            <td>
              <div class="avatar-wrap">
                <img v-if="row.avatar" :src="row.avatar" class="user-avatar-img" />
                <div v-else class="user-avatar-txt">{{ avatarLetter(row) }}</div>
              </div>
            </td>
            <td v-if="vc.jobNumber" class="td-code">{{ row.jobNumber || '—' }}</td>
            <td v-if="vc.realName" class="td-name">{{ row.realName || row.userName }}</td>
            <td v-if="vc.role"><span class="spill" :class="'role-' + row.role">{{ roleLabel(row.role) }}</span></td>
            <td v-if="vc.gender"><span class="spill" :class="row.gender === 'female' ? 'g-female' : 'g-male'">{{ row.gender === 'female' ? '女' : '男' }}</span></td>
            <td v-if="vc.isEnabled"><span class="spill" :class="row.isEnabled ? 's-on' : 's-off'"><span class="sd"></span>{{ row.isEnabled ? '启用' : '停用' }}</span></td>
            <td v-if="vc.deptName">{{ row.deptName || '—' }}</td>
            <td v-if="vc.productionLine">{{ row.productionLine || '—' }}</td>
            <td v-if="vc.emergencyContact">{{ row.emergencyContact || '—' }}</td>
            <td v-if="vc.certStatus"><span class="spill" :class="'cert-' + row.certStatus">{{ certLabel(row.certStatus) }}</span></td>
            <td v-if="vc.hireDate" class="td-time">{{ row.hireDate || '—' }}</td>
            <td v-if="vc.scheduleType"><span v-if="row.scheduleType" class="tag-pill">{{ scheduleLabel(row.scheduleType) }}</span><span v-else class="muted">—</span></td>
            <td v-if="vc.createdBy">{{ row.createdBy || '—' }}</td>
            <td v-if="vc.createdAt" class="td-time">{{ fmtDate(row.createdAt) }}</td>
            <td v-if="vc.updatedAt" class="td-time">{{ fmtDate(row.updatedAt) }}</td>
            <td v-if="vc.remark" class="td-desc">{{ row.remark || '—' }}</td>
            <td class="td-actions">
              <span class="act-link" @click="handleEdit(row)">编辑</span>
              <span class="act-link" @click="handleResetPwd(row)">修改密码</span>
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
        <div class="modal-box" style="max-width:660px">
          <div class="modal-hd">
            <span class="modal-title">{{ dialogMode === 'create' ? '新建用户' : '编辑用户' }}</span>
            <span class="modal-close" @click="dialogVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <!-- 头像区域 -->
            <div class="avatar-editor">
              <div class="avatar-preview" @click="triggerAvatarUpload">
                <img v-if="form.avatarPreview || form.avatar" :src="form.avatarPreview || form.avatar" class="ap-img" />
                <div v-else class="ap-placeholder">
                  <span class="ap-letter">{{ avatarLetterFromForm() }}</span>
                </div>
                <div class="ap-hover">
                  <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#fff" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M23 19a2 2 0 01-2 2H3a2 2 0 01-2-2V8a2 2 0 012-2h4l2-3h6l2 3h4a2 2 0 012 2z"/><circle cx="12" cy="13" r="4"/></svg>
                  <span>更换头像</span>
                </div>
              </div>
              <input ref="avatarInputRef" type="file" accept="image/*" style="display:none" @change="onAvatarChange" />
              <div class="avatar-tip">点击头像可更换，支持 JPG/PNG</div>
            </div>
            <div class="form-grid">
              <div class="form-group">
                <label class="fg-label req">用户名</label>
                <input v-model="form.userName" class="fg-input" placeholder="登录账号" :disabled="dialogMode === 'edit'" />
              </div>
              <div v-if="dialogMode === 'create'" class="form-group">
                <label class="fg-label req">初始密码</label>
                <input v-model="form.password" type="password" class="fg-input" placeholder="至少6位" />
              </div>
              <div class="form-group">
                <label class="fg-label req">姓名</label>
                <input v-model="form.realName" class="fg-input" placeholder="员工真实姓名" />
              </div>
              <div class="form-group">
                <label class="fg-label">工号</label>
                <input v-model="form.jobNumber" class="fg-input" placeholder="如 EMP-001" />
              </div>
              <div class="form-group">
                <label class="fg-label req">角色</label>
                <select v-model="form.role" class="fg-input fg-select">
                  <option v-for="r in roles" :key="r.value" :value="r.value">{{ r.label }}</option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label">性别</label>
                <select v-model="form.gender" class="fg-input fg-select">
                  <option value="male">男</option>
                  <option value="female">女</option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label">状态</label>
                <div class="fg-switch" @click="form.isEnabled = !form.isEnabled">
                  <div class="switch-track" :class="{ on: form.isEnabled }">
                    <div class="switch-thumb"></div>
                  </div>
                  <span class="switch-text">{{ form.isEnabled ? '启用' : '停用' }}</span>
                </div>
              </div>
              <div class="form-group">
                <label class="fg-label">部门名称</label>
                <input v-model="form.deptName" class="fg-input" placeholder="所属部门" />
              </div>
              <div class="form-group">
                <label class="fg-label">所属产线</label>
                <input v-model="form.productionLine" class="fg-input" placeholder="所属产线" />
              </div>
              <div class="form-group">
                <label class="fg-label">紧急联系人</label>
                <input v-model="form.emergencyContact" class="fg-input" placeholder="紧急联系人姓名及电话" />
              </div>
              <div class="form-group">
                <label class="fg-label">岗位认证状态</label>
                <select v-model="form.certStatus" class="fg-input fg-select">
                  <option v-for="c in certOptions" :key="c.value" :value="c.value">{{ c.label }}</option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label">入职日期</label>
                <input v-model="form.hireDate" type="date" class="fg-input" />
              </div>
              <div class="form-group">
                <label class="fg-label">排班类型</label>
                <select v-model="form.scheduleType" class="fg-input fg-select">
                  <option value="">请选择</option>
                  <option v-for="s in scheduleOptions" :key="s.value" :value="s.value">{{ s.label }}</option>
                </select>
              </div>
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

  <!-- 修改密码弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="resetPwdVisible" class="modal-mask" @click.self="resetPwdVisible = false">
        <div class="modal-box" style="max-width:400px">
          <div class="modal-hd">
            <span class="modal-title">修改密码 — {{ resetTarget?.realName || resetTarget?.userName }}</span>
            <span class="modal-close" @click="resetPwdVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="form-group">
              <label class="fg-label req">新密码</label>
              <input v-model="newPassword" type="password" class="fg-input" placeholder="至少6位" />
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
        <div class="modal-box" style="max-width:400px">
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
import { userApi } from '@/api/user.js'
import { useConfirm } from '@/composables/useConfirm.js'
import * as XLSX from 'xlsx'

const { confirm } = useConfirm()

// ── 枚举选项 ────────────────────────────────────────────────────
const roles = [
  { value: 'admin',    label: '系统管理员' },
  { value: 'manager',  label: '生产主管'   },
  { value: 'operator', label: '操作员'     },
  { value: 'viewer',   label: '只读用户'   },
]
const certOptions = [
  { value: 'none',       label: '未认证' },
  { value: 'pending',    label: '待认证' },
  { value: 'certified',  label: '已认证' },
  { value: 'expired',    label: '已过期' },
]
const scheduleOptions = [
  { value: 'day_shift',   label: '白班'   },
  { value: 'night_shift', label: '夜班'   },
  { value: 'rotation',    label: '轮班'   },
  { value: 'flexible',    label: '弹性班' },
]

function roleLabel(v)     { return roles.find(r => r.value === v)?.label || v }
function certLabel(v)     { return certOptions.find(c => c.value === v)?.label || v }
function scheduleLabel(v) { return scheduleOptions.find(s => s.value === v)?.label || v }
function avatarLetter(row) {
  const n = row.realName || row.userName || '?'
  return /[\u4e00-\u9fa5]/.test(n) ? n.slice(-2) : n[0].toUpperCase()
}
function fmtDate(d) {
  if (!d) return '—'
  const dt = new Date(d), p = n => String(n).padStart(2, '0')
  return `${dt.getFullYear()}-${p(dt.getMonth()+1)}-${p(dt.getDate())} ${p(dt.getHours())}:${p(dt.getMinutes())}`
}
function fmtFileName() {
  const d = new Date(), p = n => String(n).padStart(2,'0')
  return `${d.getFullYear()}${p(d.getMonth()+1)}${p(d.getDate())}_${p(d.getHours())}${p(d.getMinutes())}`
}

// ── 字段设置 ────────────────────────────────────────────────────
const allColumns = [
  { key: 'jobNumber',        label: '工号'       },
  { key: 'realName',         label: '姓名'       },
  { key: 'role',             label: '角色'       },
  { key: 'gender',           label: '性别'       },
  { key: 'isEnabled',        label: '状态'       },
  { key: 'deptName',         label: '部门名称'   },
  { key: 'productionLine',   label: '所属产线'   },
  { key: 'emergencyContact', label: '紧急联系人' },
  { key: 'certStatus',       label: '岗位认证'   },
  { key: 'hireDate',         label: '入职日期'   },
  { key: 'scheduleType',     label: '排班类型'   },
  { key: 'createdBy',        label: '创建人'     },
  { key: 'createdAt',        label: '创建时间'   },
  { key: 'updatedAt',        label: '更新时间'   },
  { key: 'remark',           label: '备注'       },
]
const defaultKeys = ['jobNumber','realName','role','gender','isEnabled','deptName','productionLine','certStatus','hireDate','scheduleType','createdAt']
const checkedColumns  = ref([...defaultKeys])
const showColumnSetting = ref(false)
const vc = reactive({})
function initCols() { allColumns.forEach(c => { vc[c.key] = defaultKeys.includes(c.key) }) }
function applyColumns() { allColumns.forEach(c => { vc[c.key] = checkedColumns.value.includes(c.key) }); showColumnSetting.value = false }
const visibleCount = computed(() => allColumns.filter(c => vc[c.key]).length)

// ── 查询与分页 ───────────────────────────────────────────────────
const query = reactive({ jobNumber: '', realName: '', deptName: '', role: '', isEnabled: '', page: 1, pageSize: 20 })
const tableData  = ref([])
const total      = ref(0)
const loading    = ref(false)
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
    if (query.jobNumber)  params.jobNumber  = query.jobNumber
    if (query.realName)   params.realName   = query.realName
    if (query.deptName)   params.deptName   = query.deptName
    if (query.role)       params.role       = query.role
    if (query.isEnabled !== '') params.isEnabled = query.isEnabled
    const { data } = await userApi.list(params)
    tableData.value  = data.data?.items || []
    total.value      = data.data?.total || 0
    selectedIds.value = []
  } catch (e) { ElMessage.error(e.message) }
  finally { loading.value = false }
}
function handleSearch() { query.page = 1; fetchData() }
function handleReset() { Object.assign(query, { jobNumber:'', realName:'', deptName:'', role:'', isEnabled:'', page:1 }); fetchData() }

// ── 新建/编辑 ───────────────────────────────────────────────────
const dialogVisible = ref(false)
const dialogMode    = ref('create')
const submitting    = ref(false)
const avatarInputRef = ref(null)
const form = reactive({
  id: null, userName: '', password: '', realName: '', jobNumber: '',
  role: 'operator', gender: 'male', isEnabled: true, deptName: '', productionLine: '',
  emergencyContact: '', certStatus: 'none', hireDate: '', scheduleType: '', remark: '',
  avatar: '', avatarPreview: '', avatarFile: null
})

function resetForm() {
  Object.assign(form, { id:null, userName:'', password:'', realName:'', jobNumber:'',
    role:'operator', gender:'male', isEnabled:true, deptName:'', productionLine:'',
    emergencyContact:'', certStatus:'none', hireDate:'', scheduleType:'', remark:'',
    avatar:'', avatarPreview:'', avatarFile:null })
}
function handleCreate() { dialogMode.value = 'create'; resetForm(); dialogVisible.value = true }
function handleEdit(row) {
  dialogMode.value = 'edit'
  Object.assign(form, {
    id: row.id, userName: row.userName, password: '', realName: row.realName || '',
    jobNumber: row.jobNumber || '', role: row.role, gender: row.gender || 'male',
    isEnabled: row.isEnabled, deptName: row.deptName || '', productionLine: row.productionLine || '',
    emergencyContact: row.emergencyContact || '', certStatus: row.certStatus || 'none',
    hireDate: row.hireDate || '', scheduleType: row.scheduleType || '', remark: row.remark || '',
    avatar: row.avatar || '', avatarPreview: '', avatarFile: null
  })
  dialogVisible.value = true
}
function avatarLetterFromForm() {
  const n = form.realName || form.userName || '?'
  return /[\u4e00-\u9fa5]/.test(n) ? n.slice(-2) : (n[0] || '?').toUpperCase()
}
function triggerAvatarUpload() { avatarInputRef.value?.click() }
function onAvatarChange(e) {
  const file = e.target.files?.[0]
  if (!file) return
  e.target.value = ''
  if (file.size > 2 * 1024 * 1024) return ElMessage.warning('头像文件不能超过2MB')
  form.avatarFile = file
  form.avatarPreview = URL.createObjectURL(file)
}

async function handleSubmit() {
  if (!form.userName.trim()) return ElMessage.warning('请输入用户名')
  if (dialogMode.value === 'create' && !form.password) return ElMessage.warning('请设置初始密码')
  if (!form.realName.trim()) return ElMessage.warning('请输入姓名')
  submitting.value = true
  try {
    const payload = {
      userName: form.userName, realName: form.realName, jobNumber: form.jobNumber || undefined,
      role: form.role, gender: form.gender, isEnabled: form.isEnabled,
      deptName: form.deptName || undefined, productionLine: form.productionLine || undefined,
      emergencyContact: form.emergencyContact || undefined, certStatus: form.certStatus,
      hireDate: form.hireDate || undefined, scheduleType: form.scheduleType || undefined,
      remark: form.remark || undefined
    }
    let userId = form.id
    if (dialogMode.value === 'create') {
      payload.password = form.password
      const res = await userApi.create(payload)
      userId = res?.data?.data  // 后端返回新建用户ID
      ElMessage.success('创建成功')
    } else {
      await userApi.update(form.id, payload)
      ElMessage.success('更新成功')
    }
    // 如果选了头像文件则上传
    if (form.avatarFile && userId) {
      try {
        await userApi.uploadAvatar(userId, form.avatarFile)
      } catch {
        ElMessage.warning('用户已保存，但头像上传失败，请重试')
      }
    }
    dialogVisible.value = false; fetchData()
  } catch (e) { ElMessage.error(e.message) }
  finally { submitting.value = false }
}

// ── 修改密码 ────────────────────────────────────────────────────
const resetPwdVisible = ref(false)
const resetTarget     = ref(null)
const newPassword     = ref('')
function handleResetPwd(row) { resetTarget.value = row; newPassword.value = ''; resetPwdVisible.value = true }
async function submitResetPwd() {
  if (!newPassword.value || newPassword.value.length < 6) return ElMessage.warning('密码至少6位')
  try {
    await userApi.resetPwd(resetTarget.value.id, newPassword.value)
    ElMessage.success('密码修改成功')
    resetPwdVisible.value = false
  } catch (e) { ElMessage.error(e.message) }
}

// ── 删除 ────────────────────────────────────────────────────────
async function handleBatchDelete() {
  try {
    await confirm({ title:'批量删除', message:`确定删除选中的 ${selectedIds.value.length} 位用户？此操作不可撤销。`, type:'danger', confirmText:'删除' })
    await userApi.deleteBatch(selectedIds.value)
    ElMessage.success('删除成功'); fetchData()
  } catch (e) { if (e) ElMessage.error(e.message) }
}

// ── 岗位认证 ────────────────────────────────────────────────────
async function handleBatchCertify() {
  try {
    await confirm({ title:'岗位认证', message:`确定将选中的 ${selectedIds.value.length} 位用户标记为「已认证」？`, type:'warning', confirmText:'确认认证' })
    await userApi.batchCertify(selectedIds.value)
    ElMessage.success('岗位认证成功'); fetchData()
  } catch (e) { if (e) ElMessage.error(e.message) }
}

// ── 导出 ────────────────────────────────────────────────────────
const COL_MAP = [
  { key: 'jobNumber',        header: '工号'       },
  { key: 'realName',         header: '姓名'       },
  { key: 'userName',         header: '用户名'     },
  { key: 'role',             header: '角色'       },
  { key: 'gender',           header: '性别'       },
  { key: 'isEnabled',        header: '状态'       },
  { key: 'deptName',         header: '部门名称'   },
  { key: 'productionLine',   header: '所属产线'   },
  { key: 'emergencyContact', header: '紧急联系人' },
  { key: 'certStatus',       header: '岗位认证状态' },
  { key: 'hireDate',         header: '入职日期'   },
  { key: 'scheduleType',     header: '排班类型'   },
  { key: 'remark',           header: '备注'       },
]
function handleExportData() {
  if (!tableData.value.length) return ElMessage.warning('当前无数据可导出')
  const rows = tableData.value.map(row =>
    COL_MAP.reduce((obj, col) => {
      let v = row[col.key] ?? ''
      if (col.key === 'role')         v = roleLabel(v)
      if (col.key === 'certStatus')   v = certLabel(v)
      if (col.key === 'scheduleType') v = scheduleLabel(v)
      if (col.key === 'gender')       v = v === 'female' ? '女' : '男'
      if (col.key === 'isEnabled')    v = v ? '启用' : '停用'
      obj[col.header] = v
      return obj
    }, {})
  )
  const ws = XLSX.utils.json_to_sheet(rows)
  ws['!cols'] = COL_MAP.map(() => ({ wch: 18 }))
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, '用户管理')
  XLSX.writeFile(wb, `用户管理_${fmtFileName()}.xlsx`)
  ElMessage.success('导出成功')
}

// ── 导入 ────────────────────────────────────────────────────────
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

  const reverseRole     = Object.fromEntries(roles.map(r => [r.label, r.value]))
  const reverseCert     = Object.fromEntries(certOptions.map(c => [c.label, c.value]))
  const reverseSchedule = Object.fromEntries(scheduleOptions.map(s => [s.label, s.value]))

  const importData = rows.map(row => ({
    userName:         String(row['用户名']   || '').trim(),
    password:         String(row['初始密码'] || 'Humes@2025').trim(),
    realName:         String(row['姓名']     || '').trim(),
    jobNumber:        String(row['工号']     || '').trim() || undefined,
    role:             reverseRole[row['角色']] || 'operator',
    gender:           row['性别'] === '女' ? 'female' : 'male',
    isEnabled:        row['状态'] !== '停用',
    deptName:         String(row['部门名称']   || '').trim() || undefined,
    productionLine:   String(row['所属产线']   || '').trim() || undefined,
    emergencyContact: String(row['紧急联系人'] || '').trim() || undefined,
    certStatus:       reverseCert[row['岗位认证状态']] || 'none',
    hireDate:         String(row['入职日期']   || '').trim() || undefined,
    scheduleType:     reverseSchedule[row['排班类型']] || undefined,
    remark:           String(row['备注']       || '').trim() || undefined,
  })).filter(r => r.userName)

  if (!importData.length) return ElMessage.warning('未找到有效数据（用户名为必填）')
  let ok = 0, fail = 0
  for (const item of importData) {
    try { await userApi.create(item); ok++ } catch { fail++ }
  }
  ElMessage.success(`导入完成：成功 ${ok} 条${fail ? `，跳过 ${fail} 条（已存在或数据有误）` : ''}`)
  fetchData()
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
.filter-item { display:flex; flex-direction:column; gap:4px; min-width:140px; flex:1; max-width:200px; }
.fi-label { font-size:11px; font-weight:600; color:var(--text-muted); text-transform:uppercase; letter-spacing:.05em; }
.fi-input { height:34px; padding:0 10px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; transition:border .15s; width:100%; }
.fi-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,0.1); }
.fi-select { appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 10px center; padding-right:28px; }

/* === 表格 === */
.tw { overflow-x:auto; }
table { width:100%; border-collapse:collapse; font-size:13px; }
th { text-align:left; padding:9px 14px; font-size:10.5px; font-weight:700; color:var(--text-muted); background:var(--bg); border-bottom:1px solid var(--border); text-transform:uppercase; letter-spacing:.05em; white-space:nowrap; }
td { padding:10px 14px; border-bottom:1px solid var(--border); color:var(--text-secondary); white-space:nowrap; max-width:180px; overflow:hidden; text-overflow:ellipsis; vertical-align:middle; }
tr:last-child td { border-bottom:none; }
tr:hover td { background:rgba(59,91,252,0.02); }
tr.row-checked td { background:var(--primary-light); }
.td-idx { color:var(--text-muted); font-size:12px; text-align:center; }
.td-code { font-weight:600; color:var(--primary); font-family:'SF Mono','Cascadia Code',monospace; font-size:12.5px; }
.td-name { font-weight:600; color:var(--text-primary); }
.td-time { font-size:12px; color:var(--text-muted); }
.td-desc { max-width:140px; color:var(--text-muted); }
.muted { color:var(--text-muted); }
.ck { width:15px; height:15px; accent-color:var(--primary); cursor:pointer; }
.empty-td { text-align:center; padding:40px !important; }
.empty-state { display:flex; flex-direction:column; align-items:center; gap:8px; color:var(--text-muted); font-size:13px; }

/* 圆形头像 */
.avatar-wrap { display:flex; align-items:center; justify-content:center; }
.user-avatar-img { width:32px; height:32px; border-radius:50%; object-fit:cover; border:1.5px solid var(--border); }
.user-avatar-txt { width:32px; height:32px; border-radius:50%; background:var(--primary-light); color:var(--primary); display:flex; align-items:center; justify-content:center; font-size:11px; font-weight:700; flex-shrink:0; }

/* 胶囊标签 */
.spill { display:inline-flex; align-items:center; gap:5px; padding:2px 9px; border-radius:20px; font-size:11.5px; font-weight:600; }
.sd { width:6px; height:6px; border-radius:50%; }
.s-on  { background:var(--success-light); color:var(--success); }  .s-on  .sd { background:var(--success); }
.s-off { background:var(--bg); color:var(--text-muted); }          .s-off .sd { background:var(--text-muted); }
.g-male   { background:var(--primary-light); color:var(--primary); }
.g-female { background:#FDF2F8; color:#BE185D; }
.role-admin    { background:#FEE2E2; color:var(--danger); }
.role-manager  { background:var(--warning-light); color:var(--warning); }
.role-operator { background:var(--success-light); color:var(--success); }
.role-viewer   { background:var(--bg); color:var(--text-muted); }
.cert-certified { background:var(--success-light); color:var(--success); }
.cert-pending   { background:var(--warning-light); color:var(--warning); }
.cert-expired   { background:#FEE2E2; color:var(--danger); }
.cert-none      { background:var(--bg); color:var(--text-muted); }
.tag-pill { display:inline-block; padding:1px 7px; border-radius:4px; font-size:11px; font-weight:500; background:var(--bg); color:var(--text-secondary); border:1px solid var(--border); }

/* 操作链接 */
.td-actions { display:flex; gap:6px; flex-wrap:nowrap; align-items:center; white-space:nowrap; }
.act-link { font-size:12.5px; font-weight:500; color:var(--primary); cursor:pointer; padding:2px 6px; border-radius:4px; transition:background .15s; }
.act-link:hover { background:var(--primary-light); }
.act-danger { color:var(--danger); }
.act-danger:hover { background:#FEE2E2; }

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

/* 头像编辑器 */
.avatar-editor { display:flex; flex-direction:column; align-items:center; gap:8px; padding-bottom:16px; border-bottom:1px solid var(--border); margin-bottom:16px; }
.avatar-preview { width:72px; height:72px; border-radius:50%; cursor:pointer; position:relative; overflow:hidden; border:2.5px solid var(--border); transition:border-color .15s; }
.avatar-preview:hover { border-color:var(--primary); }
.ap-img { width:100%; height:100%; object-fit:cover; }
.ap-placeholder { width:100%; height:100%; background:var(--primary-light); display:flex; align-items:center; justify-content:center; }
.ap-letter { font-size:20px; font-weight:700; color:var(--primary); }
.ap-hover { position:absolute; inset:0; background:rgba(0,0,0,0.45); display:flex; flex-direction:column; align-items:center; justify-content:center; gap:4px; opacity:0; transition:opacity .2s; }
.avatar-preview:hover .ap-hover { opacity:1; }
.ap-hover span { font-size:11px; color:#fff; font-weight:600; }
.avatar-tip { font-size:11px; color:var(--text-muted); }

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
