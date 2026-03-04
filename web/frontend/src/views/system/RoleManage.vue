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
          <span class="fi-label">角色名称</span>
          <input v-model="query.roleName" class="fi-input" placeholder="输入角色名称" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">角色ID</span>
          <input v-model="query.roleCode" class="fi-input" placeholder="输入角色ID" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">角色类型</span>
          <select v-model="query.roleType" class="fi-input fi-select">
            <option value="">全部</option>
            <option v-for="t in roleTypes" :key="t.value" :value="t.value">{{ t.label }}</option>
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
      <span class="card-t">角色列表</span>
      <div class="hd-actions">
        <span class="pill-c">{{ total }} 条记录</span>
        <button class="btn btn-primary btn-sm" @click="handleCreate">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/></svg>
          新建角色
        </button>
        <button class="btn btn-ghost btn-sm" :disabled="!selectedIds.length" @click="openPermDialog">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="11" width="18" height="11" rx="2" ry="2"/><path d="M7 11V7a5 5 0 0110 0v4"/></svg>
          权限设置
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
            <th v-if="vc.roleCode">角色ID</th>
            <th v-if="vc.roleName">角色名称</th>
            <th v-if="vc.roleType">角色类型</th>
            <th v-if="vc.permissions">权限</th>
            <th v-if="vc.isEnabled">状态</th>
            <th v-if="vc.description">角色描述</th>
            <th v-if="vc.remark">备注</th>
            <th v-if="vc.createdBy">创建人</th>
            <th v-if="vc.createdAt">创建时间</th>
            <th v-if="vc.updatedAt">更新时间</th>
            <th style="width:160px">操作</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="!tableData.length">
            <td :colspan="visibleCount + 2" class="empty-td">
              <div class="empty-state">
                <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="11" width="18" height="11" rx="2" ry="2"/><path d="M7 11V7a5 5 0 0110 0v4"/></svg>
                <span>暂无角色数据</span>
              </div>
            </td>
          </tr>
          <tr v-for="(row, idx) in tableData" :key="row.id" :class="{ 'row-checked': selectedIds.includes(row.id) }">
            <td><input type="checkbox" class="ck" :checked="selectedIds.includes(row.id)" @change="toggleCheck(row.id)" /></td>
            <td v-if="vc.roleCode" class="td-code">{{ row.roleCode }}</td>
            <td v-if="vc.roleName" class="td-name">{{ row.roleName }}</td>
            <td v-if="vc.roleType"><span class="spill" :class="'rt-' + row.roleType">{{ roleTypeLabel(row.roleType) }}</span></td>
            <td v-if="vc.permissions">
              <div class="perm-tags">
                <template v-if="parsePerms(row.permissions).length">
                  <span v-for="p in parsePerms(row.permissions).slice(0,3)" :key="p" class="perm-tag">{{ p }}</span>
                  <span v-if="parsePerms(row.permissions).length > 3" class="perm-more">+{{ parsePerms(row.permissions).length - 3 }}</span>
                </template>
                <span v-else class="muted">—</span>
              </div>
            </td>
            <td v-if="vc.isEnabled"><span class="spill" :class="row.isEnabled ? 's-on' : 's-off'"><span class="sd"></span>{{ row.isEnabled ? '启用' : '停用' }}</span></td>
            <td v-if="vc.description" class="td-desc">{{ row.description || '—' }}</td>
            <td v-if="vc.remark" class="td-desc">{{ row.remark || '—' }}</td>
            <td v-if="vc.createdBy">{{ row.createdBy || '—' }}</td>
            <td v-if="vc.createdAt" class="td-time">{{ fmtDate(row.createdAt) }}</td>
            <td v-if="vc.updatedAt" class="td-time">{{ fmtDate(row.updatedAt) }}</td>
            <td class="td-actions">
              <span class="act-link" @click="handleDetail(row)">详情</span>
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
        <div class="modal-box" style="max-width:620px">
          <div class="modal-hd">
            <span class="modal-title">{{ dialogMode === 'create' ? '新建角色' : '编辑角色' }}</span>
            <span class="modal-close" @click="dialogVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="form-grid">
              <div class="form-group">
                <label class="fg-label req">角色ID</label>
                <input v-model="form.roleCode" class="fg-input" placeholder="如 role_admin" :disabled="dialogMode === 'edit'" />
              </div>
              <div class="form-group">
                <label class="fg-label req">角色名称</label>
                <input v-model="form.roleName" class="fg-input" placeholder="角色显示名称" />
              </div>
              <div class="form-group">
                <label class="fg-label">角色类型</label>
                <select v-model="form.roleType" class="fg-input fg-select">
                  <option v-for="t in roleTypes" :key="t.value" :value="t.value">{{ t.label }}</option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label">状态</label>
                <div class="fg-switch" @click="form.isEnabled = !form.isEnabled">
                  <div class="switch-track" :class="{ on: form.isEnabled }"><div class="switch-thumb"></div></div>
                  <span class="switch-text">{{ form.isEnabled ? '启用' : '停用' }}</span>
                </div>
              </div>
              <!-- 权限内容区 -->
              <div class="form-group span-2">
                <label class="fg-label">权限内容</label>
                <div class="perm-editor">
                  <div class="perm-cats">
                    <div v-for="cat in permCats" :key="cat.key"
                         class="perm-cat" :class="{ active: activeCat === cat.key }"
                         @click="activeCat = cat.key">
                      <span class="cat-dot" :style="{ background: cat.color }"></span>
                      {{ cat.label }}
                      <span class="cat-badge">{{ countCatPerms(cat.key) }}</span>
                    </div>
                  </div>
                  <div class="perm-items">
                    <label v-for="p in currentCatPerms" :key="p.code" class="perm-item">
                      <input type="checkbox" class="ck" :value="p.code" v-model="form.selectedPerms" />
                      <span class="pi-label">{{ p.label }}</span>
                      <span class="pi-code">{{ p.code }}</span>
                    </label>
                    <div v-if="!currentCatPerms.length" class="perm-empty">该模块暂无权限项</div>
                  </div>
                </div>
                <div class="perm-selected-bar">
                  已选 <b>{{ form.selectedPerms.length }}</b> 项权限
                  <span class="lnk" style="margin-left:8px" @click="form.selectedPerms = allPermCodes">全选</span>
                  <span class="lnk" style="margin-left:6px" @click="form.selectedPerms = []">清空</span>
                </div>
              </div>
              <div class="form-group span-2">
                <label class="fg-label">角色描述</label>
                <textarea v-model="form.description" class="fg-input fg-textarea" rows="2" placeholder="角色用途说明"></textarea>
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

  <!-- 详情弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="detailVisible" class="modal-mask" @click.self="detailVisible = false">
        <div class="modal-box" style="max-width:580px">
          <div class="modal-hd">
            <span class="modal-title">角色详情</span>
            <span class="modal-close" @click="detailVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="detail-grid">
              <div class="dg-item"><span class="dg-label">角色ID</span><span class="dg-value td-code">{{ detail.roleCode }}</span></div>
              <div class="dg-item"><span class="dg-label">角色名称</span><span class="dg-value td-name">{{ detail.roleName }}</span></div>
              <div class="dg-item"><span class="dg-label">角色类型</span><span class="dg-value"><span class="spill" :class="'rt-' + detail.roleType">{{ roleTypeLabel(detail.roleType) }}</span></span></div>
              <div class="dg-item"><span class="dg-label">状态</span><span class="dg-value"><span class="spill" :class="detail.isEnabled ? 's-on' : 's-off'"><span class="sd"></span>{{ detail.isEnabled ? '启用' : '停用' }}</span></span></div>
              <div class="dg-item span-2">
                <span class="dg-label">权限内容</span>
                <div class="dg-value">
                  <div class="perm-tags" style="flex-wrap:wrap;gap:5px">
                    <template v-if="parsePerms(detail.permissions).length">
                      <span v-for="p in parsePerms(detail.permissions)" :key="p" class="perm-tag">{{ p }}</span>
                    </template>
                    <span v-else class="muted">—</span>
                  </div>
                </div>
              </div>
              <div class="dg-item span-2"><span class="dg-label">角色描述</span><span class="dg-value">{{ detail.description || '—' }}</span></div>
              <div class="dg-item span-2"><span class="dg-label">备注</span><span class="dg-value">{{ detail.remark || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">创建人</span><span class="dg-value">{{ detail.createdBy || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">创建时间</span><span class="dg-value td-time">{{ fmtDate(detail.createdAt) }}</span></div>
              <div class="dg-item span-2"><span class="dg-label">更新时间</span><span class="dg-value td-time">{{ fmtDate(detail.updatedAt) }}</span></div>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="detailVisible = false">关闭</button>
            <button class="btn btn-primary" @click="detailVisible = false; handleEdit(detail)">编辑</button>
          </div>
        </div>
      </div>
    </transition>
  </teleport>

  <!-- 权限设置弹窗（批量） -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="permDialogVisible" class="modal-mask" @click.self="permDialogVisible = false">
        <div class="modal-box" style="max-width:560px">
          <div class="modal-hd">
            <span class="modal-title">权限设置 — 已选 {{ selectedIds.length }} 个角色</span>
            <span class="modal-close" @click="permDialogVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="perm-editor">
              <div class="perm-cats">
                <div v-for="cat in permCats" :key="cat.key"
                     class="perm-cat" :class="{ active: activeCatBatch === cat.key }"
                     @click="activeCatBatch = cat.key">
                  <span class="cat-dot" :style="{ background: cat.color }"></span>
                  {{ cat.label }}
                  <span class="cat-badge">{{ countBatchCatPerms(cat.key) }}</span>
                </div>
              </div>
              <div class="perm-items">
                <label v-for="p in currentBatchCatPerms" :key="p.code" class="perm-item">
                  <input type="checkbox" class="ck" :value="p.code" v-model="batchSelectedPerms" />
                  <span class="pi-label">{{ p.label }}</span>
                  <span class="pi-code">{{ p.code }}</span>
                </label>
              </div>
            </div>
            <div class="perm-selected-bar">
              已选 <b>{{ batchSelectedPerms.length }}</b> 项权限
              <span class="lnk" style="margin-left:8px" @click="batchSelectedPerms = [...allPermCodes]">全选</span>
              <span class="lnk" style="margin-left:6px" @click="batchSelectedPerms = []">清空</span>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="permDialogVisible = false">取消</button>
            <button class="btn btn-primary" @click="submitBatchPerms">确定应用</button>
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
import { roleApi } from '@/api/role.js'
import { useConfirm } from '@/composables/useConfirm.js'
import * as XLSX from 'xlsx'

const { confirm } = useConfirm()

// ── 枚举 ─────────────────────────────────────────────────────────
const roleTypes = [
  { value: 'system',   label: '系统角色', color: '#FEE2E2' },
  { value: 'business', label: '业务角色', color: 'var(--primary-light)' },
  { value: 'custom',   label: '自定义',   color: 'var(--success-light)' },
]
function roleTypeLabel(v) { return roleTypes.find(t => t.value === v)?.label || v || '—' }

// ── 权限树定义 ───────────────────────────────────────────────────
const permCats = [
  { key: 'sys',        label: '系统管理', color: '#EF4444' },
  { key: 'process',    label: '工艺管理', color: '#8B5CF6' },
  { key: 'material',   label: '物料管理', color: '#3B82F6' },
  { key: 'production', label: '生产管理', color: '#10B981' },
  { key: 'quality',    label: '质量管理', color: '#F59E0B' },
  { key: 'equipment',  label: '设备管理', color: '#06B6D4' },
  { key: 'dnc',        label: 'DNC管理',  color: '#0284C7' },
  { key: 'warehouse',  label: '仓库管理', color: '#7C3AED' },
]
const permTree = {
  sys:        [
    { code: 'sys:org:view',    label: '组织查看'   }, { code: 'sys:org:edit',    label: '组织编辑'   },
    { code: 'sys:user:view',   label: '用户查看'   }, { code: 'sys:user:edit',   label: '用户编辑'   },
    { code: 'sys:role:view',   label: '角色查看'   }, { code: 'sys:role:edit',   label: '角色编辑'   },
    { code: 'sys:dept:view',   label: '部门查看'   }, { code: 'sys:dept:edit',   label: '部门编辑'   },
    { code: 'sys:shift:view',  label: '班次查看'   }, { code: 'sys:shift:edit',  label: '班次编辑'   },
    { code: 'sys:log:view',    label: '日志查看'   },
  ],
  process:    [
    { code: 'process:view',    label: '工艺查看'   }, { code: 'process:edit',    label: '工艺编辑'   },
    { code: 'process:approve', label: '工艺审批'   }, { code: 'process:delete',  label: '工艺删除'   },
  ],
  material:   [
    { code: 'material:view',   label: '物料查看'   }, { code: 'material:edit',   label: '物料编辑'   },
    { code: 'material:import', label: '物料导入'   }, { code: 'material:export', label: '物料导出'   },
  ],
  production: [
    { code: 'production:view', label: '生产查看'   }, { code: 'production:edit', label: '生产编辑'   },
    { code: 'production:report', label: '生产报工' },
  ],
  quality:    [
    { code: 'quality:view',    label: '质量查看'   }, { code: 'quality:edit',    label: '质量编辑'   },
    { code: 'quality:inspect', label: '质量检验'   }, { code: 'quality:approve', label: '质量审批'   },
  ],
  equipment:  [
    { code: 'equipment:view',  label: '设备查看'   }, { code: 'equipment:edit',  label: '设备编辑'   },
    { code: 'equipment:maint', label: '设备维保'   },
  ],
  dnc:        [
    { code: 'dnc:list:view',   label: '程序列表'   }, { code: 'dnc:send',        label: '程序下发'   },
    { code: 'dnc:transfer',    label: '程序传输'   }, { code: 'dnc:track',       label: '变化追踪'   },
    { code: 'dnc:approve',     label: '程序审核'   },
  ],
  warehouse:  [
    { code: 'warehouse:view',  label: '仓库查看'   }, { code: 'warehouse:edit',  label: '仓库编辑'   },
    { code: 'warehouse:stock', label: '库存操作'   },
  ],
}
const allPermCodes = Object.values(permTree).flat().map(p => p.code)

function parsePerms(str) {
  if (!str) return []
  try { const r = JSON.parse(str); return Array.isArray(r) ? r : [] } catch { return str.split(',').filter(Boolean) }
}
function stringifyPerms(arr) { return JSON.stringify(arr) }

// ── 字段设置 ────────────────────────────────────────────────────
const allColumns = [
  { key: 'roleCode',    label: '角色ID'   }, { key: 'roleName',   label: '角色名称' },
  { key: 'roleType',    label: '角色类型' }, { key: 'permissions',label: '权限'     },
  { key: 'isEnabled',   label: '状态'     }, { key: 'description',label: '角色描述' },
  { key: 'remark',      label: '备注'     }, { key: 'createdBy',  label: '创建人'   },
  { key: 'createdAt',   label: '创建时间' }, { key: 'updatedAt',  label: '更新时间' },
]
const defaultKeys = ['roleCode','roleName','roleType','permissions','isEnabled','description','createdBy','createdAt']
const checkedColumns    = ref([...defaultKeys])
const showColumnSetting = ref(false)
const vc = reactive({})
function initCols() { allColumns.forEach(c => { vc[c.key] = defaultKeys.includes(c.key) }) }
function applyColumns() { allColumns.forEach(c => { vc[c.key] = checkedColumns.value.includes(c.key) }); showColumnSetting.value = false }
const visibleCount = computed(() => allColumns.filter(c => vc[c.key]).length)

// ── 查询与分页 ───────────────────────────────────────────────────
const query = reactive({ roleName: '', roleCode: '', roleType: '', isEnabled: '', page: 1, pageSize: 20 })
const tableData   = ref([])
const total       = ref(0)
const loading     = ref(false)
const selectedIds  = ref([])
const totalPages   = computed(() => query.pageSize > 0 ? Math.ceil(total.value / query.pageSize) : 0)
const pageNumbers  = computed(() => {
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
    if (query.roleName)  params.roleName  = query.roleName
    if (query.roleCode)  params.roleCode  = query.roleCode
    if (query.roleType)  params.roleType  = query.roleType
    if (query.isEnabled !== '') params.isEnabled = query.isEnabled
    const { data } = await roleApi.list(params)
    tableData.value  = data.data?.items || []
    total.value      = data.data?.total || 0
    selectedIds.value = []
  } catch (e) { ElMessage.error(e.message) }
  finally { loading.value = false }
}
function handleSearch() { query.page = 1; fetchData() }
function handleReset() { Object.assign(query, { roleName:'', roleCode:'', roleType:'', isEnabled:'', page:1 }); fetchData() }

// ── 新建/编辑 ────────────────────────────────────────────────────
const dialogVisible = ref(false)
const dialogMode    = ref('create')
const submitting    = ref(false)
const activeCat     = ref('sys')
const form = reactive({
  id: null, roleCode: '', roleName: '', roleType: 'business',
  isEnabled: true, description: '', remark: '', selectedPerms: []
})

const currentCatPerms = computed(() => permTree[activeCat.value] || [])
function countCatPerms(catKey) { return form.selectedPerms.filter(p => p.startsWith(catKey + ':')).length }

function resetForm() {
  Object.assign(form, { id:null, roleCode:'', roleName:'', roleType:'business', isEnabled:true, description:'', remark:'', selectedPerms:[] })
}
function handleCreate() { dialogMode.value = 'create'; resetForm(); activeCat.value = 'sys'; dialogVisible.value = true }
function handleEdit(row) {
  dialogMode.value = 'edit'
  Object.assign(form, {
    id: row.id, roleCode: row.roleCode, roleName: row.roleName,
    roleType: row.roleType || 'business', isEnabled: row.isEnabled,
    description: row.description || '', remark: row.remark || '',
    selectedPerms: parsePerms(row.permissions)
  })
  activeCat.value = 'sys'; dialogVisible.value = true
}

async function handleSubmit() {
  if (!form.roleCode.trim()) return ElMessage.warning('请输入角色ID')
  if (!form.roleName.trim()) return ElMessage.warning('请输入角色名称')
  submitting.value = true
  try {
    const payload = {
      roleCode: form.roleCode, roleName: form.roleName, roleType: form.roleType,
      permissions: stringifyPerms(form.selectedPerms),
      description: form.description || undefined, remark: form.remark || undefined,
      isEnabled: form.isEnabled
    }
    if (dialogMode.value === 'create') { await roleApi.create(payload); ElMessage.success('创建成功') }
    else { await roleApi.update(form.id, payload); ElMessage.success('更新成功') }
    dialogVisible.value = false; fetchData()
  } catch (e) { ElMessage.error(e.message) }
  finally { submitting.value = false }
}

// ── 详情 ─────────────────────────────────────────────────────────
const detailVisible = ref(false)
const detail        = ref({})
function handleDetail(row) { detail.value = row; detailVisible.value = true }

// ── 删除 ─────────────────────────────────────────────────────────
async function handleBatchDelete() {
  try {
    await confirm({ title:'批量删除', message:`确定删除选中的 ${selectedIds.value.length} 个角色？此操作不可撤销。`, type:'danger', confirmText:'删除' })
    await roleApi.deleteBatch(selectedIds.value)
    ElMessage.success('删除成功'); fetchData()
  } catch (e) { if (e) ElMessage.error(e.message) }
}

// ── 权限批量设置 ──────────────────────────────────────────────────
const permDialogVisible   = ref(false)
const activeCatBatch      = ref('sys')
const batchSelectedPerms  = ref([])
const currentBatchCatPerms = computed(() => permTree[activeCatBatch.value] || [])
function countBatchCatPerms(catKey) { return batchSelectedPerms.value.filter(p => p.startsWith(catKey + ':')).length }
function openPermDialog() { batchSelectedPerms.value = []; activeCatBatch.value = 'sys'; permDialogVisible.value = true }
async function submitBatchPerms() {
  const permsStr = stringifyPerms(batchSelectedPerms.value)
  try {
    let ok = 0
    for (const id of selectedIds.value) {
      try { await roleApi.setPermissions(id, permsStr); ok++ } catch {}
    }
    ElMessage.success(`已为 ${ok} 个角色更新权限`)
    permDialogVisible.value = false; fetchData()
  } catch (e) { ElMessage.error(e.message) }
}

// ── 导出 ─────────────────────────────────────────────────────────
const COL_MAP = [
  { key: 'roleCode',    header: '角色ID*'    },
  { key: 'roleName',    header: '角色名称*'  },
  { key: 'roleType',    header: '角色类型(system/business/custom)' },
  { key: 'permissions', header: '权限列表(JSON)' },
  { key: 'isEnabled',   header: '是否启用(true/false)' },
  { key: 'description', header: '角色描述'   },
  { key: 'remark',      header: '备注'       },
]
function fmtDate(d) {
  if (!d) return '—'
  const dt = new Date(d), p = n => String(n).padStart(2,'0')
  return `${dt.getFullYear()}-${p(dt.getMonth()+1)}-${p(dt.getDate())} ${p(dt.getHours())}:${p(dt.getMinutes())}`
}
function fmtFileName() {
  const d = new Date(), p = n => String(n).padStart(2,'0')
  return `${d.getFullYear()}${p(d.getMonth()+1)}${p(d.getDate())}_${p(d.getHours())}${p(d.getMinutes())}`
}
function handleExportData() {
  if (!tableData.value.length) return ElMessage.warning('当前无数据可导出')
  const rows = tableData.value.map(row =>
    COL_MAP.reduce((obj, col) => {
      let v = row[col.key] ?? ''
      if (col.key === 'roleType')  v = roleTypeLabel(v)
      if (col.key === 'isEnabled') v = v ? '是' : '否'
      obj[col.header] = v
      return obj
    }, {})
  )
  const ws = XLSX.utils.json_to_sheet(rows)
  ws['!cols'] = COL_MAP.map(() => ({ wch: 22 }))
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, '角色管理')
  XLSX.writeFile(wb, `角色管理_${fmtFileName()}.xlsx`)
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

  const reverseType = Object.fromEntries(roleTypes.map(t => [t.label, t.value]))
  const importData = rows.map(row => ({
    roleCode:    String(row['角色ID*'] || '').trim(),
    roleName:    String(row['角色名称*'] || '').trim(),
    roleType:    reverseType[row['角色类型(system/business/custom)']] || 'business',
    permissions: String(row['权限列表(JSON)'] || '').trim() || undefined,
    isEnabled:   row['是否启用(true/false)'] !== '否',
    description: String(row['角色描述'] || '').trim() || undefined,
    remark:      String(row['备注'] || '').trim() || undefined,
  })).filter(r => r.roleCode && r.roleName)
  if (!importData.length) return ElMessage.warning('未找到有效数据（角色ID和角色名称为必填）')

  let ok = 0, fail = 0
  for (const item of importData) {
    try { await roleApi.create(item); ok++ } catch { fail++ }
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
td { padding:10px 14px; border-bottom:1px solid var(--border); color:var(--text-secondary); white-space:nowrap; max-width:200px; overflow:hidden; text-overflow:ellipsis; vertical-align:middle; }
tr:last-child td { border-bottom:none; }
tr:hover td { background:rgba(59,91,252,0.02); }
tr.row-checked td { background:var(--primary-light); }
.td-code { font-weight:600; color:var(--primary); font-family:'SF Mono','Cascadia Code',monospace; font-size:12.5px; }
.td-name { font-weight:600; color:var(--text-primary); }
.td-time { font-size:12px; color:var(--text-muted); }
.td-desc { max-width:160px; color:var(--text-muted); }
.muted { color:var(--text-muted); }
.ck { width:15px; height:15px; accent-color:var(--primary); cursor:pointer; }
.empty-td { text-align:center; padding:40px !important; }
.empty-state { display:flex; flex-direction:column; align-items:center; gap:8px; color:var(--text-muted); font-size:13px; }

/* 胶囊标签 */
.spill { display:inline-flex; align-items:center; gap:5px; padding:2px 9px; border-radius:20px; font-size:11.5px; font-weight:600; }
.sd { width:6px; height:6px; border-radius:50%; }
.s-on  { background:var(--success-light); color:var(--success); } .s-on  .sd { background:var(--success); }
.s-off { background:var(--bg); color:var(--text-muted); }         .s-off .sd { background:var(--text-muted); }
.rt-system   { background:#FEE2E2; color:var(--danger); }
.rt-business { background:var(--primary-light); color:var(--primary); }
.rt-custom   { background:var(--success-light); color:var(--success); }

/* 权限标签 */
.perm-tags { display:flex; align-items:center; gap:4px; flex-wrap:nowrap; overflow:hidden; }
.perm-tag { display:inline-block; padding:1px 6px; border-radius:4px; font-size:11px; font-weight:500; background:var(--primary-light); color:var(--primary); border:1px solid rgba(59,91,252,0.15); white-space:nowrap; }
.perm-more { font-size:11px; color:var(--text-muted); font-weight:600; white-space:nowrap; }
.tag-pill { display:inline-block; padding:1px 7px; border-radius:4px; font-size:11px; font-weight:500; background:var(--bg); color:var(--text-secondary); border:1px solid var(--border); }

/* 操作链接 */
.td-actions { display:flex; gap:6px; flex-wrap:nowrap; align-items:center; white-space:nowrap; }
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

/* 权限编辑器 */
.perm-editor { border:1.5px solid var(--border); border-radius:var(--rsm); display:flex; overflow:hidden; height:200px; }
.perm-cats { width:110px; border-right:1.5px solid var(--border); overflow-y:auto; flex-shrink:0; background:var(--bg); }
.perm-cat { padding:8px 10px; font-size:12.5px; font-weight:500; color:var(--text-secondary); cursor:pointer; display:flex; align-items:center; gap:6px; transition:all .12s; white-space:nowrap; }
.perm-cat:hover { background:var(--card-bg); color:var(--text-primary); }
.perm-cat.active { background:var(--primary-light); color:var(--primary); font-weight:700; }
.cat-dot { width:7px; height:7px; border-radius:50%; flex-shrink:0; }
.cat-badge { margin-left:auto; background:var(--primary-light); color:var(--primary); border-radius:10px; padding:0 5px; font-size:10px; font-weight:700; min-width:16px; text-align:center; }
.perm-cat.active .cat-badge { background:rgba(59,91,252,0.15); }
.perm-items { flex:1; overflow-y:auto; padding:6px; display:flex; flex-direction:column; gap:2px; }
.perm-item { display:flex; align-items:center; gap:8px; padding:6px 8px; border-radius:6px; cursor:pointer; transition:background .1s; }
.perm-item:hover { background:var(--bg); }
.pi-label { font-size:12.5px; color:var(--text-primary); flex:1; }
.pi-code { font-size:10.5px; color:var(--text-muted); font-family:'SF Mono','Cascadia Code',monospace; }
.perm-empty { font-size:12px; color:var(--text-muted); padding:20px; text-align:center; }
.perm-selected-bar { margin-top:8px; font-size:12px; color:var(--text-secondary); display:flex; align-items:center; }
.perm-selected-bar b { color:var(--primary); }

/* 详情 */
.detail-grid { display:grid; grid-template-columns:1fr 1fr; gap:0; }
.dg-item { padding:10px 14px; border-bottom:1px solid var(--border); display:flex; flex-direction:column; gap:3px; }
.dg-item.span-2 { grid-column:span 2; }
.dg-item:nth-last-child(-n+2) { border-bottom:none; }
.dg-label { font-size:11px; font-weight:600; color:var(--text-muted); text-transform:uppercase; letter-spacing:.04em; }
.dg-value { font-size:13px; color:var(--text-primary); }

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
